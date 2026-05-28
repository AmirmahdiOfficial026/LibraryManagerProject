
namespace AllameDehkhoda.Application.DTO
{
    public class BorrowDTO
    {
        public int Id { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public bool IsReturn { get; set; }
        public DateTime DouDate { get; set; }
        public string Status { get; set; }
        public MemberDTO MemberDTO { get; set; }
        public int MemberId { get; set; }
        public BookDTO BookDTO { get; set; }
        public int BookId { get; set; }
    }
}

