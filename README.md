# CDD-Fallstudie

Wissenschaftliche Fallstudie zu **cong-driven-development (CDD)**: spec-, modell- und
konvergenz-getriebene Softwareentwicklung mit LLMs — als Alternative zum iterativen
Agentic Coding.

**These:** Ein billiges, fälschungssicheres Orakel (das gemessene Konvergenz-Gate) macht
den Generator austauschbar. Bei festem Konvergenzkriterium wird Codeerzeugung vom Urteils-
zum Suchproblem — lösbar mit günstigeren Modellen plus Wiederholung. Validierung: Phase 1
Opus für ein stabiles Produkt, Phase 2 **Mistral** ersetzt Claude (Kostenbeleg + EU-Souveränität).

## Die drei Säulen
| Säule | Repo |
|---|---|
| Werkzeug (IDE) | [cong-driven-development](https://github.com/Koschnag/cong-driven-development) |
| Abgeleitetes Projekt | [runenruf](https://github.com/Koschnag/runenruf) |
| **Diese Fallstudie** | hier |

## Aufbau (selbst spec-driven)
- `.spot/` — der SPOT der Fallstudie: These (Prämissen), Methodik (ADRs), Stand der Technik
  (Knowledge), Taxonomie (Terms), Bedrohungen (Risks), Kapitel-Verträge (Specs).
- `tex/` — eine Quelle, mehrere Ausgaben: `fallstudie.tex` (Masterarbeit), `paper.tex`,
  `slides.tex` — alle teilen `tex/kapitel/`.
- `tex/generiert/` — aus dem SPOT + Live-Ist-Zustand generiert (nicht von Hand).
- `scripts/` — F#-Generatoren (`spot2tex.fsx`, `ist-zustand.fsx`).
- `tests/` — F#-Belege: jede Kapitel-Spec wird gegen den generierten Text geprüft.

## Bauen
```bash
dotnet fsi scripts/spot2tex.fsx
dotnet fsi scripts/ist-zustand.fsx ../cong-driven-development ../runenruf tex/generiert/ist-zustand.tex
dotnet test tests/Fallstudie.Tests
# PDFs: in der CI via LaTeX; lokal latexmk -lualatex tex/fallstudie.tex
```
Releases (Tag `v*`) liefern die fertig kompilierten PDFs. Lizenz: MPL-2.0.
