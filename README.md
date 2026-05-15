# dotnet-method-detour-demo

[![Linux](https://github.com/ZiYuCai1984/dotnet-method-detour-demo/actions/workflows/test-linux.yml/badge.svg?branch=master)](https://github.com/ZiYuCai1984/dotnet-method-detour-demo/actions/workflows/test-linux.yml)
[![macOS](https://github.com/ZiYuCai1984/dotnet-method-detour-demo/actions/workflows/test-mac.yml/badge.svg?branch=master)](https://github.com/ZiYuCai1984/dotnet-method-detour-demo/actions/workflows/test-mac.yml)
[![Windows](https://github.com/ZiYuCai1984/dotnet-method-detour-demo/actions/workflows/test-windows.yml/badge.svg?branch=master)](https://github.com/ZiYuCai1984/dotnet-method-detour-demo/actions/workflows/test-windows.yml)

`dotnet-method-detour-demo` is a minimal cross-platform demo for method detouring with `ZYC.CoreToolkit.Hook.MethodHook`.

At a high level, the demo redirects an existing method to another implementation, verifies the redirected behavior, then disables the hook and verifies that the original behavior is restored.

The mechanism demonstrated here is an inline detour: the source method entry is rewritten so execution jumps to the replacement implementation.

## What this demo covers

- Redirect `DateTime.Now` to a custom implementation.
- Redirect `Guid.NewGuid()` to a custom implementation.
- Verify both the enabled and disabled states at runtime.
- Run the same executable smoke test on Windows, Linux, and macOS in GitHub Actions.

If any expectation fails, the program throws an exception and CI fails.

## Run locally

```powershell
dotnet run --project DotNetMethodDetourDemo/DotNetMethodDetourDemo.csproj -c Release
```

Example output:

```text
DateTime.Now before hook: 2026-05-15T21:25:38.1964236+09:00
DateTime.Now while hooked: 9999-09-09T00:00:00.0000000
DateTime.Now after hook: 2026-05-15T21:25:38.2074279+09:00
Guid.NewGuid before hook: 2d1b1e91-daa4-4652-bcf8-be5edd2fddcb
Guid.NewGuid while hooked: ffffffff-ffff-ffff-ffff-ffffffffffff
Guid.NewGuid after hook: 37d3fd9c-7928-47a5-90a5-f33f9a1ad6af
```

The live timestamp and random GUID values vary by run; the hooked values are intentionally fixed.

## CI

GitHub Actions builds and runs the same smoke test on:

- Windows
- Linux
- macOS

This repository is intentionally small: it is companion code for explaining the mechanism, not a full hooking framework.
