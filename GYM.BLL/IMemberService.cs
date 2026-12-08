using GYM.BLL.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace GYM.BLL
{
    public interface IMemberService
    {
        Task<bool> AddMemberAsync(MemberDetailsViewModel memberToCreate);
        Task<bool> UpdateMemberAsync(int memberId, MemberViewModel memberToUpdates);
        Task<bool> DeleteMemberAsync(int memberId);
        Task<MemberDetailsViewModel> GetMemberByIdAsync(int memberId);
        Task<IEnumerable<MemberDetailsViewModel>> GetAllMembersAsync();
    }
}
