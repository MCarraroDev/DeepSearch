using DeepSearch.Console.Interfaces;
using DeepSearch.Console.Parsers;
using DeepSearch.Console.Services;

namespace DeepSearch.Console;

class Program
{
    static async Task Main(string[] args)
    {
        System.Console.WriteLine("=====================================");
        System.Console.WriteLine("    MOTORE DI RICERCA FILE AVANZATO  ");
        System.Console.WriteLine("=====================================\n");

        string folderPath;
        string wordToSearch;

        // Gestione degli argomenti da linea di comando oppure input manuale
        if (args.Length >= 2)
        {
            folderPath = args[0];
            wordToSearch = args[1];
        }
        else
        {
            System.Console.Write("Inserisci il percorso della cartella: ");
            folderPath = System.Console.ReadLine() ?? string.Empty;

            System.Console.Write("Inserisci la parola da cercare: ");
            wordToSearch = System.Console.ReadLine() ?? string.Empty;
        }

        if (string.IsNullOrWhiteSpace(folderPath) || string.IsNullOrWhiteSpace(wordToSearch))
        {
            System.Console.WriteLine("Percorso o parola non validi. Chiusura in corso.");
            return;
        }

        // Configurazione delle dipendenze (Strategy Pattern)
        var parsers = new List<IFileParser>
        {
            new TextParser(),
            new PdfParser(),
            new OpenXmlParser(),
            new NpoiParser()
        };

        var searchEngine = new SearchEngine(parsers);

        System.Console.WriteLine($"\nInizio ricerca della parola '{wordToSearch}' in: {folderPath}");
        
        // Esecuzione
        await searchEngine.RunSearchAsync(folderPath, wordToSearch);
        
        System.Console.WriteLine("\nPremi un tasto per uscire...");
        System.Console.ReadKey();
    }
}