using System.Security.Cryptography;
using System.Text;

namespace DataCollectedFilteringService.HashGeneration
{
    public class FeedHashGenerator : IFeedHashGenerator
    {
        private SemaphoreSlim _semaphoreConnexionPool = new(10, 10);
        public string GenerateHash(string title, string publishDateString)
        {
            _semaphoreConnexionPool.Wait();

            var combined = $"{title}_{publishDateString}";

            byte[] combinedBytes = Encoding.UTF8.GetBytes(combined);
            using var sha256 = SHA256.Create();
            byte[] byteHash = sha256.ComputeHash(combinedBytes);

            var stringBuilder = new StringBuilder();
            for (int i = 0; i < byteHash.Length; i++)
            {
                stringBuilder.Append(byteHash[i].ToString("X2"));
            }

            var hash = stringBuilder.ToString();

            _semaphoreConnexionPool.Release();

            return hash;
        }

        public async Task<string> GenerateHashAsync(string title, string publishDateString, CancellationToken cancellationToken)
        {
            await _semaphoreConnexionPool.WaitAsync(cancellationToken);

            var combined = $"{title}_{publishDateString}";

            try
            {
                byte[] combinedBytes = Encoding.UTF8.GetBytes(combined);
                using var sha256 = SHA256.Create();
                using var stream = new MemoryStream(combinedBytes);

                byte[] byteHash = await sha256.ComputeHashAsync(stream, cancellationToken);

                var stringBuilder = new StringBuilder();
                for (int i = 0; i < byteHash.Length; i++)
                {
                    stringBuilder.Append(byteHash[i].ToString("X2"));
                }

                var hash = stringBuilder.ToString();
                return hash;
            }
            finally 
            {
                _semaphoreConnexionPool.Release();
            }            
        }
    }
}
