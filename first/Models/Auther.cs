namespace first.Models
{
    public class Auther
    {
        public int Id { get; set; }
        public string Name { get; set; }


        // navigation props
        public ICollection<Book> Books { get; set; }    
    }
}
