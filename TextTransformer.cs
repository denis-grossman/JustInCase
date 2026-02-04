using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace JustInCase
{
    public static class TextTransformer
    {
        #region Helper Methods

        private static string NormalizeText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            var result = Regex.Replace(text, @"[^a-zA-Z0-9\s]", " ");
            result = Regex.Replace(result, @"\s+", " ");
            return result.Trim();
        }

        private static string[] GetWords(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return Array.Empty<string>();

            var normalized = NormalizeText(text);
            return normalized.ToLower()
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        }

        private static string Capitalize(string word)
        {
            if (string.IsNullOrEmpty(word)) return word;
            return char.ToUpper(word[0]) + word.Substring(1);
        }

        #endregion

        #region Programming Cases

        public static string ToCamelCase(string text)
        {
            var words = GetWords(text);
            if (words.Length == 0) return string.Empty;
            return words[0] + string.Concat(words.Skip(1).Select(Capitalize));
        }

        public static string ToPascalCase(string text)
        {
            return string.Concat(GetWords(text).Select(Capitalize));
        }

        public static string ToSnakeCase(string text)
        {
            return string.Join("_", GetWords(text));
        }

        public static string ToKebabCase(string text)
        {
            return string.Join("-", GetWords(text));
        }

        public static string ToFlatCase(string text)
        {
            return string.Concat(GetWords(text));
        }

        public static string ToConstantCase(string text)
        {
            return string.Join("_", GetWords(text)).ToUpper();
        }

        public static string ToDotCase(string text)
        {
            return string.Join(".", GetWords(text));
        }

        #endregion

        #region Text Formatting

        public static string ToTitleCase(string text)
        {
            return Regex.Replace(text.ToLower(), @"\b\w", m => m.Value.ToUpper());
        }

        public static string ToSentenceCase(string text)
        {
            return Regex.Replace(text.ToLower(), @"(^\s*\w|[.!?]\s*\w)", m => m.Value.ToUpper());
        }

        public static string ToAlternateCase(string text)
        {
            var result = new StringBuilder(text.Length);
            var toggle = false;

            foreach (var c in text)
            {
                if (char.IsLetter(c))
                {
                    result.Append(toggle ? char.ToUpper(c) : char.ToLower(c));
                    toggle = !toggle;
                }
                else
                {
                    result.Append(c);
                }
            }
            return result.ToString();
        }

        public static string ToInverseCase(string text)
        {
            var result = new StringBuilder(text.Length);

            foreach (var c in text)
            {
                if (char.IsUpper(c))
                    result.Append(char.ToLower(c));
                else if (char.IsLower(c))
                    result.Append(char.ToUpper(c));
                else
                    result.Append(c);
            }
            return result.ToString();
        }

        #endregion

        #region Cleanup Operations

        public static string RemovePunctuation(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;

            var result = Regex.Replace(text, @"\p{P}", " ");
            result = Regex.Replace(result, @" +", " ");
            return result.Trim();
        }

        public static string RemoveSpecialCharacters(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;

            var result = Regex.Replace(text, @"[^a-zA-Z0-9\s]", " ");
            result = Regex.Replace(result, @"[ \t]+", " ");
            result = Regex.Replace(result, @" *(\r?\n) *", "$1");
            return result.Trim();
        }

        public static string RemoveLineBreaks(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;

            var result = Regex.Replace(text, @"[\r\n]+", " ");
            result = Regex.Replace(result, @" +", " ");
            return result.Trim();
        }

        public static string RemoveSpaces(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            return Regex.Replace(text, @"[ \t]+", "");
        }

        public static string DeleteDigits(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            return Regex.Replace(text, @"\d", "");
        }

        public static string DeleteText(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            return Regex.Replace(text, @"[^\d\s\r\n]", "");
        }

        #endregion
    }
}
