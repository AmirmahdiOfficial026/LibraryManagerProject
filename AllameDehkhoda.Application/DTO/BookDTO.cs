
namespace AllameDehkhoda.Application.DTO
{
    public class BookDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string AutherName { get; set; }
        public string ISBN { get; set; }
        public int TotalCount { get; set; }
        public int AvialableCount { get; set; }
        public int PublishYear { get; set; }
        public bool IsDeleted { get; set; }
        public string Status { get; set; }
        public int CategoryId { get; set; }
        public CategoryDTO Category { get; set; }
        public int BorrowCount { get; set; }
    }
}

