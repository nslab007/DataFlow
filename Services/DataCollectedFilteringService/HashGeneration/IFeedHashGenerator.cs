namespace DataCollectedFilteringService.HashGeneration
{
    public interface IFeedHashGenerator
    {
        string GenerateHash(string title, string publishDateString);
        Task<string> GenerateHashAsync(string title, string publishDateString, CancellationToken cancellationToken);
    }
}