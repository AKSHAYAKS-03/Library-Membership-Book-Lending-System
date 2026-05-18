using Models.Entities;
using Models.Enums;

namespace BusinessLayer.Interfaces;

public interface IAuthService
{
    Task<Account?> Login(string username, string password);
    Task<Account> Register(string username, string password, UserRole role, int? memberId = null);
    Task<Account> RegisterFullMember(string username, string password, string memberName, string email, string phoneNumber, MembershipType membershipType);
}
