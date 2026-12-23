# LAR Grizzly Win Mag Mk5

The LAR Grizzly pistol in .50 Action Express for SPT 5.0: three pistols (black, stainless, gold) and 25 parts, sold by Peacekeeper.
It is a server mod. It needs SPT 5.0.0 and no other mods.

## Build

You need the .NET 10 SDK and an SPT 5.0.0 installation.

```powershell
dotnet build src/server -c Release -p:SptInstallDir=<your SPT folder>
```

The mod is then in `src/server/bin/Release/net10.0`.

## Licence

- Code and item files: MIT, see [LICENSE.txt](LICENSE.txt).
- Models and textures (the `.bundle` files): CC BY-NC-ND 4.0, see [LICENSE-MODELS.txt](LICENSE-MODELS.txt).
