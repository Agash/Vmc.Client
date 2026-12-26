# Vmc.Client

The [VMC protocol](https://protocol.vmc.info/english) (Virtual Motion Capture, protocol 3.1) for .NET 11 and .NET 10. Move an
avatar in VSeeFace, VNyan, Warudo, Virtual Motion Capture or any other application that speaks it, or read the motion it
sends. No reflection, Native AOT compatible.

```bash
dotnet add package Vmc.Client --prerelease
```

## Move an avatar

```csharp
using Vmc.Client;

using VmcSender performer = new("127.0.0.1", VmcPorts.Performer);
await performer.SendFrameAsync(
    [new BlendShapeValue(VrmBlendShapes.Joy, 1f), new BlendShapeApply()],
    ct
);
```

`SendFrameAsync` sends messages that belong together in as few datagrams as they fit; `SendAsync` sends one.

## Read motion

```csharp
using VmcReceiver marionette = new(VmcPorts.Marionette);
await foreach (VmcMessage message in marionette.ReadAllAsync(ct))
{
    switch (message)
    {
        case BoneTransform bone:
            Console.WriteLine($"{bone.Bone} is at {bone.Position}");
            break;
        case BlendShapeValue shape:
            Console.WriteLine($"{shape.Name} is {shape.Value}");
            break;
    }
}
```

The receiver listens on loopback. Pass `IPAddress.Any` as `bind` to receive from other machines.

## Which port

| Role | Does | Listens on |
|---|---|---|
| Marionette | shows the avatar | 39539 (`VmcPorts.Marionette`) |
| Performer | makes the motion and sends it to the marionette | 39540 (`VmcPorts.Performer`) |
| Assistant | sends some bones or faces to the performer | |

The ports are customs, and most applications let you change them. Each message says who sends it in `Direction`.

## Messages

Every message of the protocol is a record that derives from `VmcMessage`. Positions are `Vector3`, rotations `Quaternion`,
bones the `HumanBone` enum, and flags `bool`. What a later version of the protocol added to a message is null when an older
sender leaves it out.

- Blend shapes go by their VRM 0 names, which are case sensitive. `VrmBlendShapes` has the presets, and converts from and to
  the names of VRM 1. The avatar's own clips go by their own names.
- A vendor's message under `/VMC/Thru/` arrives as a `VmcThruMessage`. A performer passes it on unchanged:
  `await marionette.SendAsync(message, ct)`.
- A message that is not in the protocol, or lacks an argument, is ignored, as the protocol asks.

## Beside other OSC

The messages are typed messages of [`OpenSoundControl.Core`](https://github.com/Agash/OpenSoundControl.Core), so they can share
a port with other OSC:

```csharp
OscRouter router = new();
using IDisposable faces = router.On<BlendShapeValue>(shape => Console.WriteLine(shape));
using IDisposable other = router.On("/avatar/parameters/*", message => Console.WriteLine(message));
```

`VmcMessage.Read` reads any `OscMessage`, and `ToOsc` writes one.

## Contributing a message

The records are generated from [`spec/vmc-protocol.txt`](spec/vmc-protocol.txt). Add the message there and build.

## License

MIT. Not affiliated with the authors of the VMC protocol.
