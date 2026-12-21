using System.ComponentModel.DataAnnotations;

namespace CatalogApi.Server.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Sender { get; set; } = string.Empty;

        // Если пусто/null — сообщение общее, иначе — имя получателя
        [MaxLength(100)]
        public string? Recipient { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Text { get; set; } = string.Empty;

        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}