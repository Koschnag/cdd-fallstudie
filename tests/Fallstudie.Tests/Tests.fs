module Fallstudie.Tests

open System.IO
open Xunit

let rec private wurzel dir =
    if Directory.Exists(Path.Combine(dir, ".spot")) then dir
    else
        let e = Directory.GetParent dir
        if isNull e then failwith "Repo-Wurzel nicht gefunden" else wurzel e.FullName

let private root = wurzel (Directory.GetCurrentDirectory())
let private gen name = File.ReadAllText(Path.Combine(root, "tex", "generiert", name))
let private kapitel name = File.ReadAllText(Path.Combine(root, "tex", "kapitel", name))

[<Fact; Trait("spot", "spec-stand-der-technik-test-1")>]
let ``Stand der Technik nennt alle Stränge`` () =
    let t = gen "standderwerk.tex"
    for begriff in [ "Model-Driven"; "Behaviour-Driven"; "Counterexample-Guided"; "AlphaCodium"; "Tessl"; "Kiro"; "Spec Kit" ] do
        Assert.True(t.Contains begriff, sprintf "Stand der Technik muss %s nennen" begriff)

[<Fact; Trait("spot", "spec-stand-der-technik-test-2")>]
let ``Stand der Technik grenzt die Neuheit ab`` () =
    let t = kapitel "02-stand-der-technik.tex"
    Assert.True(t.Contains "Drift")
    Assert.True(t.Contains "gemessen")

[<Fact; Trait("spot", "spec-bedrohungen-test-1")>]
let ``Bedrohungen nennen die kritischen Threats`` () =
    let t = gen "bedrohungen.tex"
    for b in [ "Spec"; "Pflege"; "Teile"; "MDA"; "Validität" ] do
        Assert.True(t.Contains b, sprintf "Bedrohungen muss %s nennen" b)

[<Fact; Trait("spot", "spec-bedrohungen-test-2")>]
let ``Jede Bedrohung traegt eine Gegenmassnahme`` () =
    // Tabelle hat zwei Spalten je Zeile (Bedrohung & Gegenmaßnahme); kein leeres Gegenmaßnahmen-Feld.
    let t = gen "bedrohungen.tex"
    Assert.DoesNotMatch(@"&\s*\\\\", t)  // leere Gegenmaßnahme = Spalte nur Whitespace

[<Fact; Trait("spot", "spec-ist-zustand-live-test-1")>]
let ``Ist-Zustand liefert generierte Makros`` () =
    let t = gen "ist-zustand.tex"
    Assert.Contains("\\newcommand{\\istCddKnoten}", t)
    Assert.Contains("\\newcommand{\\istRunenrufSpecs}", t)

[<Fact; Trait("spot", "spec-ist-zustand-live-test-2")>]
let ``Ist-Zustand-Zahlen sind plausibel (nicht null)`` () =
    let t = gen "ist-zustand.tex"
    Assert.Matches(@"istCddKnoten\}\{[1-9][0-9]*\}", t)
    Assert.Matches(@"istRunenrufKnoten\}\{[1-9][0-9]*\}", t)
    Assert.Matches(@"istRunenrufSpecs\}\{[1-9][0-9]*\}", t)

[<Fact; Trait("spot", "spec-ableitung-outputs-test-1")>]
let ``Thesis und Paper teilen dieselben Kapitel-Quellen`` () =
    let thesis = File.ReadAllText(Path.Combine(root, "tex", "fallstudie.tex"))
    let paper = File.ReadAllText(Path.Combine(root, "tex", "paper.tex"))
    Assert.Contains("kapitel/02-stand-der-technik", thesis)
    Assert.Contains("kapitel/02-stand-der-technik", paper)

[<Fact; Trait("spot", "spec-ableitung-outputs-test-2")>]
let ``Slides existieren als eigene Ausgabe aus derselben Quelle`` () =
    Assert.True(File.Exists(Path.Combine(root, "tex", "slides.tex")))

[<Fact; Trait("spot", "spec-methode-reproduzierbar-test-1")>]
let ``Methode beschreibt den vollen Zyklus`` () =
    let t = kapitel "03-methode.tex"
    for schritt in [ "derive-tests"; "validate"; "sync-code"; "sync-tests"; "Pull Request" ] do
        Assert.True(t.Contains schritt, sprintf "Methode muss %s beschreiben" schritt)

[<Fact; Trait("spot", "spec-methode-reproduzierbar-test-2")>]
let ``Konvergenz ist operational definiert`` () =
    let t = kapitel "03-methode.tex"
    for status in [ "Aligned"; "Diverged"; "Orphaned"; "Pending" ] do
        Assert.True(t.Contains status, sprintf "Methode muss %s definieren" status)

[<Fact; Trait("spot", "spec-beleg-dogfooding-test-1")>]
let ``Dogfooding belegt den tools-Fund`` () =
    let t = kapitel "04-fallprojekte.tex"
    Assert.True(t.Contains "tools/")
    Assert.True(t.Contains "Ko-Evolution")

[<Fact; Trait("spot", "spec-beleg-dogfooding-test-2")>]
let ``Selbstmodell ist als CI-validiert benannt`` () =
    let t = kapitel "04-fallprojekte.tex"
    Assert.True(t.Contains "Selbstmodell")

[<Fact; Trait("spot", "spec-oekonomie-roadmap-test-1")>]
let ``Kostenanspruch ist als Hypothese markiert`` () =
    let t = kapitel "05-oekonomie.tex"
    Assert.True(t.Contains "Hypothese")
    Assert.True(t.Contains "Mistral")

[<Fact; Trait("spot", "spec-oekonomie-roadmap-test-2")>]
let ``Souveraenitaets-Erzaehlung ist vorhanden`` () =
    let t = kapitel "05-oekonomie.tex"
    Assert.True(t.Contains "europäische" || t.Contains "Souveränität")
