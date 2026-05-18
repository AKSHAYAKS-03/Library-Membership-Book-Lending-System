using BusinessLayer.Interfaces;
using DataAccessLayer;
using Microsoft.EntityFrameworkCore;
using Models.Entities;
using Models.Enums;

namespace BusinessLayer.Services;

public class AuthService : IAuthService
{
    private readonly LibraryDbContext _context;

    public AuthService(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<Account?> Login(string username, string password)
    {
        // checking username and password from database
        var account = await _context.Accounts
            .Include(x => x.Member) // like join
            .FirstOrDefaultAsync(x => x.Username == username && x.Password == password);

        if (account != null && account.Member != null)
        {
            if (account.Member.MembershipStatus == MembershipStatus.Deactivated)
                throw new InvalidOperationException("This account has been deactivated and cannot login.");
            
            if (account.Member.MembershipStatus == MembershipStatus.Inactive)
                throw new InvalidOperationException("This account is currently inactive. Please contact the administrator.");
        }

        return account;
    }

    public async Task<Account> Register(string username, string password, UserRole role, int? memberId = null)
    {
        if (string.IsNullOrWhiteSpace(username)) throw new ArgumentException("Username is required.");
        if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException("Password is required.");

        // prevent duplicate usernames
        if (await _context.Accounts.AnyAsync(a => a.Username == username.Trim()))
            throw new InvalidOperationException("Username already exists.");

        var account = new Account
        {
            Username = username.Trim(),
            Password = password,
            Role = role,
            MemberId = memberId
        };

        _context.Accounts.Add(account);
        await _context.SaveChangesAsync();

        return account;
    }

    public async Task<Account> RegisterFullMember(string username, string password, string memberName, string email, string phoneNumber, MembershipType membershipType)
    {
        // using transaction so both member and account save together
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            //validations
            if (string.IsNullOrWhiteSpace(memberName)) throw new ArgumentException("Member name is required.");
            if (!System.Text.RegularExpressions.Regex.IsMatch(memberName, @"^[A-Za-z\s]+$"))
                throw new ArgumentException("Member name should contain only letters.");
            if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email is required.");
            if (string.IsNullOrWhiteSpace(phoneNumber)) throw new ArgumentException("Phone number is required.");
            if (!System.Text.RegularExpressions.Regex.IsMatch(phoneNumber, @"^[6-9]\d{9}$"))
                throw new ArgumentException("Invalid Indian mobile number. Must be 10 digits starting with 6-9.");

            if (await _context.Accounts.AnyAsync(a => a.Username == username.Trim())) //AnyAsync - It stops searching after finding the first match
                throw new InvalidOperationException("Username already exists.");

            var member = new Member
            {
                MemberName = memberName.Trim(),
                Email = email.Trim(),
                PhoneNumber = phoneNumber.Trim(),
                MembershipType = membershipType,
                MembershipStatus = MembershipStatus.Active,
                DateCreated = DateTime.UtcNow
            };

            _context.Members.Add(member);
            await _context.SaveChangesAsync();

            var account = new Account
            {
                Username = username.Trim(),
                Password = password,
                Role = UserRole.Member,
                MemberId = member.MemberId
            };

            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return account;
        }
        catch
        {
            // rollback if any error happens
            await transaction.RollbackAsync();
            throw;
        }
    }
}