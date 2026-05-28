using AllameDehkhoda.Application.Common;
using AllameDehkhoda.Application.DTO;
using AllameDehkhoda.Application.Interfaces;
using AllameDehkhoda.Domain.Entities;
using AllameDehkhoda.Domain.Interfacies;
using System.Globalization;
using System.Text.RegularExpressions;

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
                var ssnIsAvaile = await _memberRepository.GetMemberBySSN(memberDTO.SSN);
                if (ssnIsAvaile == null)
                {
                    Regex persianLettersComplete = new Regex(@"[\u0600-\u06FF\u0750-\u077F\u08A0-\u08FF\uFB50-\uFDFF\uFE70-\uFEFF]");
                    if (!Regex.IsMatch(memberDTO.SSN, @"^\d{10}$"))
                    {
                        return ServiceResult.Failure(AppMessage.SSNNotTrue);
                    }
                    else if (!persianLettersComplete.IsMatch(memberDTO.Firstname))
                    {
                        return ServiceResult.Failure(AppMessage.FirstnameWasFarsi);
                    }
                    else if (!persianLettersComplete.IsMatch(memberDTO.Lastname))
                    {
                        return ServiceResult.Failure(AppMessage.LastnameWasFarsi);
                    }
                    else if (!Regex.IsMatch(memberDTO.PhoneNumber, @"^\d{11}$"))
                    {
                        return ServiceResult.Failure(AppMessage.PhoneNumberWasNumber);
                    }
                    else if (memberDTO.RegisterDate > DateTime.Now)
                    {
                        return ServiceResult.Failure(AppMessage.RegesterDateNotTrue);
                    }
                    else
                    {
                        Member member = new Member
                        {
                            SocialSecurityNumber = memberDTO.SSN,
                            Firstname = memberDTO.Firstname,
                            Lastname = memberDTO.Lastname,
                            PhoneNumber = memberDTO.PhoneNumber,
                            RegisterDate = memberDTO.RegisterDate,
                            Address = memberDTO.Address,
                            IsDeleted = false,
                        };
                        await _memberRepository.AddAsync(member);
                        return ServiceResult.Success(AppMessage.MemberAdded);
                    }
                }
                return ServiceResult.Failure(AppMessage.SSNIsAvaile);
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
                member.Borrows = await _borrowRepository.FindAsync(m => m.MemberId == id);
                if (member == null)
                    return ServiceResult.Failure(AppMessage.MemberNotFound);
                else if (member.IsDeleted)
                    return ServiceResult.Failure(AppMessage.MemberAlreadyDeleted);
                else if (member.Borrows.Count(m => !m.IsReturn) > 0)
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
                members = await _memberRepository.GetAllAsync();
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
                Status = m.IsDeleted?"حذف شده":"حذف نشده"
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
                TotalBorrowCount = m.Borrows.Count(),
                ActiveBorrowCount = m.Borrows.Count(br => !br.IsReturn),
                Status = m.Borrows.Any(m => !m.IsReturn) ? "فعال" : "غیر فعال",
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
                    Status = member.IsDeleted ? "حذف شده" : "حذف نشده"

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
                Status = member.IsDeleted ? "حذف شده" : "حذف نشده"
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
                Member member = await _memberRepository.GetMemberBySSN(memberDTO.SSN);
                if (member == null)
                    return ServiceResult.Failure(AppMessage.MemberNotFound);
                else if (member.SocialSecurityNumber == memberDTO.SSN && member.Firstname == memberDTO.Firstname && member.Lastname == memberDTO.Lastname
                    && member.PhoneNumber == memberDTO.PhoneNumber&&member.Address==memberDTO.Address)
                {
                    return ServiceResult.Failure(AppMessage.NotUpdate);
                }
                else
                { 

                    member.SocialSecurityNumber = memberDTO.SSN;
                    member.Firstname = memberDTO.Firstname;
                    member.Lastname = memberDTO.Lastname;
                    member.PhoneNumber = memberDTO.PhoneNumber;
                    member.Address = memberDTO.Address;
                    await _memberRepository.UpdateAsync(member);
                    return ServiceResult.Success(AppMessage.MemberUpdated);
                }
            }
            catch
            {
                return ServiceResult.Failure(AppMessage.UnknowError);
            }
        }
    }
}
