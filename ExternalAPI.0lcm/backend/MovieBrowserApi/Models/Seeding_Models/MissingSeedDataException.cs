namespace MovieBrowserApi.Models.Seeding_Models;

public class MissingSeedDataException(string missingDataCategory)
    : Exception($"Missing seeding data for {missingDataCategory}");