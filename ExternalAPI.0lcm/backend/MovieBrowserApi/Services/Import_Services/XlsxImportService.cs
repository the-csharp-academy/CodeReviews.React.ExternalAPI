using ClosedXML.Excel;
using MovieBrowserApi.Interfaces.Service_Interfaces;
using MovieBrowserApi.Models;
using MovieBrowserApi.Models.Seeding_Models;

namespace MovieBrowserApi.Services.Import_Services;

public class XlsxImportService(string seedingDirectoryPath) : IXlsxImportService
{
    public SeedData GetSeedData()
    {
        Directory.CreateDirectory(seedingDirectoryPath);

        var seedingFilePath = Directory.GetFiles(seedingDirectoryPath, "*.xlsx").FirstOrDefault();
        if (seedingFilePath is null || seedingFilePath.Length == 0)
            throw new InvalidOperationException(
                $"Could not find a supported .xlsx file for seeding {seedingDirectoryPath}");

        var workbook = new XLWorkbook(seedingFilePath);

        var movies = GetMovies(workbook);

        return new SeedData
        {
            Movies = movies
        };
    }

    private List<Movie> GetMovies(XLWorkbook workbook)
    {
        var range = GetRange(workbook, "Movies");
        var headers = GetHeaderDictionary(range);
        var rows = range.RowsUsed().Skip(1);

        return rows.Select(row => new Movie
        {
            Title = row.Cell(headers["title"]).GetValue<string>(),
            ImageUrl = row.Cell(headers["imageurl"]).GetValue<string>(),
            TmdbId = row.Cell(headers["tmdbmovieid"]).GetValue<int>()
        }).ToList();
    }

    private static IXLRange GetRange(XLWorkbook workbook, string sheetName)
    {
        var sheet = workbook.Worksheet(sheetName);
        return sheet.RangeUsed() ?? throw new InvalidOperationException($"Found null range for worksheet {sheetName}");
    }

    private static Dictionary<string, int> GetHeaderDictionary(IXLRange range)
    {
        var headerRange = range.RowsUsed().First();
        return headerRange.Cells()
            .ToDictionary(
                c => c.GetValue<string>().Trim().ToLower(),
                c => c.Address.ColumnNumber);
    }
}