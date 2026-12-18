# EPIC+ TV PC (Windows)

Versión Windows (no oficial) basada en la misma idea de la versión Linux:
abre PlayLatam simulando un iPhone y modo app instalada.

## Requisitos
- Windows 10/11
- Microsoft Edge WebView2 Runtime (normalmente ya viene instalado)

## Compilar
Con .NET 8 SDK instalado:

```powershell
cd windows/src
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o ../dist
```

El ejecutable queda en `windows/dist/EpicPlusPC.exe`.

## Notas
- Proyecto no oficial (no afiliado a PlayLatam/EPIC+ TV).
- Depende del motor web WebView2 (Edge/Chromium).
- La versión Linux de este proyecto también está en este repo.
