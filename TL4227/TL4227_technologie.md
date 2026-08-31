# TL4227 — technologický postup a řezné podmínky

**Zákazník:** VW · **Kundenzeichnung:** 0GC 311 293 · **Rohteil:** S13108.00
**Stroj:** Scherer Feinbau VDM („Scherer 80"), vertikální pick-up · **Řízení:** SINUMERIK 840D sl
**Materiál:** C45 / Cf53 (1.0503 / 1.1213), cca 200 HB · **Chlazení:** emulze 6–8 %
**Drsnost:** Rz 25, není-li určeno jinak (poz. 36) · **Hrany:** 0,2 (poz. 37)

> **Zdroj geometrie:** TL4227 je *Merkmalszeichnung* (výkres znaků 1–43), nikoli plně kótovaný
> výrobní výkres. V rohovém razítku: „Zeichnung ist entstanden aus F1.31122.01-1000_VBZ16
> vom 08.10.2015". Osové polohy jednotlivých průměrů v 1. upnutí na TL4227 **nejsou**.
> NC programy jsou proto parametrické — chybějící Z se doplní z modelu.

---

## 1. Nulový bod a upínací plochy

| | 1. Spannen | 2. Spannen |
|---|---|---|
| Offset | G54 | G55 |
| Z0 | obrobené volné čelo (odvrácené od sklíčidla) | obrobené volné čelo pravé strany = **základna A** |
| +Z | směrem do sklíčidla | směrem do sklíčidla |
| X0 | osa vřetena, DIAMON | osa vřetena, DIAMON |
| Anlagefläche (●) | čelo polotovaru proti dorazu čelistí | čelo obrobené v 1. upnutí |
| Spannfläche (▼) | vnější válcová plocha polotovaru | vnější válcová plocha z 1. upnutí |
| Mezioperační délka | min. 15,6 | zarovnáno na 14,6 ±0,1 (poz. 10) |

Kolmost 0,08 A-B (poz. 13) a rovnoběžnost 0,02 B (poz. 14) ve 2. upnutí stojí a padají
s čistotou dosedací plochy z 1. upnutí — bez otřepů, ofuk před založením.

---

## 2. Sled operací

### 1. Spannen (levá strana)
| OP | Operace | Nástroj |
|---|---|---|
| 10 | Zarovnání čela (hrubování + dokončení) → základ délek | T1 → T2 |
| 20 | Hrubování vnější kontury (CYCLE95 VARI=1), přídavek 0,3/Ø · 0,15 čelo | T1 |
| 30 | Dokončení vnější kontury (CYCLE95 VARI=5): Ø91,2 / Ø73,4 / Ø72,625 / Ø72,5 / Ø70,8 / Ø66,15 | T2 |
| 40 | Hrubování díry Ø59,97 (CYCLE95 VARI=3) | T3 |
| 50 | Dokončení díry **na Ø59,774 ±0,05** (přídavek 0,2/Ø na broušení) | T4 |
| 60 | Zápich / drážka (poz. 40 = 6,95 ±0,05; poz. 42 = 7,7 ±0,1) | T5 |
| 70 | Detail Z: R0,8 / 8° / 73° / 1,15 / 0,275 — kolmost 0,04 A-B | T6 |
| 80 | Sražení hran 0,2, odjehlení | T2 |

### 2. Spannen (pravá strana)
| OP | Operace | Nástroj |
|---|---|---|
| 10 | Zarovnání čela na celkovou délku 14,6 ±0,1 (odebrání ~1,0 mm) | T1 → T2 |
| 20 | Hrubování vnější kontury | T1 |
| 30 | Dokončení Ø93,5 +0,1, Ø92, kužel 30° ±1° | T2 |
| 40 | Odstupňování délek 13,5 / 11,5 ±0,05 při Ø72,5 / 6,9 / 1,15 | T2 |
| 50 | Detail Y: 95° / 60° / 45° / R1 / R0,3 / 4,55 / 1,95 / 0,3×45°, Prüfmaß 5,83° | T7 (tvarový) |
| 60 | Sražení hran, odjehlení | T2 |

---

## 3. Nástroje a řezné podmínky (C45/Cf53, ~200 HB)

| Poz. | Nástroj | VBD | vc [m/min] | f [mm/ot] | ap [mm] |
|---|---|---|---|---|---|
| T1 | Hrubovací vnější 95° | CNMG 120408-PM, P25 (GC4325) | 230–260 | 0,28–0,35 | 2,0–3,0 |
| T2 | Dokončovací vnější 93° | VBMT 160404-WF / wiper CNMG 120404-WF | 260–300 | 0,12–0,18 (wiper 0,22) | 0,25–0,5 |
| T3 | Vnitřní hrubovací | CCMT 09T308, tyč Ø40 antivibr. | 190–220 | 0,18–0,22 | 1,0–2,0 |
| T4 | Vnitřní dokončovací (Ø59,97) | CCGT 09T304-AL / DCGT 11T302, GC1115 | 220–250 | 0,08–0,12 | 0,10–0,20 |
| T5 | Zapichovací b = 3,0 mm | CoroCut 2-edge / MB-07 | 150–180 | 0,08–0,12 | — |
| T6 | Tvarový, detail Z | dle profilu z modelu | 140–170 | 0,06–0,10 | — |
| T7 | Tvarový, detail Y | dle profilu z modelu | 140–170 | 0,06–0,10 | — |

Programováno `G96` s omezením `LIMS` (doplnit max. otáčky vřetena), dokončování `SOFT` + `FFWON`.

---

## 4. Kritická místa

- **Ø59,97 +0,008 / 0 (poz. 2)** — **řešeno broušením.** Na soustruhu se díra obrábí pouze
  předběžně na **Ø59,774 ±0,05**, tj. přídavek `R72 = 0,2 na průměr` (0,1 na stranu).
  Požadavek na soustružený průjezd je rovnoměrný přídavek a čistý povrch (cca Rz 10–16),
  aby kotouč bral po celém obvodu stejně.
  *Sražení na vstupu do díry se soustruží 0,4×45°* — po broušení (+0,1/stranu) z něj zbude
  cca 0,3, kdežto sražení 0,2 by se smrsklo na 0,1.
- **Kruhovitost 0,01 (poz. 4)** a **rovnoběžnost 0,007 A (poz. 8)** — vztahují se k díře,
  takže je zajišťuje broušení, ne soustružení. **Potvrdit.**
- **11,5 ±0,05 bei Ø72,5 (poz. 12)** — kóta přes obě upnutí; přesnost dosednutí na základnu A
  jde přímo do tolerance. Kontrola prvního kusu + korekce délky.
- **Prüfmaße** (v oválu, kontrolní míry): poz. 27 = 73° ±1°, poz. 20 = 5,83° ±0,16°.
  Nejsou přímo obrobitelné, vyplývají z profilu — hlídat přes tvarový nástroj.

---

## 5. Struktura NC programů

```
TL4227_1SP.MPF   hlavní program 1. upnutí (R1–R7 průměry, R20–R24 délky,
                 R40–R50 úhly/rádiusy, R60–R66 osové polohy = DOPLNIT)
KON_1SP_A.SPF    vnější kontura pro CYCLE95
KON_1SP_I.SPF    vnitřní kontura (díra Ø59,97)
TL4227_2SP.MPF   hlavní program 2. upnutí (R67–R69 osové polohy = DOPLNIT)
KON_2SP_A.SPF    vnější kontura pro CYCLE95
```

Oba hlavní programy obsahují na začátku kontrolu úplnosti — dokud jsou osové parametry
nulové, program vypíše hlášení a zastaví se (`M0`). Nelze je omylem spustit nedoplněné.
