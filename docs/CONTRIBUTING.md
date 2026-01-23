# 🤝 Contributing to PulseDeck

Thank you for your interest in contributing to PulseDeck!

---

## 🚀 Quick Start

1. **Fork** the repository
2. **Clone** your fork locally
3. **Build** with `dotnet build`
4. **Test** your changes
5. **Submit** a pull request

---

## 📁 Project Structure

```
PulseDeck/
├── src/
│   ├── PulseDeck.Core/     # Audio engine, services
│   └── PulseDeck.UI/       # WPF interface
├── themes/                  # Built-in themes
├── user-themes/            # Community themes
└── docs/                   # Documentation
```

---

## 🎨 Contributing Themes

1. Copy an existing theme from `/themes/`
2. Modify `manifest.json` with your colors
3. Test in PulseDeck
4. Submit a PR to `/themes/`

See [THEME-FORMAT.md](THEME-FORMAT.md) for full specification.

---

## 🔌 Contributing Plugins

1. Reference `PulseDeck.Core`
2. Implement `IDjPlugin`
3. Follow the style guidelines

See [DEVKIT.md](DEVKIT.md) for plugin architecture.

---

## ✍️ Code Style

- **C#**: Follow Microsoft C# conventions
- **XAML**: Use PulseDeck resource styles
- **Commits**: Use clear, descriptive messages

---

## 🐛 Reporting Issues

1. Check existing issues first
2. Include steps to reproduce
3. Include Windows version & .NET version
4. Attach logs if available

---

## 📄 License

By contributing, you agree that your contributions will be licensed under the [MIT License](../LICENSE).

---

*Questions? Open an issue on [GitHub](https://github.com/LAZYFROG-KZ/PulseDeck).*
