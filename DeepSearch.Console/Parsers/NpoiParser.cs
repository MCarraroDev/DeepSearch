using System.Text;
using DeepSearch.Console.Interfaces;
using NPOI.HSSF.UserModel;
using NPOI.POIFS.FileSystem;

namespace DeepSearch.Console.Parsers;

public class NpoiParser : IFileParser
{
    public bool CanParse(string extension) => extension is ".doc" or ".xls";

    public Task<bool> ContainsWordAsync(string filePath, string word)
    {
        return Task.Run(() =>
        {
            var extension = Path.GetExtension(filePath).ToLower();

            return extension switch
            {
                ".doc" => TryExtractFromLegacyWord(filePath, word),
                ".xls" => TryExtractFromLegacyExcel(filePath, word),
                _ => false
            };
        });
    }

    private static bool TryExtractFromLegacyWord(string filePath, string word)
    {
        try
        {
            using var stream = File.OpenRead(filePath);
            using var reader = new StreamReader(stream, Encoding.Default, detectEncodingFromByteOrderMarks: true, leaveOpen: false);
            var content = reader.ReadToEnd();
            return content.Contains(word, StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static bool TryExtractFromLegacyExcel(string filePath, string word)
    {
        try
        {
            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            var fs = new POIFSFileSystem(stream);
            using var workbook = new HSSFWorkbook(fs);

            var textBuilder = new StringBuilder();
            for (var sheetIndex = 0; sheetIndex < workbook.NumberOfSheets; sheetIndex++)
            {
                var sheet = workbook.GetSheetAt(sheetIndex);
                if (sheet == null)
                {
                    continue;
                }

                for (var rowIndex = 0; rowIndex <= sheet.LastRowNum; rowIndex++)
                {
                    var row = sheet.GetRow(rowIndex);
                    if (row == null)
                    {
                        continue;
                    }

                    foreach (var cell in row.Cells)
                    {
                        if (cell != null)
                        {
                            textBuilder.Append(cell.ToString());
                            textBuilder.Append(' ');
                        }
                    }
                }
            }

            return textBuilder.ToString().Contains(word, StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception)
        {
            return false;
        }
    }
}