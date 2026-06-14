// Leitet LaTeX-Tabellen aus dem eigenen SPOT der Fallstudie ab (eine Quelle, mehrere Ausgaben).
// Aufruf: dotnet fsi scripts/spot2tex.fsx
// Erzeugt: tex/generiert/standderwerk.tex, taxonomie.tex, bedrohungen.tex

open System
open System.IO
open System.Text.Json

let spotDir = ".spot"
let outDir = "tex/generiert"
Directory.CreateDirectory outDir |> ignore

let alle =
    Directory.GetFiles(spotDir, "*.json")
    |> Array.map (fun f -> f, JsonDocument.Parse(File.ReadAllText f).RootElement)

let case (e: JsonElement) = e.GetProperty("Payload").GetProperty("Case").GetString()
let item (e: JsonElement) = e.GetProperty("Payload").GetProperty("Fields").GetProperty("Item")
let str (e: JsonElement) (n: string) =
    match e.TryGetProperty n with
    | true, v -> v.GetString()
    | _ -> ""

// LaTeX-Sonderzeichen maskieren
let esc (s: string) =
    s.Replace("\\", "\u0001")  // Backslash zuerst parken, am Ende einsetzen (sonst werden seine {} mit-escaped)
     .Replace("&", "\\&").Replace("%", "\\%").Replace("$", "\\$")
     .Replace("#", "\\#").Replace("_", "\\_")
     .Replace("{", "\\{").Replace("}", "\\}").Replace("~", "\\textasciitilde{}")
     .Replace("\u0001", "\\textbackslash{}")

let knoten c = alle |> Array.filter (fun (_, e) -> case e = c) |> Array.map snd |> Array.sortBy (fun e -> str (item e) (if c="KnowledgeNode" then "Title" elif c="RiskNode" then "Statement" else "Name"))

// --- Stand der Technik (Knowledge) ---
let sdw =
    knoten "KnowledgeNode"
    |> Array.map (fun e ->
        let it = item e
        let tk = it.GetProperty("Takeaways").EnumerateArray() |> Seq.map (fun x -> esc (x.GetString())) |> String.concat "; "
        sprintf "\\textbf{%s} & %s \\\\ \\addlinespace" (esc (str it "Title")) tk)
    |> String.concat "\n"
File.WriteAllText(Path.Combine(outDir, "standderwerk.tex"),
    "% generiert von spot2tex.fsx\n\\begin{longtable}{p{0.30\\textwidth}p{0.62\\textwidth}}\n\\toprule\n\\textbf{Ansatz} & \\textbf{Bezug \\& Abgrenzung} \\\\ \\midrule\n\\endhead\n" + sdw + "\n\\bottomrule\n\\end{longtable}\n")

// --- Taxonomie (Terms mit IsA auf term-anforderungsklasse) ---
let unterklassen =
    knoten "TermNode"
    |> Array.filter (fun e ->
        (item e).GetProperty("Relations").EnumerateArray()
        |> Seq.exists (fun r -> r.GetProperty("Case").GetString() = "IsA"
                                && r.GetProperty("Fields").GetProperty("Item").GetString() = "term-anforderungsklasse"))
    |> Array.map (fun e -> let it = item e in sprintf "\\item \\textbf{%s} --- %s" (esc (str it "Name")) (esc (str it "Definition")))
    |> String.concat "\n"
File.WriteAllText(Path.Combine(outDir, "taxonomie.tex"),
    "% generiert von spot2tex.fsx\n\\begin{itemize}\n" + unterklassen + "\n\\end{itemize}\n")

// --- Bedrohungen (Risks) ---
let bed =
    knoten "RiskNode"
    |> Array.map (fun e ->
        let it = item e
        sprintf "\\textbf{%s} (%s/%s) & %s \\\\ \\addlinespace"
            (esc (str it "Statement")) (str it "Likelihood") (str it "Impact") (esc (str it "Mitigation")))
    |> String.concat "\n"
File.WriteAllText(Path.Combine(outDir, "bedrohungen.tex"),
    "% generiert von spot2tex.fsx\n\\begin{longtable}{p{0.48\\textwidth}p{0.46\\textwidth}}\n\\toprule\n\\textbf{Bedrohung (W'keit/Impact)} & \\textbf{Gegenmaßnahme} \\\\ \\midrule\n\\endhead\n" + bed + "\n\\bottomrule\n\\end{longtable}\n")

printfn "Generiert: standderwerk.tex (%d), taxonomie.tex, bedrohungen.tex (%d)" (knoten "KnowledgeNode").Length (knoten "RiskNode").Length
