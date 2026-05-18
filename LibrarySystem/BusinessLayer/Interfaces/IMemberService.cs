using Models.Entities;
using Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BusinessLayer.Interfaces{
    public interface IMemberService
    {
        Task<Member> AddMember(string memberName, string email, string phoneNumber, MembershipType membershipType);
        Task<List<Member>> GetAllMembers();
        Task<Member?> SearchMemberByEmail(string email);
        Task<Member?> SearchMemberByPhone(string phoneNumber);
        Task UpdateMembershipStatus(int memberId, MembershipStatus status);
        Task DeactivateMember(int memberId);
        Task DeleteMember(int memberId);
        Task<Member?> GetMemberById(int memberId);
    }
}
