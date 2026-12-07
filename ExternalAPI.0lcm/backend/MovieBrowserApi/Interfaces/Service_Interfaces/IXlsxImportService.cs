using MovieBrowserApi.Models.Seeding_Models;

namespace MovieBrowserApi.Interfaces.Service_Interfaces;

public interface IXlsxImportService
{
    public SeedData GetSeedData();
}