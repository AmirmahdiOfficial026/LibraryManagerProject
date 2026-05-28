using AllameDehkhoda.Application.DTO;

namespace AllameDehkhoda.Web.Models
{
    public class HomeViewModel
    {
        public BorrowsInHomeViewModel BorrowsInHomeViewModel { get; set; }
    }
    public class BorrowsInHomeViewModel
    {
        public List<BorrowDTO> BorrowDTOs { get; set; }
        public List<BookDTO> BookDTOs { get; set; }
        
    }
}
