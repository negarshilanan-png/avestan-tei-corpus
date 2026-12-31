namespace AvestanCorpus.Models;

public class Vocabulary
{
    public int Id { get; set; }
    public string AvestanWord { get; set; } = string.Empty;      // Word in Din-Dabireh script
    public string Transliteration { get; set; } = string.Empty;  // Latin transliteration
    public string PartOfSpeech { get; set; } = string.Empty;     // e.g., Noun, Verb, Adjective
    public string MeaningFa { get; set; } = string.Empty;        // Persian meaning
    public string MeaningEn { get; set; } = string.Empty;        // English meaning
    public string? SourceRef { get; set; }                       // Text reference, e.g., Y.9.1
}
