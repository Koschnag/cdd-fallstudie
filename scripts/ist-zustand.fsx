// Generiert den Live-Ist-Zustand beider Projekte als LaTeX-Makros.
// Aufruf: dotnet fsi scripts/ist-zustand.fsx <cdd-pfad> <runenruf-pfad> <out.tex>
// "Direkte Einbindung von Code und Ist-Zustand" — Zahlen kommen aus den echten .spot/-Ständen,
// nicht aus Handeingabe (spec-ist-zustand-live).

open System
open System.IO
open System.Text.Json

let args = fsi.CommandLineArgs |> Array.tail
let cddPfad      = if args.Length > 0 then args.[0] else "../cong-driven-development"
let runenrufPfad = if args.Length > 1 then args.[1] else "../runenruf"
let outPfad      = if args.Length > 2 then args.[2] else "tex/generiert/ist-zustand.tex"

let spotDir p = Path.Combine(p, ".spot")

let private dateien p =
    let d = spotDir p
    if not (Directory.Exists d) then
        failwithf "Säule fehlt: %s (kein .spot-Verzeichnis) — Ist-Zustand wäre unvollständig" d
    Directory.GetFiles(d, "*.json")

let private kindOf (f: string) =
    use doc = JsonDocument.Parse(File.ReadAllText f)
    doc.RootElement.GetProperty("Payload").GetProperty("Case").GetString()

let private conv (f: string) =
    use doc = JsonDocument.Parse(File.ReadAllText f)
    match doc.RootElement.TryGetProperty "Convergence" with
    | true, v -> v.GetString()
    | _ -> "Pending"

let private istId (f: string) = Path.GetFileNameWithoutExtension f

let zaehle p =
    let fs = dateien p
    let specs = fs |> Array.filter (fun f -> kindOf f = "SpecNode" && not ((istId f).Contains "-test-"))
    let tests = fs |> Array.filter (fun f -> kindOf f = "TestNode")
    let aligned = fs |> Array.filter (fun f -> conv f = "Aligned")
    {| Knoten = fs.Length
       Specs = specs.Length
       Tests = tests.Length
       Aligned = aligned.Length |}

let gitSha p =
    try
        let psi = Diagnostics.ProcessStartInfo("git", "rev-parse --short HEAD")
        psi.WorkingDirectory <- p
        psi.RedirectStandardOutput <- true
        psi.UseShellExecute <- false
        use proc = Diagnostics.Process.Start psi
        let o = proc.StandardOutput.ReadToEnd().Trim()
        proc.WaitForExit()
        if o = "" then "n/a" else o
    with _ -> "n/a"

let c = zaehle cddPfad
let r = zaehle runenrufPfad

let macro name (wert: obj) = sprintf "\\newcommand{\\%s}{%O}" name wert

let zeilen =
    [ "% AUTOMATISCH GENERIERT von scripts/ist-zustand.fsx — nicht von Hand ändern."
      macro "istCddKnoten" c.Knoten
      macro "istCddAligned" c.Aligned
      macro "istCddSha" (gitSha cddPfad)
      macro "istRunenrufKnoten" r.Knoten
      macro "istRunenrufSpecs" r.Specs
      macro "istRunenrufTests" r.Tests
      macro "istRunenrufAligned" r.Aligned
      macro "istRunenrufSha" (gitSha runenrufPfad)
      macro "istStudieGeneriert" (DateTime.UtcNow.ToString("yyyy-MM-dd")) ]

Directory.CreateDirectory(Path.GetDirectoryName outPfad) |> ignore
File.WriteAllText(outPfad, String.Join("\n", zeilen) + "\n")
printfn "Ist-Zustand geschrieben: %s (CDD %d Knoten, Runenruf %d Specs/%d Tests)" outPfad c.Knoten r.Specs r.Tests
