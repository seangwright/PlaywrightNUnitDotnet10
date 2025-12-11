# Reproduction

Environment:

- macOS arm Sequoia 15.6.1
- .NET 10.0.101 SDK
- PowerShell 7.5.4

Commands

1. `dotnet build`
2. `pwsh ./bin/Debug/net10.0/playwright.ps1 install`

Error:

```sh
Microsoft.Playwright assembly was found, but is missing required assets. Please ensure to build your project before running Playwright tool.`
```
