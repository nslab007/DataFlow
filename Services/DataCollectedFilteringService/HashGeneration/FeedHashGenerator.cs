using System.Security.Cryptography;
using System.Text;

namespace DataCollectedFilteringService.HashGeneration
{
    public class FeedHashGenerator : IFeedHashGenerator
    {
        public string GenerateHash(string title, string publishDateString)
        {
            var combined = $"{title}_{publishDateString}";

            byte[] combinedBytes = System.Text.Encoding.UTF8.GetBytes(combined);
            using var sha256 = SHA256.Create();
            byte[] byteHash = sha256.ComputeHash(combinedBytes);

            var stringBuilder = new StringBuilder();
            for (int i = 0; i < byteHash.Length; i++)
            {
                stringBuilder.Append(byteHash[i].ToString("X2"));
            }

            var hash = stringBuilder.ToString();
            return hash;
        }
    }
}
