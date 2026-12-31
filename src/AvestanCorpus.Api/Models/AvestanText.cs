namespace AvestanCorpus.Models;

public class AvestanText
{
    public int Id { get; set; }
    public string Reference { get; set; } = string.Empty; // e.g., Y.9.1
    public string AvestanScript { get; set; } = string.Empty; // Avestan Unicode text (RTL)
    public string Transliteration { get; set; } = string.Empty; // Latin transliteration (LTR)
    public string TranslationEn { get; set; } = string.Empty; // English translation
    public string TranslationFa { get; set; } = string.Empty; // Persian translation
    public string? Notes { get; set; } // Optional scholarly/Bartholomae notes
}
