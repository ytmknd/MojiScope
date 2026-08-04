# MojiScope

MojiScope is a Windows Forms desktop tool for inspecting text character by character. Paste or type any text and instantly see, for every character, its code point, Unicode block, Unicode general category, UTF-8/UTF-16LE byte sequence, and any attached IVS (Ideographic Variation Sequence) selector.

## Features

- **Character-by-character breakdown** — updates live as you type, listing index, glyph, code point (`U+XXXX`), Unicode block, Unicode category, UTF-8 bytes, and UTF-16LE bytes for each character.
- **Surrogate pair support** — correctly decodes characters outside the Basic Multilingual Plane (e.g. supplementary CJK ideographs).
- **IVS detection** — recognizes variation selectors (`U+FE00`–`U+FE0F`, `U+E0100`–`U+E01EF`) attached to a base character and reports the resulting variation sequence.
- **Control character display** — shows `CR`, `LF`, `TAB`, and other control/format characters in a readable placeholder form instead of raw bytes.
- **Font preview** — choose any font installed on your system and preview the input text at a selectable size. If [IPAmj明朝](https://mojikiban.ipa.go.jp/mji/) is installed, it is selected automatically on startup; otherwise the tool falls back to Yu Gothic UI.

## Requirements

- Windows 10/11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (for building from source)

## Getting Started

Clone the repository and build with the .NET CLI:

```bash
git clone <repository-url>
cd MojiScope
dotnet build MojiScope.slnx
```

Run the app:

```bash
dotnet run --project MojiScope
```

## Publishing a Self-Contained Build

A publish profile is provided for a self-contained, single-file Windows x64 build:

```bash
cd MojiScope
dotnet publish MojiScope.csproj -p:PublishProfile=FolderProfile
```

The output is written to `MojiScope/bin/Release/net8.0-windows/publish/win-x64/MojiScope.exe`.

## License

This project is licensed under the [MIT License](LICENSE).
