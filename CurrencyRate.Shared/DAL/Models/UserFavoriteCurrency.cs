using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CurrencyRate.Shared.DAL.Models
{
    [Table("user_favorite_currencies")]
    public class UserFavoriteCurrency
    {
        [Column("id")]
        public long Id { get; set; }

        [Column("user_id")]
        public long UserId { get; set; }

        [Column("currency_id")]
        public long CurrencyId { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User User { get; set; } = null!;
        public Currency Currency { get; set; } = null!;
    }
}
