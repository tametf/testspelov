// SPDX-License-Identifier: GPL-3.0-or-later
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SpelovanjeSlova.Pages;

public class IndexModel : PageModel
{
    public const int SlovaPoRedu = 7;

    // Slova koja se prikazuju u tabeli
    public IReadOnlyList<char> Slova { get; } = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToList();

    // Kako se engleska slova izgovaraju (pregledač ovo čita kao tekst)
    private static readonly Dictionary<string, string> Izgovor = new()
    {
        ["A"] = "ay",  ["B"] = "bee", ["C"] = "see", ["D"] = "dee", ["E"] = "ee",
        ["F"] = "eff", ["G"] = "gee", ["H"] = "aitch", ["I"] = "eye", ["J"] = "jay",
        ["K"] = "kay", ["L"] = "el",  ["M"] = "em",  ["N"] = "en",  ["O"] = "oh",
        ["P"] = "pee", ["Q"] = "cue", ["R"] = "ar",  ["S"] = "ess", ["T"] = "tee",
        ["U"] = "you", ["V"] = "vee", ["W"] = "double you", ["X"] = "ex",
        ["Y"] = "why", ["Z"] = "zee"
    };

    // Isti rečnik kao JSON tekst, da ga JavaScript može pročitati
    public string IzgovorJson => JsonSerializer.Serialize(Izgovor);

    // Izvršava se kada pregledač otvori stranicu (GET /)
    public void OnGet()
    {
    }

    // Izvršava se na zahtev GET /?handler=Reci&slovo=C i vraća JSON
    public IActionResult OnGetReci(string slovo)
    {
        if (!string.IsNullOrEmpty(slovo) && slovo.Length == 1
            && Reci.PoSlovu.TryGetValue(char.ToUpperInvariant(slovo[0]), out var reci))
        {
            return new JsonResult(reci);
        }
        return NotFound();
    }
}
