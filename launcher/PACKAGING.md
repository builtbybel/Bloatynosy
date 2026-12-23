# Self-contained portable package (optional launcher)

Bloatynosy needs the .NET 11 Desktop Runtime. On a machine that does not
have it — especially an offline machine — the app simply refuses to
start, and the user is sent off to find and download the runtime by
hand. This launcher removes that step.

## How it works

A tiny launcher (built on the .NET Framework that already ships with
Windows, so it runs anywhere) sits in the package root wearing the
name `Bloatynosy.exe`:

```
<package>\
  Bloatynosy.exe        <- the launcher
  Dependencies\
    windowsdesktop-runtime-11.0.1-win-x64.exe   (Microsoft installer)
    DOTNET-LIBRARY-LICENSE.txt                  (its license terms)
  App\
    Bloatynosy.exe      <- the real application, completely unmodified
    ... (all of the app's files under their original names)
```

On launch, the launcher:

1. Checks for an installed .NET 11 Desktop Runtime
   (`%ProgramFiles%\dotnet\shared\Microsoft.WindowsDesktop.App\11.*`).
2. **Found:** starts `App\Bloatynosy.exe` immediately.
3. **Not found:** shows a modal window — "Installing dependencies,
   please wait…" — runs the bundled installer silently
   (`/install /quiet /norestart`), and starts the app when it finishes.
   (Windows still shows its own UAC prompt for the install; that part
   is the operating system's, and no launcher can or should skip it.)
4. **Installer missing too:** shows a plain message saying so, instead
   of a cryptic failure.

The application itself is not modified in any way — no files renamed
inside `App\`, no binaries patched. The launcher is a wrapper around
the untouched release.

## Building the launcher

`Launcher.cs` compiles with the C# compiler that ships inside Windows
(.NET Framework 4.x), so there is nothing to download:

```powershell
powershell -ExecutionPolicy Bypass -File .\build-launcher.ps1
```

## Licensing notes

- Bloatynosy is MIT-licensed; its LICENSE stays with the app in `App\`.
- The runtime installer in `Dependencies\` is Microsoft software,
  redistributed **unmodified** under the .NET Library License, which
  expressly permits distributing the object code as part of an
  application (Section 3, "Distributable Code"). A copy of that license
  ships in `Dependencies\DOTNET-LIBRARY-LICENSE.txt` so the terms
  travel with the installer.
