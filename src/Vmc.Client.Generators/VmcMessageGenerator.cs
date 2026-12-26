using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace Vmc.Client.Generators;

/// <summary>Turns the protocol's table, <c>vmc-protocol.txt</c>, into a record per message and the reading by address.</summary>
[Generator(LanguageNames.CSharp)]
public sealed class VmcMessageGenerator : IIncrementalGenerator
{
    private static readonly DiagnosticDescriptor _unreadableLine = new(
        "VMCGEN001",
        "Unreadable line in the protocol table",
        "This is neither a message ('Name | address | direction | version | summary') nor an argument of one ('Name | type | summary')",
        "Vmc.Client.Generators",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true
    );

    /// <inheritdoc/>
    public void Initialize(IncrementalGeneratorInitializationContext context) =>
        context.RegisterSourceOutput(
            context
                .AdditionalTextsProvider.Where(static file =>
                    file.Path.EndsWith("vmc-protocol.txt", StringComparison.OrdinalIgnoreCase)
                )
                .Select(
                    static (file, ct) =>
                        (file.Path, Text: file.GetText(ct)?.ToString() ?? string.Empty)
                ),
            static (output, file) => Emit(output, file.Path, file.Text)
        );

    private static void Emit(SourceProductionContext context, string path, string text)
    {
        var table = ProtocolTable.Parse(text);
        foreach (TextLine line in table.Unreadable)
        {
            context.ReportDiagnostic(
                Diagnostic.Create(
                    _unreadableLine,
                    Location.Create(
                        path,
                        line.Span,
                        table.Text.Lines.GetLinePositionSpan(line.Span)
                    )
                )
            );
        }

        foreach (MessageDefinition message in table.Messages)
        {
            Add(context, message.Name, MessageSource.Record(message));
        }

        Add(context, "VmcMessage", MessageSource.Reading(table.Messages));
    }

    private static void Add(SourceProductionContext context, string name, string source) =>
        context.AddSource($"{name}.g.cs", SourceText.From(source, Encoding.UTF8));
}
