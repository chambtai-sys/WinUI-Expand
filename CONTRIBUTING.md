# Contributing

Thanks for helping spread WinUI!

- Build with the .NET 10 SDK on Windows 10 1809+ or Windows 11:
  `.\scripts\build.ps1`
- Run the Core smoke tests before opening a PR:
  `dotnet run --project tests/WinUIExpand.Core.SmokeTests`
- Keep the honest-limit rule: WinUI Expand never patches, injects into or
  modifies other apps. New expansion routes must use supported APIs.
- New classifier heuristics need a smoke-test case.
