namespace first.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }



        // navigations
        public ICollection<Borrowed> BorrowedBooks { get; set; }
    }
}
