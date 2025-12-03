using AllameDehkhoda.Application.Common;
using AllameDehkhoda.Application.DTO;
using AllameDehkhoda.Application.Interfaces;
using AllameDehkhoda.Domain.Entities;
using AllameDehkhoda.Domain.Interfacies;

namespace AllameDehkhoda.Application.Service
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IBorrowRepository _borrowRepository;
        public MemberService(IMemberRepository memberRepository, IBorrowRepository borrowRepository)
        {
            _memberRepository = memberRepository;
            _borrowRepository = borrowRepository;
        }

        public async Task<ServiceResult> AddMemberAsync(MemberDTO memberDTO)
        {
            try
            {
                Member member = new Member
                {
                    Id = memberDTO.Id,
                    Firstname = memberDTO.Firstname,
                    Lastname = memberDTO.Lastname,
                    SocialSecurityNumber = memberDTO.SSN,
                    PhoneNumber = memberDTO.PhoneNumber,
                    Address = memberDTO.Address,
                    RegisterDate = memberDTO.RegisterDate,
                    IsDeleted = false,
                };
                await _memberRepository.AddAsync(member);
                return ServiceResult.Success(AppMessage.MemberAdded);
            }
            catch
            {
                return ServiceResult.Failure(AppMessage.UnknowError);
            }
        }

        public async Task<ServiceResult> DeleteMemberAsync(int id)
        {
            try
            {
                Member member = await _memberRepository.GetByIdAsync(id);
                member.Borrrows = await _borrowRepository.FindAsync(m => m.MemberId == id);
                if (member == null)
                    return ServiceResult.Failure(AppMessage.MemberNotFound);
                else if (member.IsDeleted)
                    return ServiceResult.Failure(AppMessage.MemberAlreadyDeleted);
                else if (member.Borrrows.Count(m => !m.IsReturn) > 0)
                    return ServiceResult.Failure(AppMessage.MemberHasBorrow);
                else
                {
                    member.IsDeleted = true;
                    await _memberRepository.UpdateAsync(member);
                    return ServiceResult.Success(AppMessage.MemberDeleted);
                }
            }
            catch
            {
                return ServiceResult.Failure(AppMessage.UnknowError);
            }
        }

        public async Task<List<MemberDTO>> GetAllMemberAsync(bool includeDelete = false)
        {
            List<Member> members;
            if (includeDelete)
            {
                members = await _memberRepository.FindAsync(m => m.IsDeleted);
            }
            else
            {
                members = await _memberRepository.FindAsync(m => !m.IsDeleted);
            }
            return members.Select(m => new MemberDTO
            {
                Id = m.Id,
                Firstname = m.Firstname,
                Lastname = m.Lastname,
                SSN = m.SocialSecurityNumber,
                PhoneNumber = m.PhoneNumber,
                Address = m.Address,
                RegisterDate = m.RegisterDate,
                IsDeleted = m.IsDeleted,
            }).ToList();
        }

        public async Task<List<MemberReportDTO>> GetAllMemberReportAsync(string? ssn, string? fname, string? lname, string status)
        {
            var members = await _memberRepository.GetReportDataAsync(ssn, fname, lname, status);
            return members.Select(m => new MemberReportDTO
            {
                Id = m.Id,
                SSN = m.SocialSecurityNumber,
                Fullname = m.Firstname + " " + m.Lastname,
                Address = m.Address,
                PhoneNumber = m.PhoneNumber,
                RegisterDate = m.RegisterDate,
                TotalBorrowCount = m.Borrrows.Count(),
                ActiveBorrowCount = m.Borrrows.Count(br => !br.IsReturn),
                Status = m.Borrrows.Any(m => !m.IsReturn) ? "فعال" : "غیر فعال",
            }).ToList();
        }

        public async Task<MemberDTO> GetMemberByIdAsync(int id)
        {
            Member member = await _memberRepository.GetByIdAsync(id);
            if (member == null)
                return null;
            else
            {
                return new MemberDTO
                {
                    Id = member.Id,
                    Firstname = member.Firstname,
                    Lastname = member.Lastname,
                    SSN = member.SocialSecurityNumber,
                    PhoneNumber = member.PhoneNumber,
                    Address = member.Address,
                    RegisterDate = member.RegisterDate,
                    IsDeleted = member.IsDeleted,
                };
            }
        }

        public async Task<MemberDTO> GetMemberBySSN(string ssn)
        {
            Member member = await _memberRepository.GetMemberBySSN(ssn);
            if (member == null) return null;
            return new MemberDTO
            {
                Id = member.Id,
                SSN = member.SocialSecurityNumber,
                Firstname = member.Firstname,
                Lastname = member.Lastname,
                PhoneNumber = member.PhoneNumber,
                Address = member.Address,
                IsDeleted = member.IsDeleted,
                RegisterDate = member.RegisterDate,
            };
        }

        public async Task<ServiceResult> RestoreMemberAsync(int id)
        {
            try
            {
                Member member = await _memberRepository.GetByIdAsync(id);
                if (member == null)
                    return ServiceResult.Failure(AppMessage.MemberNotFound);
                else if (!member.IsDeleted)
                    return ServiceResult.Failure(AppMessage.MemberUnAlreadyDeleted);
                else
                {
                    member.IsDeleted = false;
                    await _memberRepository.UpdateAsync(member);
                    return ServiceResult.Success(AppMessage.MemberRestored);
                }
            }
            catch
            {
                return ServiceResult.Failure(AppMessage.UnknowError);
            }
        }

        public async Task<ServiceResult> UpdateMemberAsync(MemberDTO memberDTO)
        {
            try
            {
                Member member = await _memberRepository.GetByIdAsync(memberDTO.Id);
                if (member == null)
                    return ServiceResult.Failure(AppMessage.MemberNotFound);
                member.Firstname = memberDTO.Firstname;
                member.Lastname = memberDTO.Lastname;
                member.SocialSecurityNumber = memberDTO.SSN;
                member.PhoneNumber = memberDTO.PhoneNumber;
                member.Address = memberDTO.Address;
                member.RegisterDate = memberDTO.RegisterDate;
                member.IsDeleted = memberDTO.IsDeleted;
                await _memberRepository.UpdateAsync(member);
                return ServiceResult.Success(AppMessage.MemberUpdated);
            }
            catch
            {
                return ServiceResult.Failure(AppMessage.UnknowError);
            }
        }
    }
}
