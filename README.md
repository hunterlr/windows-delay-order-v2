# Scheduled order client (v2)

> Second iteration of the scheduled order client, kept as its own repository.

## What it does

Same job as `windows-delay-order`: hold a time, a quantity and a price, then submit at the target
moment and stream the server's reply back over WebSocket.

This revision adds a second and third price input (`newpricetLB2`, `newpricetLB3`) so one run can
carry a small ladder of prices instead of a single value, and reworks the timing group.

| Field | Meaning |
|---|---|
| `comtimetb` | the moment to submit |
| `valuetb` | quantity |
| `buymemtb1` | account identifier |
| `newpricetLB1..3` | price ladder |
| `resulttb` | live server response |

## Notes

- The server address is one field in `Global.cs`; it ships as `127.0.0.1`.
- No credentials are stored in the repository.

## Tech

WinForms on .NET Framework 4.x, built with MSBuild only — no installer, no NuGet restore.
Third-party assemblies are vendored under `lib/` so the project compiles on a machine with no
package feed:

| Assembly | Licence |
|---|---|
| Newtonsoft.Json | MIT |
| websocket-sharp | MIT |
| Interop.MSHTML | ships with the .NET Framework |

## Build

```bat
%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe WindowsDelayOrder.csproj /p:Configuration=Release
```

Output goes to `bin\Release\`. There is no installer: copy the folder and run the exe.

## Configuration

The server address is a single field in `Global.cs` and ships pointing at `127.0.0.1`. Replace it
with your own endpoint before using the client. No credentials, tokens or keys are stored in this
repository — the client authenticates at runtime and keeps nothing on disk.
