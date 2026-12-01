# Mini TDD

## Problem

- **[Nepotrebno velika količina smeća za GC]** (BASELINE #5): U trenutnom projektu nalazi se skripta koja stvara konstantne velike količine smeća koje onda GC otklanjava te tako bezveze trošimo resurse. Ugrožava R1.11.
- **[HUD se osvježava svaki frame ]** (BASELINE #4): Ponovo trošimo resurse nepotrebno osvježavanjem HUD-a omjesto samo kada se nešto promijeni. Ugrožava R2.4.
- **[prijelaz Meni -> Arena]** (BASELINE #6): Za arenu nam treba nešto vremena da se učita te omjesto zamrzavanja igre trebali bi imati neki loading screen kako bi poboljšali dojam igre. Ugrožava R2.7.
- **[Null reference exceptions u buildu]** (BASELINE #8): Null reference exceptions nebi trebali ni u main branchu bit, a ne u buildu prototipa. Ugrožava R1.4.

## Ciljna struktura

Sustavi su podijeljeni u četiri sloja.
Ovisnosti idu samo prema dolje: prikaz zna za sustave, sustavi za stanje runde, stanje runde za podatke, a nijedan niži sloj ne zna za viši. Prikaz dobiva promjene kroz događaje i stanje mijenja samo izričitom naredbom igrača. Podaci se tijekom igre ne mijenjaju.

```mermaid
flowchart TD
    subgraph Prikaz["Prikaz (UI i publika)"]
        HUD[HudPresenter]
        UP[UpgradePanel]
        PP[PausePanel]
        RP[ResultPanel]
        CV[CrowdView]
    end
    subgraph Sustavi["Sustavi (pravila igre)"]
        GF[GameFlow]
        WD[WaveDirector]
        UC[UpgradeController]
        CD[CrowdDirector]
        EF[EnemySpawner]
    end
    subgraph Stanje["Stanje runde (novo za svaku rundu)"]
        RS[RunState]
        PS[PlayerStats]
        PV[PlayerVitals]
        US[UpgradeSet]
    end
    subgraph Podaci["Podaci (ScriptableObject)"]
        PC[PlayerConfig]
        UD[UpgradeDefinition]
        WV[WaveDefinition]
        ED[EnemyDefinition]
    end
    Prikaz ---> Sustavi
    Sustavi -.-> Prikaz
    Sustavi --> Stanje
    Stanje --> Podaci
```


| Sloj | Sadrži | Odgovornost |
|---|---|---|
| Prikaz | `HudPresenter`, `UpgradePanel`, `PausePanel`, `ResultPanel`, `CrowdView` | prikazuje stanje kroz događaje (ne računa, ne ispravlja i ne ograničava vrijednosti igre) |
| Sustavi | `GameFlow`, `WaveDirector`, `UpgradeController`, `CrowdDirector`, `EnemySpawner` | pravila igre: tok runde (odbrojavanje, val, izbor nadogradnje, pauza, rezultat), spawn, ponuda nadogradnji, slava |
| Stanje runde | `RunState`, `PlayerStats`, `PlayerVitals`, `UpgradeSet` | brojke trenutne runde, statovi se računaju iz podataka i nadogradnji (stvara se novo za svaku rundu) |
| Podaci | `PlayerConfig`, `UpgradeDefinition`, `WaveDefinition`, `EnemyDefinition` | početne vrijednosti i sadržaj (nadogradnje, valovi, neprijatelji); dodaju se i mijenjaju bez koda |

## Obrasci

| Obrazac | Gdje | Zašto | Alternativa |
|---|---|---|---|
| Observer | Kod evenata poput `GloryChange` i ostalih koji šalju promjene HUD-u | Trenutno prototip koristi "loš" observer pattern sa statičkim klasama koje zadržavaju stare reference te stvaraju NRE-ove, te se to treba popraviti | Ostaviti statičke evente i dodati unsubscribovanje gdje je potrebno |
| State machine | `GameFlow`, Protivnici, igrač | Trenutno više skripta kontrolira koje je stanje igre (kad se valovi stvaraju kada počinje odbrojavanje...), te je to lako mjesto za nešto pogriješiti i napraviti mnogo nepotrebnih bugova | Klasa za svaki state (korisno kod kompliciranijih stateova poput našeg timskog :) ) |
| ScriptableObjects | `WaveDefinition`, Weapon stats... | Projekt zahtjeva mogućnost dodavanja novih valova i oružja bez mjenjanja koda | JSON sa statovima |
| Object pooling | `PrefabPool` već postoji no ne koristi se za sve za što bi se mogo (projektili jer ih još nema i objekti koje gledatelji bacaju) | Bolje performanse zbog manjeg korištenja skupljih operacija poput instanciranja i uništavanja | Nastavak bez object poolinga |

## Plan refaktoriranja

| # | Korak | Kriterij | Gotovo kad |
|---|---|---|---|
| 1 | Događaji na razini scene, ispravne odjave | R1.4, R1.8 | 0 iznimki, memorija ravna kroz 10 rundi |
| 2 | `CrowdView` bez alokacija po frameu | R1.11 | mjerenje prije/poslije u MJERENJA.md |
| 3 | Nadogradnje kao podaci, `PlayerStats` prema 5.10 | R1.5, R1.9, R1.3 | nova nadogradnja radi bez koda |
| 4 | Valovi kao podaci | R1.6 | novi val radi bez koda |
| 5 | UI samo prikazuje, a tok vodi `GameFlow` | R1.8 | UI mijenja stanje samo naredbom igrača |
| 6 | Pauza, ekran rezultata, Ponovo | R1.1, R1.3 | cijeli loop, Ponovo kreće od nule |
| 7 | Mačevalac sa stanjima i pripremom napada | R1.2 | jedno aktivno stanje, vidljiva priprema |
| 8 | Stabilnost: pool, čišćenje neprijatelja | R1.4 | 5 rundi bez iznimke → `m2` |
| 9 | Oduševljenje (5.4) i bacanje predmeta (5.5, 5.3) | R1.7 | sva četiri predmeta, pragovi iz podataka |
| 10 | Kontrole (pogl. 3) i pet povratnih informacija (pogl. 7) | R1.10, R1.13 | ručna provjera u buildu |
| 11 | Provjerna sekvenca i predaja | R1.9, R1.14 | Prilog C prolazi, build iz čistog foldera → `m3` |

Redosljed je takav zbog preporučenog reda iz fila Zadaci i bodovanje te su poredani istim poredkom kao i zadaci ondje.

## R1.5 i R1.6

Prema planu za valove i nadogradnje bi se koristili ScriptableObjects.
Tako bi se dodavanje novih odrađivalo kreacijom novog ScriptableObjekta i promjenom podataka zapisanih u njega, dakle bez promjena u kodu.

## Mjerenje

Sva mjerenja prema Prilogu A: obični build, 1920×1080, VSync isključen, isto računalo, 3 ponavljanja, medijan.

| Što | Kad | Alat |
|---|---|---|
| Iznimke u Player.log | nakon svakog koraka | `Player.log` |
| Managed memorija i objekti kroz 10 rundi, najdulji frame prijelaza | baseline, nakon koraka 1, kraj M2 i M3 | `-benchmark-runde` |
| Medijan, p95, max framea | baseline, prije i poslije koraka 2, kraj M2 i M3 | `-benchmark` |
| GC alokacije po frameu i njihov izvor | prije i poslije koraka 2 | Profiler (Development Build) |


Svaki unos u `MJERENJA.md` sadrži commit prije i poslije, uvjete, vrijednosti i snimku Profilera.

## Odstupanja tijekom rada

| Datum | Odstupanje od plana | Razlog |
|---|---|---|
| | | |