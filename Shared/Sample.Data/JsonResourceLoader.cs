using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Sample.Data
{
    public static class JsonResourceLoader
    {
        public static string LoadJson(string resourceName)
        {
            if (string.IsNullOrWhiteSpace(resourceName))
            {
                throw new ArgumentException("Le nom de la ressource ne peut pas être vide.", nameof(resourceName));
            }
            var assembly = Assembly.GetExecutingAssembly();
       
            using Stream stream = assembly.GetManifestResourceStream(resourceName);
            if (stream == null)
                throw new FileNotFoundException($"La ressource '{resourceName}' est introuvable.");

            using StreamReader reader = new(stream);
            return reader.ReadToEnd();
        }

        public static string LoadSampleJson()
        {
            return LoadJson("Sample.Data.Resources.alphavantage_news_sentiment.json");
        }
    }

}
