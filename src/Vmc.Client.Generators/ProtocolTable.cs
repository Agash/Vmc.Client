using Microsoft.CodeAnalysis.Text;

namespace Vmc.Client.Generators;

/// <summary>The table read: its messages, and the lines that are none.</summary>
internal sealed record ProtocolTable(
    SourceText Text,
    IReadOnlyList<MessageDefinition> Messages,
    IReadOnlyList<TextLine> Unreadable
)
{
    private static readonly string[] _directions = ["ToMarionette", "ToPerformer", "Both"];

    /// <summary>Reads the table.</summary>
    public static ProtocolTable Parse(string text)
    {
        var source = SourceText.From(text);
        List<MessageDefinition> messages = [];
        List<TextLine> unreadable = [];
        foreach (TextLine line in source.Lines)
        {
            string content = line.ToString();
            if (string.IsNullOrWhiteSpace(content) || content[0] == '#')
            {
                continue;
            }

            string[] cells = [.. content.Split('|').Select(static cell => cell.Trim())];
            if (cells.Any(static cell => cell.Length == 0))
            {
                unreadable.Add(line);
            }
            else if (char.IsWhiteSpace(content[0]))
            {
                if (messages.Count == 0 || !TryAddArgument(messages[messages.Count - 1], cells))
                {
                    unreadable.Add(line);
                }
            }
            else if (
                cells.Length == 5
                && cells[1][0] == '/'
                && _directions.Contains(cells[2], StringComparer.Ordinal)
            )
            {
                messages.Add(new(cells[0], cells[1], cells[2], cells[3], cells[4], []));
            }
            else
            {
                unreadable.Add(line);
            }
        }

        return new(source, messages, unreadable);
    }

    // Arguments are told apart by their place, so none that every sender has can follow one that some leave out.
    private static bool TryAddArgument(MessageDefinition message, string[] cells)
    {
        if (cells.Length != 3)
        {
            return false;
        }

        string[] type = cells[1].Split('@');
        ArgumentDefinition argument = new(
            cells[0],
            type[0],
            type.Length == 2 ? type[1] : null,
            cells[2]
        );
        if (
            type.Length > 2
            || (argument.Since is null && message.Arguments.Exists(static a => a.Since is not null))
        )
        {
            return false;
        }

        message.Arguments.Add(argument);
        return true;
    }
}
