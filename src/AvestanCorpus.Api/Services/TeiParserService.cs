using System.Xml.Linq;
using AvestanCorpus.Models;

namespace AvestanCorpus.Services;

public class TeiParserService
{
    private static readonly XNamespace TeiNs = "http://www.tei-c.org/ns/1.0";

    public List<AvestanText> ParseYasna(string xmlFilePath)
    {
        var doc = XDocument.Load(xmlFilePath);
        var results = new List<AvestanText>();

        var stanzas = doc.Descendants(TeiNs + "div")
            .Where(d => (string?)d.Attribute("type") == "stanza");

        foreach (var stanza in stanzas)
        {
            var id = (string?)stanza.Attribute(XNamespace.Xml + "id") ?? string.Empty;
            var stanzaNumber = (string?)stanza.Attribute("n") ?? string.Empty;

            var avestan = stanza.Elements(TeiNs + "ab")
                .FirstOrDefault(e => (string?)e.Attribute("type") == "avestan")?.Value.Trim() ?? string.Empty;

            var transliteration = stanza.Elements(TeiNs + "ab")
                .FirstOrDefault(e => (string?)e.Attribute("type") == "transliteration")?.Value.Trim() ?? string.Empty;

            var translationEn = stanza.Elements(TeiNs + "ab")
                .FirstOrDefault(e => (string?)e.Attribute("type") == "translation" &&
                                     (string?)e.Attribute(XNamespace.Xml + "lang") == "en")?.Value.Trim() ?? string.Empty;

            var translationFa = stanza.Elements(TeiNs + "ab")
                .FirstOrDefault(e => (string?)e.Attribute("type") == "translation" &&
                                     (string?)e.Attribute(XNamespace.Xml + "lang") == "fa")?.Value.Trim() ?? string.Empty;

            results.Add(new AvestanText
            {
                Reference = id,
                AvestanScript = avestan,
                Transliteration = transliteration,
                TranslationEn = translationEn,
                TranslationFa = translationFa
            });
        }

        return results;
    }
}
