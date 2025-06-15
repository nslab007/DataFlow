using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
namespace DataCollectionService.Entities
{
    [Index(nameof(Tickers), IsUnique = true, Name = "IX_IngestionConfiguration_Tickers")]
    public class IngestionConfigurationEntity
    {
        [Key]
        public int Id { get; set; }
        public string Tickers { get; set; } = string.Empty;
        public bool Enabled { get; set; } = true;
        public string Function { get; set; } = "NEW_SENTIMENT";
    }
}
