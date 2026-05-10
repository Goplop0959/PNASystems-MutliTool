<div align="center">
  <img src="https://raw.githubusercontent.com/Goplop0959/PNASystems-MutliTool/main/assets/icon.png" alt="PNASystems Multi-Tool" width="128" height="128">
  <h1>PNASystems Multi-Tool</h1>
  <p><strong>A comprehensive developer utility suite for Windows</strong></p>
  <p>
    <a href="#features">Features</a> •
    <a href="#installation">Installation</a> •
    <a href="#usage">Usage</a> •
    <a href="#update-system">Update System</a> •
    <a href="#license">License</a> •
    <a href="#contributing">Contributing</a>
  </p>
  <br>
</div>

---

## Overview

PNASystems Multi-Tool is a modern, dark-themed Windows desktop application built with .NET 8 / WPF that provides 24 essential developer tools in one sleek package. From encoding and hashing to JSON formatting, encryption, and media playback, it's designed to simplify everyday development tasks.

---

## Features

### Main Tools (14)

| Tool | Description |
|------|-------------|
| **Base64 Encode/Decode** | Convert text to and from Base64 encoding |
| **Hash Generator** | Generate MD5, SHA-1, SHA-256, and SHA-512 hashes |
| **UUID / GUID Generator** | Generate UUIDs in multiple formats (D, N, B, P, uppercase) |
| **Password Generator** | Create cryptographically secure passwords with configurable length and character sets |
| **Number Base Converter** | Convert between binary, octal, decimal, and hexadecimal + random number generator |
| **URL Encode/Decode** | Percent-encode and decode URLs |
| **HTML Encode/Decode** | Escape and unescape HTML entities |
| **JSON Formatter** | Format, validate, and minify JSON |
| **JWT Decoder** | Decode JSON Web Tokens (header, payload, signature) |
| **Regex Tester** | Test regular expressions with configurable flags |
| **Text Diff** | Compare two texts with line-by-line diff output |
| **Case Converter** | Convert between UPPER, lower, Title, camelCase, PascalCase, snake_case, and kebab-case |
| **String Reversal** | Reverse entire strings or word order |
| **Lorem Ipsum Generator** | Generate placeholder text with configurable paragraphs and word count |

### Extra Tools (3)

| Tool | Description |
|------|-------------|
| **UNIX Timestamp Converter** | Convert between UNIX timestamps and human-readable dates |
| **Color Converter** | Convert between HEX and RGB color formats with live preview |
| **File Checksum Calculator** | Compute MD5, SHA-1, SHA-256, and SHA-512 checksums of any file |

### Encryption Tools (3)

| Tool | Description |
|------|-------------|
| **AES Encryption** | Encrypt/decrypt text with AES-256, generate keys, PBKDF2 key derivation |
| **Fernet Token** | Generate and validate Fernet tokens (AES-128-CBC + HMAC-SHA256) |
| **File Encryption** | Encrypt/decrypt files with AES-256 + PBKDF2, self-contained format |

### Converters (3)

| Tool | Description |
|------|-------------|
| **Base16/32/64/85** | Encode and decode between multiple base encodings |
| **Scientific Notation** | Convert between scientific notation and full decimal numbers |
| **Data Size Converter** | Convert between 18 data size units from bits to yottabytes |

### Media (1)

| Tool | Description |
|------|-------------|
| **Media Player** | Play video/audio with play/pause/stop, rewind/fast-forward, volume, speed, and pitch controls |

### Additional Features

- **Dark Mode UI** with gradient background (red-blue-purple-black)
- **Automatic Update Checker** — queries GitHub Releases on startup and via manual check
- **Responsive Scrolling** — all tool content is fully scrollable
- **Modern WPF Design** — native Windows performance with a custom dark theme

---

## Screenshots

> *Screenshots coming soon. Replace the placeholders below with actual screenshots.*

| Main Window | Tool Example |
|:---:|:---:|
| *[Screenshot of the main application window with sidebar navigation]* | *[Screenshot of a specific tool in action]* |

---

## Installation

### Prerequisites

- **Windows 10/11** (64-bit)
- [.NET 8 Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) (included in the installer)

### Option 1: Installer (Recommended)

1. Download the latest installer from the [Releases page](https://github.com/Goplop0959/PNASystems-MutliTool/releases).
2. Run `PNASystems-MultiTool-Setup-*.exe`.
3. Follow the installation wizard. The application will be installed to `C:\Program Files\PNASystems\Multi-Tool`.
4. Launch from the Start Menu or desktop shortcut.

### Option 2: Build from Source

```bash
# Clone the repository
git clone https://github.com/Goplop0959/PNASystems-MutliTool.git
cd PNASystems-MutliTool

# Build and publish
dotnet publish -c Release -r win-x64 --self-contained true

# The executable will be at:
# bin/Release/net8.0-windows/publish/PNASystems-MultiTool.exe
```

---

## Usage

1. Launch **PNASystems Multi-Tool**.
2. Select a tool from the **sidebar** on the left.
3. The tools are grouped into **Main Tools** and **Extra Tools**.
4. Each tool has its own input area and controls — simply interact with the UI to use the tool.
5. Use the **Check for Updates** button in the bottom-left to check for new versions.

---

## Update System

The application includes a built-in update checker:

- **On startup** — the app checks GitHub Releases for a newer version.
- **Manual check** — click the "Check for Updates" button at the bottom of the sidebar.
- **Notification only** — if an update is found, you'll be prompted to open the release page in your browser. No automatic background installation occurs.

---

## License

This project is licensed under the **PNAsystems: OSK License v1.3**.

```
PNASystems: OSK License
Version 1.3
Copyright © Roblox User "Goplop0959"
```

See the [LICENSE.txt](./LICENSE.txt) file for the full license text.

**Key points:**
- Free to use, modify, and distribute
- **Attribution required** — credit the original creator (Goplop0959)
- **No obfuscation** — code must remain readable
- **No monetary sale** — may not be sold independently
- No warranty — provided "as is"

---

## Contributing

Contributions are welcome! Please follow these guidelines:

1. **Fork** the repository.
2. Create a **feature branch** (`git checkout -b feature/my-feature`).
3. **Commit** your changes with clear, descriptive messages.
4. **Push** to your branch.
5. Open a **Pull Request**.

All contributors must be credited in the modified versions per the OSK License.

---

## Support & Contact

- **Creator:** Goplop0959 (Roblox User)
- **Discord:** asherploploto
- **GitHub Issues:** [Report a bug](https://github.com/Goplop0959/PNASystems-MutliTool/issues)

---

<div align="center">
  <p>
    <sub>Built with .NET 8 / WPF • NSIS Installer • Python Automation</sub>
  </p>
  <p>
    <sub>Copyright © Goplop0959 — Licensed under PNAsystems: OSK License v1.3</sub>
  </p>
</div>
