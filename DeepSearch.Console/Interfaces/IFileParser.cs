namespace DeepSearch.Console.Interfaces;

public interface IFileParser
{
    // Restituisce true se il parser è in grado di gestire questa estensione
    bool CanParse(string extension);
    
    // Esegue la ricerca della parola nel file
    Task<bool> ContainsWordAsync(string filePath, string word);
}