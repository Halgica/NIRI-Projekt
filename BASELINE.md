# Baseline

## Projekt

- **Unity verzija:** 6000.3.24f1
- **Commit / tag:** `baseline` (caaaad8d42104569b2fe84661ada76329c144eb8)
- **Referentno računalo:** Intel Core i5-13600KF, AMD Radeon RX 7800 XT (16 GB), 32 GB RAM, Windows 11
- **Build:** `ProjektniZadatakKolosej.exe` (Windows, Veličina builda: 572MB)

### Kako se pokreće

1. Otvori projekt u Unity 6000.3.24f1, scena `MainMenu` je prva u Build Profiles.
2. Build: File -> Build Profiles -> Windows -> Build.
3. Benchmark (iz foldera builda, PowerShell):

```
.\ProjektniZadatakKolosej.exe -benchmark -screen-fullscreen 1 -screen-width 1920 -screen-height 1080
.\ProjektniZadatakKolosej.exe -benchmark-runde -screen-fullscreen 1 -screen-width 1920 -screen-height 1080
```

Rezultati: `%USERPROFILE%\AppData\LocalLow\DefaultCompany\ProjektniZadatakKolosej\`

## Struktura

### Scene

| Scena | Glavni objekti | Uloga |
|---|---|---|
| `MainMenu` | `MenuCanvas` (`MainMenuController`, `BenchmarkMenuAdapter`), `MenuCanvas/Main` (gumbi NovaIgra, Postavke, Izlaz), `MenuCanvas/SettingsPanel` (`SettingsPanel`), prefab `UI_LoadingScreen` (`LoadingScreen`), `EventSystem`, `Main Camera` | glavni meni, postavke glasnoće, najbolji rezultat, prijelaz u Arenu |
| `Arena` | `Game/Systems` (13 sustava, vidi dolje), `Game/Pool` (`PrefabPool`), `Game/Publika` (`CrowdView`, 442 sjedala), prefab `Gladiator`, `HUDCanvas` (`HudPresenter`, `UpgradePanelPresenter`, `UpgradePanel/Card_1–3`), `Main Camera` (`CameraRig`), `Arena` (pod, zid, `Gates` sa 4 × `ArenaGate`: NE, SE, SW, NW), `GlobalVolume`, prefab `UI_LoadingScreen`, `EventSystem` + ~1350 instanci Synty prefaba okoline (daske, trava, drveće, zidovi, 21 × `Fire`) | igra: valovi, borba, publika, HUD, izbor nadogradnje |
| `SampleScene` | prazna scena iz predloška | ne koristi se, ali je u buildu |

Objekt `Game/Systems` u Areni drži: `ArenaContext`, `GameFlow`, `TimeController`, `WaveDirector`, `EnemyFactory`, `EnemyRegistry`, `ProjectileSystem`, `CrowdDirector`, `CrowdThrower`, `UpgradeController`, `PlayerInputReader`, `BenchmarkArenaAdapter`, `ProvjeraMode`.

### Skripte po sustavima

Sve skripte su u `Assets/_Kolosej/Scripts/` (assembly `Kolosej.asmdef`, namespace `Kolosej.*`).

| Sustav | Mapa | Skripte | Napomena |
|---|---|---|---|
| Jezgra i tok igre | `Core/` | `ArenaContext`, `GameFlow`, `RunState`, `TimeController`, `GameEvents`, `PrefabPool`, `CommandLine`, `Layers`, `Lazy`, `Format` | `ArenaContext` je korijen kompozicije Arene i statički singleton; `GameEvents` je statička sabirnica događaja |
| Igrač | `Player/` | `Gladiator`, `GladiatorMotor`, `GladiatorCombat`, `GladiatorAnimation`, `PlayerInputReader`, `PlayerCommands`, `GladiatorAutoPilot`, `PlayerStats`, `PlayerVitals` | `PlayerStats`, `PlayerVitals` su čisti C# modeli; `GladiatorAutoPilot` vodi igrača u benchmarku |
| Borba | `Combat/` | `ProjectileSystem`, `Projectile`, `WeaponLoadout`, `DamageInfo` (+ `IDamageable`) | |
| Neprijatelji | `Enemies/` | `Enemy`, `EnemyFactory`, `EnemyRegistry` | samo Mačevalac |
| Valovi | `Waves/` | `WaveDirector`, `ArenaGate` | tri vala zapisana u kodu |
| Nadogradnje | `Upgrades/` | `UpgradeController`, `UpgradeDatabase`, `UpgradeSet` | 8 nadogradnji zapisano u kodu |
| Publika | `Crowd/` | `CrowdDirector`, `CrowdView`, `CrowdThrower`, `ThrownItem`, `DropMarker`, `GroundPickup`, `PickupEffects` | `CrowdDirector` računa oduševljenje, `CrowdView` crta gledatelje |
| UI | `UI/` | `MainMenuController`, `SettingsPanel`, `LoadingScreen`, `HudPresenter`, `UpgradePanelPresenter`, `ButtonFeedback`, `GameSettings`, `SceneNames` | `GameSettings` sprema rekord i glasnoću u `postavke.txt` |
| Kamera | `Feedback/` | `CameraRig` | |
| Podaci (ScriptableObject) | `Data/` (kod), `Assets/_Kolosej/Data/` (asseti) | `PlayerConfig` (`Igrac.asset`), `EnemyDefinition` (`Macevalac.asset`), `WeaponDefinition` (`Mac`, `Luk`, `Koplje`), `PickupDefinition` (`Korisno_Napitak`, `Korisno_Koplje`), `CrowdConfig` (`Publika.asset`), `CrowdViewProfile` (`IzgledPublike.asset`), `ProvjeraConfig` (`Provjera.asset`), `UpgradeDefinition`, `ThrowableDefinition`, `GameEnums` | nadogradnje i valovi nemaju assete |
| Alati | `DevTools/` | `BenchmarkMenuAdapter`, `BenchmarkArenaAdapter`, `ProvjeraMode` | spajaju `Assets/_Tools/` (benchmark, ne mijenja se) s igrom |

## Prvo mjerenje

Uvjeti: obični (ne Development) build, 1920×1080, cijeli ekran, VSync isključen, ostale aplikacije zatvorene, bez diranja računala tijekom mjerenja. Svako mjerenje ponovljeno 3 puta, uzet je medijan.

### -benchmark

| | Run 1 | Run 2 | Run 3 | **Medijan** |
|---|---|---|---|---|
| Medijan framea (ms) | 3.14 | 3.11 | 3.16 | **3.14** |
| p95 (ms) | 4.43 | 4.43 | 4.43 | **4.43** |
| Max (ms) | 24.43 | 18.47 | 18.78 | **18.78** |
| p99 (ms) | 5.04 | 5.12 | 5.11 | 5.11 |
| Prosjek FPS | 299.9 | 301.1 | 299.7 | 299.9 |

Najviše 30 neprijatelja i 1 projektil istovremeno. Strijelac ne postoji, pa benchmark umjesto njega stvara Mačevalca.

### -benchmark-runde

| | Run 4 | Run 5 | Run 6 | **Medijan** |
|---|---|---|---|---|
| Managed memorija u meniju, runda 0 (MB) | 2.77 | 2.76 | 2.76 | **2.76** |
| Managed memorija nakon runde 10 (MB) | 7.04 | 7.30 | 7.19 | **7.19** |
| Rast managed memorije, runda 1 → 10 (MB) | 3.38 | 3.64 | 3.50 | **3.50** |
| Živi objekti nakon runde 10 | 4479 | 4479 | 4479 | **4479** |
| Rast živih objekata, runda 1 → 10 | 0 | 4 | 0 | **0** |
| Najdulji frame prijelaza (ms) | 271.76 | 266.24 | 276.00 | **271.76** |

Prijelaz u Arenu: prvi ~270 ms, svaki sljedeći 107–121 ms. Prijelaz u meni: 8–12 ms. Managed memorija raste ~0,39 MB po rundi, a broj živih objekata ostaje isti.

### Profiler (Development Build, -benchmark)

| Stavka | Vrijednost |
|---|---|
| Batches | 2.69k |
| SetPass pozivi | 97 |
| Trokuti / vrhovi | 4.9M / 8.1M |
| Memorija tekstura | 419.6 MB |
| Memorija meshova | 66.0 MB |
| Ukupna memorija | 0.93 GB |
| GC alokacije po frameu | 11.7 KB u 462 alokacije (10.4 KB iz `CrowdView.Update`) |
| CPU / GPU po frameu | 3.80 ms / 2.79 ms (Development Build je sporiji od običnog) |

Snimka Profilera: `ProfilerCaptures/Normal-Run.data`

![Profiler: pregled framea](ProfilerCaptures/Normal-Run.png)

![Profiler: GC alokacije po frameu](Screenshots/Profiler-GC.png)

![Profiler: Rendering](Screenshots/Profiler-GPU.png)

![Profiler: Memory](Screenshots/Profiler-Memory.png)

## Uočeni problemi

Svi problemi zabilježeni su na stanju `baseline`, ništa još nije popravljeno.

Izvori: `Player.log` i CSV-ovi iz -benchmark (3×) i -benchmark-runde (3×), Profiler na Development Buildu.

| # | Skupina | Gdje | Kako se vidi | Ugroženi kriterij |
|---|---|---|---|---|
| 1 | Arhitektura | `HudPresenter.OnGlory`, pozvan iz događaja `System.Action<int>` | Stack trace u Player.log (-benchmark-runde): događaj slave poziva `HudPresenter.OnGlory` na već uništenom objektu. Javlja se tek od 2. runde, nikad u 1. HUD iz prethodne Arene ostaje pretplaćen na događaj nakon izmjene scene. | R1.8, R1.4 |
| 2 | Arhitektura | stanje koje preživljava izmjenu scene | -benchmark-runde: managed memorija raste ~0,39 MB po rundi (2.76 -> 7.19 MB), a broj živih Unity objekata stoji na 4479. | R2.6 |
| 3 | Arhitektura | `MainMenuController.Start` (async) | Stack trace: `AsyncMethodBuilderCore.ThrowAsync` -> `UnitySynchronizationContext` -> `Component.get_gameObject`. Asinkroni kod nastavlja raditi nakon što je objekt uništen -> nije vezan uz životni vijek scene. | R1.4 |
| 4 | Arhitektura | `HudPresenter.Update` | Profiler: HUD alocira 208 B u svakom frameu, i kad se ništa na ekranu ne mijenja. HUD se osvježava prozivanjem svaki frame, a ne na promjenu stanja. | R1.8, R2.4 |
| 5 | Performanse | `Kolosej.Crowd.CrowdView.Update` | Profiler: 462 GC alokacije / 11.7 KB po frameu, od toga 10.4 KB iz `CrowdView.Update`; ujedno najskuplja skripta (0.52 ms self). GC Used Memory u Memory modulu raste u obliku pile, svaki pad je skupljanje smeća. | R1.11, R2.4 |
| 6 | Performanse | prijelaz Meni -> Arena | -benchmark-runde: najdulji frame prijelaza 271.76 ms (medijan prvog prijelaza), svaki sljedeći 107–121 ms. Prijelaz u meni samo 8–12 ms. Igra se zamrzne pri učitavanju Arene. | R2.7 |
| 7 | Performanse | ispis pri spawnu neprijatelja | Player.log: linija „Spawn Mačevalac na vratima …“ za svaki spawn, 132–166 po -benchmark pokretanju i ~430 po -benchmark-runde. `Debug.Log` u običnom buildu troši vrijeme i alocira (string, stack trace, zapis na disk). | R2.4 |
| 8 | Ispravnost | `HudPresenter.OnGlory` -> `TMP_Text.rectTransform` | 188–216 `NullReferenceException` po pokretanju -benchmark-runde, u svakoj rundi od 2. nadalje. | R1.4 |
| 9 | Ispravnost | `Kolosej.UI.MainMenuController.Start` | `NullReferenceException` u svakom -benchmark pokretanju (3/3), odmah na početku dok benchmark preskače meni. | R1.4 |
| 10 | Cjevovod | scenarij benchmarka | Player.log: „Strijelac ne postoji; umjesto njega stvara se Mačevalac.“ Najviše 1 projektil istovremeno. Izmjereni scenarij nije ciljni (Prilog B: neprijatelji / projektili), pa baseline podcjenjuje opterećenje. | R2.4 (mjerenje) |
| 11 | Cjevovod | `Application.persistentDataPath` | Rezultati i postavke idu u `LocalLow\DefaultCompany\ProjektniZadatakKolosej\`: Company Name nije postavljen. Promjena kasnije mijenja putanju te se gube bilo kakvi spremljeni podaci. | R2.8 |

## Snimke

![Benchmark u Areni (-benchmark)](Screenshots/Kolosej-Game.png)

![Benchmark rundi (-benchmark-runde)](Screenshots/Kolosej-Game2.png)