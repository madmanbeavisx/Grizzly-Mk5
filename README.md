# LAR Grizzly Win Mag Mk5

The LAR Grizzly pistol in .50 Action Express for SPT 5.0: three pistols (black, stainless, gold) and 25 parts, sold by Peacekeeper.
It is a server mod. It needs SPT 5.0 and [WTT-CommonLib](https://github.com/WelcomeToThursday/WTT-CommonLib/releases) 4.0.0 or newer.

## Build

You need the .NET 10 SDK and an SPT 5.0 installation with WTT-CommonLib.

```powershell
dotnet build src/server -c Release -p:SptInstallDir=<your SPT folder>
```

The build looks for WTT-CommonLib in that SPT folder. For a copy elsewhere, add `-p:CommonLibDir=<its WTT-ServerCommonLib folder>`.

The mod is then in `src/server/bin/Release/net10.0`.

## Licence

- Code and item files: MIT, see [LICENSE.md](LICENSE.md).
- Models and textures (the `.bundle` files): CC BY-NC-ND 4.0, see [LICENSE-MODELS.md](LICENSE-MODELS.md).
