using GYM.BLL.ViewModels;
using GYM.DataAccessLayer.Entities;
using GYM.DataAccessLayer.Entities.Enums;
using GYM.DataAccessLayer.Repositories;
using GYM.DataAccessLayer.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Text;

namespace GYM.BLL
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IUnitOfWork _unitOfWork;

        public MemberService(IMemberRepository memberRepository, IUnitOfWork unitOfWork)
        {
            _memberRepository = memberRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<bool> AddMemberAsync(MemberDetailsViewModel memberToCreate)
        {
            if (memberToCreate is null)
                return false;

            var memberToAdd = new Member() 
            {
                Name = memberToCreate.Name,
                Email = memberToCreate.Email,
                Phone = memberToCreate.Phone,
                DateOfBirth = memberToCreate.DateOfBirth,
                Gender = Enum.Parse<Gender>(memberToCreate.Gender),
                Address = new Address
                {
                    City = memberToCreate.Address.Split('-')[0],
                    Building = int.Parse(memberToCreate.Address.Split('-')[1]),
                    Street = memberToCreate.Address.Split('-')[2]
                }
            };

            try
            {
               await _memberRepository.AddAsync(memberToAdd);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
                throw;
            }

        }

        public async Task<bool> DeleteMemberAsync(int memberId)
        {
            var member = await _memberRepository.GetByIdAsync(memberId);
            if (member is null)
                return false;

            try
            {
                _memberRepository.Remove(member);
               await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<IEnumerable<MemberDetailsViewModel>> GetAllMembersAsync()
        {
            var members = await _memberRepository.GetAllAsync();
            if (members is null || !members.Any())
                return null!;

            var membersToReturn = members.Select(member => new MemberDetailsViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Address = $"{member.Address.City}-{member.Address.Building}-{member.Address.Street}",
                DateOfBirth = member.DateOfBirth,
                Gender = member.Gender.ToString(),
                Phone = member.Phone
            });

            return membersToReturn;
        }

        public async Task<MemberDetailsViewModel> GetMemberByIdAsync(int memberId)
        {
            var member = await _memberRepository.GetByIdAsync(memberId);
            if (member is null)
                return null!;

            var memberToReturn = new MemberDetailsViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Address = $"{member.Address.City}-{member.Address.Building}-{member.Address.Street}",
                DateOfBirth = member.DateOfBirth,
                Gender = member.Gender.ToString(),
                Phone = member.Phone
            };

            return memberToReturn;
        }

        public async Task<bool> UpdateMemberAsync(int memberId, MemberViewModel memberToUpdates)
        {
            var member = await _memberRepository.GetByIdAsync(memberId);
            if (member is null)
                return false;

            member.Name = memberToUpdates.Name;
            member.Phone = memberToUpdates.Phone;
            member.Email = memberToUpdates.Email;

            try
            {
                _memberRepository.Update(member);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }


    }
}
