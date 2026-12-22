using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace VkRadio.LowCode.AppGen.Domain.Names;

/// <summary>
/// Helper methods for work with names
/// </summary>
public static class NameDictionary
{
    /// <summary>
    /// Load name dictionary from XML node
    /// </summary>
    /// <param name="xel">XML node</param>
    /// <returns>Name dictionary</returns>
    public static Dictionary<NaturalLanguageEnum, string> LoadNamesFromContainingXElement(XElement xel, bool singleItemMode = false)
    {
        var result = new Dictionary<NaturalLanguageEnum,string>();

        var elementName = "Name";

        if (singleItemMode)
        {
            elementName += "OfSingleItemInTable";
        }

        foreach (var childXel in xel.Elements(elementName))
        {
            result.Add(StringToEnumCode(childXel.Attribute("lang")!.Value), childXel.Value);
        }

        return result;
    }

    /// <summary>
    /// Parse the name literal of a natural language
    /// </summary>
    /// <param name="language">Natural language literal</param>
    /// <returns>NaturalLanguageEnum value</returns>
    public static NaturalLanguageEnum StringToEnumCode(string language)
    {
        if (!Enum.TryParse<NaturalLanguageEnum>(language, true, out var result))
        {
            throw new ArgumentException(string.Format("Unsupported language code: {0}.", language ?? "<NULL>"));
        }

        return result;
    }

    /// <summary>
    /// List of all supported natural languages (useful for testing for an existence of words in all languages)
    /// </summary>
    public static NaturalLanguageEnum[] AllNaturalLanguages => Enum.GetValues<NaturalLanguageEnum>();

    /// <summary>
    /// Heuristic language detection
    /// </summary>
    /// <param name="stringValue"></param>
    /// <returns></returns>
    public static NaturalLanguageEnum DetectLanguage(string stringValue)
    {
        return Regex.IsMatch(stringValue, "[абвгдеёжзийклмнопрстуфхцчшщъыьэюяАБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ]")
            ? NaturalLanguageEnum.Ru
            : NaturalLanguageEnum.En;
    }

    public static Dictionary<string, string> DepluralizationRu = new Dictionary<string, string>
    {
        ["а"] = "",
        ["ы"] = ""
    };

    public static Dictionary<string, string> DepluralizationEn = new Dictionary<string, string>
    {
        ["ies"] = "y",
        ["es"] = "",
        ["s"] = ""
    };

    /// <summary>
    /// Enrich the language dictionary from other dictionary.
    /// If a dictionary recipient has no word in a language of a source dictionary, this word is added there.
    /// </summary>
    /// <param name="dest">Dictionary recipient (being enriched)</param>
    /// <param name="src">Dictionary source</param>
    public static void EnrichNames(IDictionary<NaturalLanguageEnum, string> dest, IReadOnlyDictionary<NaturalLanguageEnum, string> src)
    {
        foreach (var lang in AllNaturalLanguages)
        {
            if (!dest.ContainsKey(lang) && src.ContainsKey(lang))
            {
                dest.Add(lang, src[lang]);
            }
        }
    }

    public static void EnrichAndDepluralizeNames(IDictionary<NaturalLanguageEnum, string> dest, IReadOnlyDictionary<NaturalLanguageEnum, string> pluralizedSrc, IReadOnlyDictionary<NaturalLanguageEnum, string> defaultSrc)
    {
        foreach (var lang in AllNaturalLanguages)
        {
            var depluralizeDict = lang == NaturalLanguageEnum.Ru ? DepluralizationRu : DepluralizationEn;

            if (!dest.ContainsKey(lang))
            {
                string? addValue = null;

                if (pluralizedSrc.ContainsKey(lang))
                {
                    addValue = Depluralize(depluralizeDict, pluralizedSrc[lang]);
                }
                else if (defaultSrc.ContainsKey(lang))
                {
                    addValue = defaultSrc[lang];
                }

                if (addValue != null)
                {
                    dest.Add(lang, addValue);
                }
            }
        }

        static string Depluralize(Dictionary<string, string> deplDict, string pluralWord)
        {
            if (string.IsNullOrEmpty(pluralWord))
            {
                return pluralWord;
            }

            var deplReplace = deplDict.FirstOrDefault(kv => pluralWord.EndsWith(kv.Key));

            string depluralized;

            if (!deplReplace.Equals(default(KeyValuePair<string, string>)))
            {
                var endingLen = deplReplace.Key.Length;

                depluralized = pluralWord[..^endingLen];
            }
            else
            {
                depluralized = pluralWord; // Nothing we can do here
            }

            return depluralized;
        }
    }

    /// <summary>
    /// Enrich a name dictionary from other dictionary.
    /// If a dictionary recipient has no word in a language of a source dictionary, this word is added there.
    /// The method differs from the similar EnrichNames in that it expects the added word will be modified,
    /// so for Russian names it will be formatted like &quot;коллекция объектов {оригинальный объект}&quot;, and
    /// for English names - like &quot;{original object} collection&quot;.
    /// </summary>
    /// <param name="dest">Destination dictionary (being enriched)</param>
    /// <param name="src">Source dictionary</param>
    public static void EnrichNamesForCollection(IDictionary<NaturalLanguageEnum, string> dest, IReadOnlyDictionary<NaturalLanguageEnum, string> src)
    {
        foreach (var lang in AllNaturalLanguages)
        {
            if (!dest.ContainsKey(lang) && src.ContainsKey(lang))
            {
                var name = src[lang];

                switch (lang)
                {
                    case NaturalLanguageEnum.Ru:
                        name = "коллекция объектов " + name;
                        break;

                    default:
                        name += " collection";
                        break;
                }

                dest.Add(lang, name);
            }
        }
    }
}
