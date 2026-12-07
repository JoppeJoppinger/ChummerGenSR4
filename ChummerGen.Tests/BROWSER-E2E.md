# Browser acceptance test

These tests start the built web app on loopback, use a unique SQLite database in the test output directory, and drive Chromium with Playwright. Accounts and passwords are generated for each run.

From the repository root with the .NET 10 SDK and PowerShell 7:

```powershell
dotnet build .\ChummerGen.Tests\ChummerGen.Tests.csproj
pwsh .\ChummerGen.Tests\bin\Debug\net10.0\playwright.ps1 install chromium
dotnet test .\ChummerGen.Tests\ChummerGen.Tests.csproj --no-build --filter 'FullyQualifiedName~BrowserWorkflowTests|FullyQualifiedName~CyberwareBrowserTests'
```

The browser is required; the test does not skip when Chromium is missing. Re-run the install command after changing the Playwright package version or on a new machine.

For non-browser validation, run the same test command with the filter `'FullyQualifiedName!~BrowserWorkflowTests&FullyQualifiedName!~CyberwareBrowserTests'`. The regression fixtures under `bin\saves` are read from the checkout; no private character files are needed.

The GitHub Actions web validation job builds the same project and runs both test groups. The runner needs permission to execute the built assemblies and the Playwright browser. If local application control prevents execution, use an approved runner or contact the administrator; a successful build alone does not validate the web app.
