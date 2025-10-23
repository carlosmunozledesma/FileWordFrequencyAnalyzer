using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace FileWordFrequencyAnalyzer
{
    public class WordCounter
    {
        private static readonly Regex WordRegex = new("[a-zA-Z0-9']+", RegexOptions.Compiled);


        public IDictionary<string, int> CountWords(string text, int minLength = 1)
        {
            var dict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrEmpty(text)) return dict;


            foreach (Match m in WordRegex.Matches(text))
            {
                var w = m.Value.ToLowerInvariant();
                if (w.Length < minLength) continue;
                if (!dict.TryAdd(w, 1)) dict[w]++;
            }
            return dict;
        }


        public IEnumerable<(string Word, int Count)> GetTopNWords(string text, int n = 10, int minLength = 1)
        {
            var dict = CountWords(text, minLength);
            return dict.OrderByDescending(kv => kv.Value)
            .ThenBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase)
            .Take(n)
            .Select(kv => (kv.Key, kv.Value));
        }
    }
}
