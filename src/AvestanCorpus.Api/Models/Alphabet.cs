namespace AvestanCorpus.Models;

public class Alphabet
{
    public int Id { get; set; }
    public string AvestanChar { get; set; } = string.Empty;      // e.g., 𐬀
    public string Transliteration { get; set; } = string.Empty;  // e.g., a
    public string Name { get; set; } = string.Empty;             // Letter name
    public string Type { get; set; } = string.Empty;             // Vowel / Consonant
    public string DescriptionFa { get; set; } = string.Empty;    // Persian description
    public string DescriptionEn { get; set; } = string.Empty;    // English description
}
