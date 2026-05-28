using AllameDehkhoda.Application.DTO;

namespace AllameDehkhoda.Web.Models
{
    public class FilterMemberViewModel
    {
        public int StatusValue { get; set; }
        public List<MemberDTO> MemberDTOs { get; set; }
    }
}
