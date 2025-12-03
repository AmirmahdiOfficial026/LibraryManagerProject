
using AllameDehkhoda.Application.Common;
using AllameDehkhoda.Application.DTO;

namespace AllameDehkhoda.Application.Interfaces
{
    public interface IMemberService
    {
        Task<List<MemberDTO>> GetAllMemberAsync(bool includeDelete = false);
        Task<MemberDTO> GetMemberByIdAsync(int id);
        Task<ServiceResult> AddMemberAsync(MemberDTO memberDTO);
        Task<ServiceResult> UpdateMemberAsync(MemberDTO memberDTO);
        Task<ServiceResult> DeleteMemberAsync(int id);
        Task<ServiceResult> RestoreMemberAsync(int id);
        Task<MemberDTO> GetMemberBySSN(string ssn);
        Task<List<MemberReportDTO>> GetAllMemberReportAsync(string? ssn, string? fname, string? lname, string status);
    }
}
