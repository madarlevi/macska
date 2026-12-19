# macska

Egyszerű macskanevelős játék Windowsra (C#, WPF). Etesd, itasd és edzed a macskát,
gyűjts minél több pontot, és döntsd meg a saját rekordodat, mielőtt a macska
éhen hal, szomjan hal, elhízik vagy csődbe megy.

## Letöltés

A legfrissebb verzió a [Releases](https://github.com/madarlevi/macska/releases/latest) oldalon van.

Töltsd le a `macska.exe`-t, és indítsd el. Nem kell hozzá telepíteni semmit,
a .NET sem kell, minden benne van az exe-ben (64 bites Windows 10/11).

> Az első indítás pár másodperc tovább tarthat, mert az exe ekkor kicsomagolja magát.
> Mivel az exe nincs aláírva, a Windows SmartScreen figyelmeztethet:
> **További információ → Futtatás mindenképp**.

## Hogyan működik

Minden 5 másodpercben:

- kapsz **50 pénzt** és **+10 pontot**,
- a macska **éhsége 1-gyel nő**,
- a **fáradtsága 1-gyel csökken**.

| Gomb | Ár | Mit csinál | Pont |
|---|---|---|---|
| **Egészségtelen kaja** | 20 | éhség −3, dagadtság +1, szomjúság +1 | +10 |
| **Egészséges kaja** | 30 | éhség −3, szomjúság +1 | +20 |
| **Itatás** | 10 | szomjúság −3, éhség +1 | +30 |
| **Edzél** | 5 | 5 mp futás: dagadtság −3, szomjúság +3, éhség +2, fáradtság +2 | +50 |

- Edzeni csak akkor lehet, ha a fáradtság 10 alatt van.
- Ha a macskára kattintasz, nyávog.
- A statisztikák a bal alsó sarokban, a pénz, a pontszám és a rekord felül látszik.

### Mikor hal meg a macska?

- ha az **éhség**, a **szomjúság** vagy a **dagadtság** 9 fölé megy,
- ha a **pénz** 0 alá megy.

Ilyenkor a játék újraindul. Ha megdöntötted a rekordot, az elmentődik ide:
`%AppData%\MacskaApp\rekordok.json`.

## Fordítás forrásból

Kell hozzá a [.NET 8 SDK](https://dotnet.microsoft.com/download) (vagy újabb) és Windows.

```
dotnet build macska.sln
dotnet run --project macska
```

Vagy nyisd meg a `macska.sln`-t Visual Studióban.

Egyetlen önálló exe (így készül a release):

```
dotnet publish macska/macska.csproj -c Release -r win-x64 --self-contained true ^
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true ^
  -p:IncludeAllContentForSelfExtract=true -p:EnableCompressionInSingleFile=true ^
  -p:DebugType=none -o publish
```

## Régebbi verziók

Az 1.0–4.0.0 verziók zipjei a [Releases](https://github.com/madarlevi/macska/releases) oldalon vannak.

## Licenc

A forráskód [MIT licenc](LICENSE) alatt érhető el.

A képek és hangok (a `macska/` mappában lévő `.png`, `.jpg` és `.mp3` fájlok)
nem tartoznak az MIT licenc alá, ezek a saját tulajdonosaik jogai alatt állnak.
