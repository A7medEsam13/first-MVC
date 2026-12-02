using System.ComponentModel.DataAnnotations.Schema;

namespace first.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Stock { get; set; }
        public int AutherId { get; set; }
        public decimal Price { get; set; }

        // navigation props
        [ForeignKey(nameof(AutherId))]
        public Auther Auther { get; set; }
    }
}
