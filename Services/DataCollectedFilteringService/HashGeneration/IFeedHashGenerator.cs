namespace DataCollectedFilteringService.HashGeneration
{
    public interface IFeedHashGenerator
    {
        string GenerateHash(string title, string publishDateString);
    }
}