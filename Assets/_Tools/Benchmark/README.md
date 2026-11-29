# Benchmark alat

**Ne mijenjaj datoteke u ovom folderu.** Izmjena poništava mjerenja (MDD Prilog A).

## Pokretanje (iz builda)

```
Kolosej.exe -benchmark
Kolosej.exe -benchmark-runde
```

- `-benchmark`: učitava Arenu, pokreće scenarij finala s fiksnim seedom (30 neprijatelja, svaki četvrti Strijelac), 60 s. Zapisuje vremena frameova.
- `-benchmark-runde`: deset rundi Meni → Arena → Meni. Nakon svake zapisuje managed memoriju, broj živih objekata i najdulji frame tijekom prijelaza.

Rezultati: `benchmark_*.csv` u `Application.persistentDataPath`, sažetak u `Player.log` (redovi s oznakom `[Benchmark]`).

## Ugovor s igrom

Alat ne zna za kod igre. Igra mora registrirati adaptere iz `BenchmarkHooks.cs`:

| Sučelje | Gdje | Što radi |
|---|---|---|
| `IBenchmarkMenu` | scena Meni | `StartNewGame()` pokreće igru istim putem kao gumb Nova igra |
| `IBenchmarkArena` | scena Arena | scenarij (neranjiv igrač, automatski napad, oduševljenje Pomahnitala), stvaranje neprijatelja po ID-u, povratak u meni |

Ako refaktoriraš igru, adapteri moraju i dalje raditi.
