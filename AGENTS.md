# Regeln für KI-Agenten in diesem Repo

1. **SPOT zuerst:** `.spot/` ist die Quelle der Fallstudie. Neue Aussagen entstehen als
   Knoten (These→Premise, Methodik→Decision, Vorläufer→Knowledge, Bedrohung→Risk,
   Kapitel-Beleg→Spec), dann `cdd derive-tests --write`, dann Text/Code.
2. **Gemessen, nicht behauptet:** Kapitel-Specs werden über F#-Tests gegen den generierten
   Text belegt; Convergence nie von Hand auf Aligned ohne grünen Test.
3. **Eine Quelle, mehrere Ausgaben:** Inhalt lebt in `tex/kapitel/`; Thesis, Paper und
   Slides inkludieren dieselben Dateien. Keine Aussage duplizieren.
4. **Ist-Zustand ist generiert:** Zahlen über die Projekte kommen aus `ist-zustand.fsx`,
   nie aus Handeingabe.
5. **Ehrlichkeit über Status:** Die Kostenthese ist Hypothese, nicht Ergebnis, bis der
   Mistral-Lauf (Phase 2) gemessen ist. So kennzeichnen.
6. **Kein Python im Repo.** Generatoren und Tests sind F#/.NET.
7. **Release-Tags (`v*`) nur nach explizitem Auftrag des Maintainers.**
