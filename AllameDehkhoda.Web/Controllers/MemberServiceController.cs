using AllameDehkhoda.Application.DTO;
using AllameDehkhoda.Application.Interfaces;
using AllameDehkhoda.Application.Service;
using AllameDehkhoda.Domain.Entities;
using AllameDehkhoda.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace AllameDehkhoda.Web.Controllers
{
    public class MemberServiceController : Controller
    {
        private readonly IMemberService _memberService;
        public MemberServiceController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public async Task<IActionResult> Index()
        {

            var viewModel = new MemberServiceViewModel
            {
                MemberEditViewModel = new MemberEditViewModel
                {
                    MemberDTO = null
                },
                MemberRemoveViewModel = new MemberRemoveViewModel
                {
                    MemberDTO = null
                },
                FilterMemberViewModel = new FilterMemberViewModel
                {
                    MemberDTOs = await _memberService.GetAllMemberAsync(),
                    StatusValue = 1
                },
                MemberShowInfoViewModel = new MemberShowInfoViewModel
                {
                    MemberDTO = null,
                }
            };
            return View(viewModel);
        }
        public async Task<IActionResult> AddMember(string ssn, string firstname, string lastname,
            string phonenumber, string address, DateTime regesterdate)
        {
            if (!string.IsNullOrEmpty(ssn) || !string.IsNullOrEmpty(firstname) || !string.IsNullOrEmpty(lastname) ||
                !string.IsNullOrEmpty(phonenumber) || !string.IsNullOrEmpty(address))
            {
                MemberDTO member = new MemberDTO
                {
                    SSN = ssn.Trim(),
                    Firstname = firstname.Trim(),
                    Lastname = lastname.Trim(),
                    PhoneNumber = phonenumber.Trim(),
                    Address = address.Trim(),
                    RegisterDate = regesterdate,
                    IsDeleted = false,
                };
                var result = await _memberService.AddMemberAsync(member);
                return View("ShowMessageService", result);
            }
            else
            {
                TempData["ErrorService"] = "لطفا تمامی فیلد هارا پر کنید";
                return View("ShowMessageService");
            }
        }
        public async Task<IActionResult> EditMember(string ssnResult, string fNameResult, string lNameResult,
            string pNumberResult, string addressResult)
        {
            if (!string.IsNullOrEmpty(ssnResult) || !string.IsNullOrEmpty(fNameResult) || !string.IsNullOrEmpty(lNameResult) ||
                !string.IsNullOrEmpty(pNumberResult) || !string.IsNullOrEmpty(addressResult))
            {
                MemberDTO member = new MemberDTO
                {
                    SSN = ssnResult.Trim(),
                    Firstname = fNameResult.Trim(),
                    Lastname = lNameResult.Trim(),
                    PhoneNumber = pNumberResult.Trim(),
                    Address = addressResult.Trim(),
                };
                var result = await _memberService.UpdateMemberAsync(member);
                return View("ShowMessageService", result);
            }
            else
            {
                TempData["ErrorService"] = "لطفا تمامی فیلد هارا پر کنید";
                return View("ShowMessageService");
            }
        }
        public async Task<IActionResult> RemoveMember(int idRemove)
        {
            var result = await _memberService.DeleteMemberAsync(idRemove);
            return View("ShowMessageService", result);
        }
        public async Task<IActionResult> RestoreMember(int idRestore)
        {
            var result = await _memberService.RestoreMemberAsync(idRestore);
            return View("ShowMessageService", result);
        }
        public async Task<IActionResult> SearchSSNEdit(string ssnSearchEdit)
        {
            if (!string.IsNullOrEmpty(ssnSearchEdit))
            {
                MemberDTO member = await _memberService.GetMemberBySSN(ssnSearchEdit);
                if (member == null || member.IsDeleted)
                {
                    TempData["ErrorService"] = "کاربری با این کدملی یافت نشد";
                    return View("ShowMessageService");
                }
                else
                {
                    var viewModel = new MemberServiceViewModel
                    {
                        MemberEditViewModel = new MemberEditViewModel
                        {
                            MemberDTO = member
                        },
                        MemberRemoveViewModel = new MemberRemoveViewModel
                        {
                            MemberDTO = null
                        },
                        FilterMemberViewModel = new FilterMemberViewModel
                        {
                            MemberDTOs = await _memberService.GetAllMemberAsync(),
                        },
                        MemberShowInfoViewModel = new MemberShowInfoViewModel
                        {
                            MemberDTO = null,
                        }
                    };
                    return View("Index", viewModel);
                }
            }
            else
            {
                TempData["ErrorService"] = "لطفا تمامی فیلد هارا پر کنید";
                return View("ShowMessageService");
            }
        }
        public async Task<IActionResult> SearchSSNRemove(string ssnSearchRemove)
        {
            if (!string.IsNullOrEmpty(ssnSearchRemove))
            {
                MemberDTO member = await _memberService.GetMemberBySSN(ssnSearchRemove);
                if (member == null)
                {
                    TempData["ErrorService"] = "کاربری با این کدملی یافت نشد";
                    return View("ShowMessageService");
                }
                else
                {
                    var viewModel = new MemberServiceViewModel
                    {
                        MemberRemoveViewModel = new MemberRemoveViewModel
                        {
                            MemberDTO = member
                        },
                        MemberEditViewModel = new MemberEditViewModel
                        {
                            MemberDTO = null
                        },
                        FilterMemberViewModel = new FilterMemberViewModel
                        {
                            MemberDTOs = await _memberService.GetAllMemberAsync(),
                        },
                        MemberShowInfoViewModel = new MemberShowInfoViewModel
                        {
                            MemberDTO = null,
                        }
                    };
                    return View("Index", viewModel);
                }
            }
            else
            {
                TempData["ErrorService"] = "لطفا تمامی فیلد هارا پر کنید";
                return View("ShowMessageService");
            }
        }
        public async Task<IActionResult> FilterMember(int statusValue)
        {
            var members = await _memberService.GetAllMemberAsync();
            switch (statusValue)
            {
                case 2:
                    members = members.Where(m => m.IsDeleted).ToList();
                    break;
                case 3:
                    members = members.Where(m => !m.IsDeleted).ToList();
                    break;
                default:
                    members = members.ToList();
                    break;
            }
            var viewModel = new MemberServiceViewModel
            {
                MemberRemoveViewModel = new MemberRemoveViewModel
                {
                    MemberDTO = null
                },
                MemberEditViewModel = new MemberEditViewModel
                {
                    MemberDTO = null
                },
                FilterMemberViewModel = new FilterMemberViewModel
                {
                    MemberDTOs = members,
                    StatusValue = statusValue
                },
                MemberShowInfoViewModel = new MemberShowInfoViewModel
                {
                    MemberDTO = null,
                }
            };
            return View("Index", viewModel);
        }
        public async Task<IActionResult> ShowInfoMember(string ssnShowInfo)
        {
            MemberDTO member = await _memberService.GetMemberBySSN(ssnShowInfo);
            if (member == null)
            {
                TempData["ErrorService"] = "عضوی با این کدملی یافت نشد";
                return View("ShowMessageService");
            }
            else if (member.IsDeleted == true)
            {
                TempData["ErrorService"] = "عضوی با این کدملی یافت نشد";
                return View("ShowMessageService");
            }
            else
            {
                var viewModel = new MemberServiceViewModel
                {
                    MemberRemoveViewModel = new MemberRemoveViewModel
                    {
                        MemberDTO = null
                    },
                    MemberEditViewModel = new MemberEditViewModel
                    {
                        MemberDTO = null
                    },
                    FilterMemberViewModel = new FilterMemberViewModel
                    {
                        MemberDTOs = await _memberService.GetAllMemberAsync(),
                    },
                    MemberShowInfoViewModel = new MemberShowInfoViewModel
                    {
                        MemberDTO = member,
                    }
                };
                return View("Index", viewModel);
            }
        }
    }
}

