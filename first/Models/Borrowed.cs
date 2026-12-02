using System.ComponentModel.DataAnnotations.Schema;

namespace first.Models
{
    public class Borrowed
    {
        public int Id { get; set; }
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public int BookId { get; set; }
        public int UserId { get; set; }

        // navigations
        [ForeignKey(nameof(UserId))]
        public User User { get; set; }
        [ForeignKey(nameof(BookId))]
        public Book Book { get; set; }
    }
}
