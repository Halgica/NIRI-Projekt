# Kolosej — prototip

Prototip igre iz dokumenta **KOLOSEJ — Macro Design Document** (mapa `Dokumentacija` uz projekt).

## Pokretanje

1. Otvori projekt u Unityju **6000.3.24f1**.
2. Otvori scenu `Assets/Scenes/MainMenu.unity` i pokreni Play.
3. Build: **File → Build Profiles → Windows**, scene `MainMenu` i `Arena`.

Argumenti builda:

| Argument | Što radi |
|---|---|
| `-provjera` | provjerni način iz Priloga C (F1–F6) |
| `-benchmark` | mjerenje frameova u Areni (Prilog A) |
| `-benchmark-runde` | mjerenje memorije kroz deset rundi (Prilog A) |

## Što radi

| Sustav | Stanje |
|---|---|
| Kretanje, dodge, kamera | radi |
| Mač i luk, strijele | radi |
| Privremeno oružje | samo koplje |
| Mačevalac | radi |
| Valovi | tri vala Mačevalaca |
| Nadogradnje | izbor jedne od tri nakon vala (klik ili 1/2/3) |
| Oduševljenje publike | raste od pogodaka i ubojstava |
| Publika na tribinama | reagira na oduševljenje |
| Bacanje iz publike | napitak na jednom pragu |
| HUD | zdravlje, strijele, val, neprijatelji, slava, oduševljenje, oružja |
| Kraj runde | natpis pobjede ili poraza, povratak u meni |
| Glavni meni | Nova igra, Postavke (glasnoća), Izlaz, najbolji rezultat |
| Provjerni način | radi; F1 i F4 bacaju zamjenski predmet |
| Benchmark alat (`Assets/_Tools/`) | radi; **ne mijenjaj ga** |

## Poznati problemi

- Prototip nije prošao code review.
