using ClosedXML.Excel;
using MovieBrowserApi.Services.Import_Services;

namespace MovieBrowserApi.Tests.Service_Tests;

public class XlsxImportServiceTests
{
    private string _dir;
    private string _seedDirPath;

    [SetUp]
    public void Setup()
    {
        _dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(_dir);

        _seedDirPath = Path.Combine(_dir, "seed.xlsx");
    }

    [TearDown]
    public void TearDown()
    {
        Directory.Delete(_dir, true);
    }

    private void WriteWorkbook(string sheetName, params string[][] rows)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add(sheetName);
        for (var i = 0; i < rows.Length; i++)
        for (var j = 0; j < rows[i].Length; j++)
            sheet.Cell(i + 1, j + 1).Value = rows[i][j];
        workbook.SaveAs(_seedDirPath);
    }

    private XlsxImportService CreateService()
    {
        return new XlsxImportService(_dir);
    }

    [Test]
    public void GetSeedData_ReadsMovieRowsCorrectly()
    {
        WriteWorkbook("Movies",
            ["Title", "ImageURL", "TMDBMovieID"],
            ["MovieA", "moviea.jpg", "1"],
            ["MovieB", "movieb.jpg", "2"]);

        var movies = CreateService().GetSeedData().Movies;

        Assert.That(movies.Select(m => (m.Title, m.ImageUrl)),
            Is.EqualTo(new[] { ("MovieA", "moviea.jpg"), ("MovieB", "movieb.jpg") }));
    }

    [Test]
    public void GetSeedData_ReadsHeaderRowCorrectlyInsensitiveToCaseAndWhitespace()
    {
        WriteWorkbook("Movies",
            [" TItle", " IMAGEURL ", "tmdbmovieid"],
            ["MovieA", "moviea.jpg", "1"]);

        var movie = CreateService().GetSeedData().Movies.Single();

        Assert.That(movie.Title, Is.EqualTo("MovieA"));
        Assert.That(movie.ImageUrl, Is.EqualTo("moviea.jpg"));
    }

    [Test]
    public void GetSeedData_WhenOnlyHeaderRow_ShouldReturnEmptyList()
    {
        WriteWorkbook("Movies",
            ["title", "imageURL", "TMDBMovieID"]);

        var movies = CreateService().GetSeedData().Movies;

        Assert.That(movies, Is.Empty);
    }

    [Test]
    public void GetSeedData_WhenMissingColumn_ShouldThrow()
    {
        WriteWorkbook("Movies", ["Title"], ["MovieA"]);

        Assert.Throws<KeyNotFoundException>(() => CreateService().GetSeedData());
    }

    [Test]
    public void GetSeedData_WhenMoviesSheetIsMissing_ShouldThrow()
    {
        WriteWorkbook("IncorrectSheetName",
            ["Title", "ImageURL", "TMDBMovieID"],
            ["MovieA", "moviea.jpg", "1"]);

        Assert.Throws<ArgumentException>(() => CreateService().GetSeedData());
    }

    [Test]
    public void GetSeedData_WhenNoXlsxSeedingFileFound_ShouldThrow()
    {
        Assert.Throws<InvalidOperationException>(() => CreateService().GetSeedData());
    }
}