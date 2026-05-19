using BusinessLayer.Exceptions;
using BusinessLayer.Interfaces;
using DataAccessLayer;
using Microsoft.EntityFrameworkCore;
using Models.Entities;
using Models.Enums;

namespace BusinessLayer.Services;

public class MemberService : IMemberService
{
    private readonly LibraryDbContext _context;

    public MemberService(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<Member> AddMember(string memberName, string email, string phoneNumber, MembershipType membershipType)
    {
        if (string.IsNullOrWhiteSpace(memberName)) throw new ArgumentException("Member name is required.");
        if (!System.Text.RegularExpressions.Regex.IsMatch(memberName, @"^[A-Za-z\s]+$"))
            throw new ArgumentException("Member name should contain only letters.");
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email is required.");
        if (string.IsNullOrWhiteSpace(phoneNumber)) throw new ArgumentException("Phone number is required.");
        if (!System.Text.RegularExpressions.Regex.IsMatch(phoneNumber, @"^[6-9]\d{9}$"))
            throw new ArgumentException("Invalid Indian mobile number. Must be 10 digits starting with 6-9.");

        var normalizedEmail = email.Trim();
        var normalizedPhoneNumber = phoneNumber.Trim();

        if (await _context.Members.AnyAsync(m => m.Email == normalizedEmail))
            throw new InvalidOperationException("A member with this email already exists.");

        if (await _context.Members.AnyAsync(m => m.PhoneNumber == normalizedPhoneNumber))
            throw new InvalidOperationException("A member with this phone number already exists.");

        var member = new Member
        {
            MemberName = memberName.Trim(),
            Email = normalizedEmail,
            PhoneNumber = normalizedPhoneNumber,
            MembershipType = membershipType,
            MembershipStatus = MembershipStatus.Active,
            DateCreated = DateTime.UtcNow
        };

        _context.Members.Add(member);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException(GetDatabaseErrorMessage(ex), ex);
        }

        return member;
    }

    private static string GetDatabaseErrorMessage(DbUpdateException ex)
    {
        var message = ex.InnerException?.Message ?? ex.Message;

        if (message.Contains("duplicate key value violates unique constraint", StringComparison.OrdinalIgnoreCase))
            return "A member with the same email or phone number already exists.";

        if (message.Contains("check constraint", StringComparison.OrdinalIgnoreCase))
            return "The member details were rejected by the database validation rules.";

        return $"Unable to save member details: {message}";
    }

    public async Task<Member?> GetMemberById(int memberId)
    {
        try
        {
            return await _context.Members
                .FirstOrDefaultAsync(m => m.MemberId == memberId);
        }
        catch
        {
            throw new InvalidMemberException("Failed to retrieve member.");
        }
    }

    public async Task<Member?> SearchMemberByEmail(string email)
    {
        try
        {
            return await _context.Members.FirstOrDefaultAsync(m => m.Email == email);
        }
        catch
        {
            throw new InvalidMemberException("Failed to search member by email.");
        }
    }


    public async Task<Member?> SearchMemberByPhone(string phoneNumber)
    {
        try
        {
            return await _context.Members.FirstOrDefaultAsync(m => m.PhoneNumber == phoneNumber);
        }
        catch
        {
            throw new InvalidMemberException("Failed to search member by phone number.");
        }
    }

    public async Task<List<Member>> GetAllMembers()
    {
        try
        {
            return await _context.Members
                .OrderByDescending(x => x.DateCreated)
                .ToListAsync();
        }
        catch
        {
            throw new InvalidMemberException("Failed to retrieve members.");
        }
    }

    public async Task UpdateMembershipStatus(int memberId, MembershipStatus membershipStatus)
    {
        
        var member = await GetMemberById(memberId);
        if (member is null)
            throw new InvalidMemberException("Member is not found");

        member.MembershipStatus = membershipStatus;
        await _context.SaveChangesAsync();
    }

    public async Task DeactivateMember(int memberId)
    {
        var member = await GetMemberById(memberId);
        if (member is null)
            throw new InvalidMemberException("Member is not found");

        member.MembershipStatus = MembershipStatus.Deactivated;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteMember(int memberId)
    {
        var member = await _context.Members
            .Include(m => m.Borrowings)
            .Include(m => m.FinePayments)
            .Include(m => m.Account)
            .FirstOrDefaultAsync(m => m.MemberId == memberId);

        if (member is null)
            throw new InvalidMemberException("Member not found.");

        if (member.Borrowings.Any(b => b.BorrowingStatus == BorrowingStatus.Active))
            throw new InvalidOperationException("Cannot delete member with active borrowings.");

        if (member.FinePayments.Any(f => f.PaidStatus == PaymentStatus.Unpaid))
            throw new InvalidOperationException("Cannot delete member with unpaid fines.");

        // If member has an account, it will be handled by the relationship (SetNull or cascade)
        // In our configuration, we have SetNull for Account.MemberId.
        // But if we want to delete the account too, we should do it explicitly.
        if (member.Account != null)
        {
            _context.Accounts.Remove(member.Account);
        }

        _context.Members.Remove(member);
        await _context.SaveChangesAsync();
    }
}
