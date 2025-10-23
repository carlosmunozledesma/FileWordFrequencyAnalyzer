using FileWordFrequencyAnalyzer;
using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;


class Program
{
    static async Task<int> Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Usage: WordFreq <file-path-or-url> [topN]");
            return 1;
        }


        var source = args[0];
        var topN = args.Length > 1 && int.TryParse(args[1], out var n) ? n : 10;
        var minLength = args.Length > 2 && int.TryParse(args[2], out var m) ? m : 1;


        string content;
        if (Uri.TryCreate(source, UriKind.Absolute, out var uri) && (uri.Scheme == "http" || uri.Scheme == "https"))
        {
            using var http = new HttpClient();
            content = await http.GetStringAsync(uri);
        }
        else
        {
            content = await File.ReadAllTextAsync(source);
        }


        var counter = new WordCounter();
        var top = counter.GetTopNWords(content, topN, minLength);


        foreach (var (word, count) in top)
        {
            Console.WriteLine($"{word}: {count}");
        }


        return 0;
    }
}