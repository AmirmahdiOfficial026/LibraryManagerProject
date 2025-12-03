namespace AllameDehkhoda.Domain.Entities
{
    public class Borrow : BaseEntity
    {
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public bool IsReturn { get; set; }
        public DateTime DouDate { get; set; }
        public int MemberId { get; set; }
        public Member Member { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; }
    }
}
