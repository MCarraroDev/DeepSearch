using DeepSearch.Console.Interfaces;

namespace DeepSearch.Console.Services;

public class SearchEngine
{
    private readonly IEnumerable<IFileParser> _parsers;

    public SearchEngine(IEnumerable<IFileParser> parsers)
    {
        _parsers = parsers;
    }

    public async Task RunSearchAsync(string rootPath, string wordToSearch)
    {
        if (!Directory.Exists(rootPath))
        {
            System.Console.ForegroundColor = ConsoleColor.Red;
            System.Console.WriteLine($"[ERRORE] La cartella {rootPath} non esiste.");
            System.Console.ResetColor();
            return;
        }

        var files = Directory.GetFiles(rootPath, "*.*", SearchOption.AllDirectories);
        var totalFiles = files.Length;
        var filesScanned = 0;
        var filesFound = 0;

        System.Console.WriteLine($"Trovati {totalFiles} file. Inizio scansione in parallelo...\n");

        // Utilizzo di Parallel.ForEachAsync per massimizzare le performance
        await Parallel.ForEachAsync(files, async (filePath, cancellationToken) =>
        {
            var extension = Path.GetExtension(filePath).ToLower();
            
            // Trova il parser adatto per questa estensione
            var parser = _parsers.FirstOrDefault(p => p.CanParse(extension));

            if (parser != null)
            {
                try
                {
                    var containsWord = await parser.ContainsWordAsync(filePath, wordToSearch);
                    
                    if (containsWord)
                    {
                        Interlocked.Increment(ref filesFound);
                        PrintMessage($"[TROVATO] {filePath}", ConsoleColor.Green);
                    }
                }
                catch (IOException ex) when ((ex.HResult & 0x0000FFFF) == 32)
                {
                    // Codice errore 32: il file è aperto da un altro processo
                    PrintMessage($"[AVVISO] File in uso e bloccato: {filePath}", ConsoleColor.Yellow);
                }
                catch (Exception ex)
                {
                    PrintMessage($"[ERRORE] Lettura fallita per {filePath}: {ex.Message}", ConsoleColor.Red);
                }
            }
            
            Interlocked.Increment(ref filesScanned);
        });

        System.Console.WriteLine($"\n--- Scansione completata ---");
        System.Console.WriteLine($"File esaminati: {filesScanned}/{totalFiles}");
        System.Console.WriteLine($"Occorrenze trovate: {filesFound}");
    }

    // Metodo di supporto per stampare in console con colori senza conflitti tra thread
    private void PrintMessage(string message, ConsoleColor color)
    {
        lock (System.Console.Out)
        {
            System.Console.ForegroundColor = color;
            System.Console.WriteLine(message);
            System.Console.ResetColor();
        }
    }
}