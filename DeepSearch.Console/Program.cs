using DeepSearch.Console.Interfaces;
using DeepSearch.Console.Parsers;
using DeepSearch.Console.Services;

Console.WriteLine("=====================================");
Console.WriteLine("    MOTORE DI RICERCA FILE AVANZATO  ");
Console.WriteLine("=====================================\n");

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
    Console.Write("Inserisci il percorso della cartella: ");
    folderPath = Console.ReadLine() ?? string.Empty;

    Console.Write("Inserisci la parola da cercare: ");
    wordToSearch = Console.ReadLine() ?? string.Empty;
}

if (string.IsNullOrWhiteSpace(folderPath) || string.IsNullOrWhiteSpace(wordToSearch))
{
    Console.WriteLine("Percorso o parola non validi. Chiusura in corso.");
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

Console.WriteLine($"\nInizio ricerca della parola '{wordToSearch}' in: {folderPath}");
        
// Esecuzione
await searchEngine.RunSearchAsync(folderPath, wordToSearch);
        
Console.WriteLine("\nPremi un tasto per uscire...");
Console.ReadKey();