using AllameDehkhoda.Application.DTO;

namespace AllameDehkhoda.Web.Models
{
    public class ReturnBorrowViewModel
    {
        public BorrowDTO BorrowDTO { get; set; }
        public MemberDTO MemberDTO { get; set; }
        public BookDTO BookDTO { get; set; }
    }
}
