using BusinessLayer.Exceptions;
using BusinessLayer.Interfaces;
using DataAccessLayer;
using Microsoft.EntityFrameworkCore;
using Models.Entities;
using Models.Enums;

namespace BusinessLayer.Services;

public class BookService : IBookService
{
    private readonly LibraryDbContext _context;

    public BookService(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<Book> AddBook(int categoryId, string title, string author, string? description)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required.");
        if (string.IsNullOrWhiteSpace(author)) throw new ArgumentException("Author is required.");

        // checking whether category exists
        var categoryExists = await _context.BookCategories.AnyAsync(c => c.CategoryId == categoryId);

        if (!categoryExists)
            throw new BookNotFoundException("Category not found.");

        var book = new Book
        {
            CategoryId = categoryId,
            Title = title.Trim(),
            Author = author.Trim(),
            Description = description?.Trim(),
            DateCreated = DateTime.UtcNow
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        return book;
    }

    public async Task<BookCopy> AddBookCopy(int bookId)
    {
        var book = await GetBookById(bookId);

        if (book is null)
            throw new BookNotFoundException("Book not found.");

        var copy = new BookCopy
        {
            BookId = bookId,
            CopyStatus = CopyStatus.Available,
            DateAdded = DateTime.UtcNow
        };

        _context.BookCopies.Add(copy);
        await _context.SaveChangesAsync();

        return copy;
    }

    public async Task<List<BookCategory>> GetCategories()
    {
        return await _context.BookCategories
            .OrderBy(x => x.CategoryName)
            .ToListAsync();
    }
    

    public async Task<List<BookCopy>> GetAvailableBooks()
    {
        return await _context.BookCopies
            .Include(b => b.Book)
                .ThenInclude(b => b.Category)
            .Where(b => b.CopyStatus == CopyStatus.Available)
            .OrderByDescending(b => b.DateAdded)
            .ToListAsync();
    }

    public async Task<List<Book>> SearchBooks(string? title, string? author, int? categoryId)
    {
        // building query dynamically based on search input
        var query = _context.Books
            .Include(x => x.Category)
            .AsQueryable(); //Converts data into a query that can still be modified

        if (!string.IsNullOrWhiteSpace(title))
            query = query.Where(x => x.Title.Contains(title));

        if (!string.IsNullOrWhiteSpace(author))
            query = query.Where(x => x.Author.Contains(author));

        if (categoryId.HasValue)
            query = query.Where(x => x.CategoryId == categoryId.Value);

        return await query.ToListAsync(); //converts result into a list.
    }

    public async Task MarkCopyStatus(int copyId, CopyStatus status)
    {
        var copy = await GetCopyById(copyId);

        if (copy is null)
            throw new BookNotFoundException("Book copy not found.");

        copy.CopyStatus = status;

        await _context.SaveChangesAsync();
    }

    public async Task<Book?> GetBookById(int bookId)
    {
        return await _context.Books
            .FirstOrDefaultAsync(b => b.BookId == bookId);
    }

    public async Task<BookCopy?> GetCopyById(int copyId)
    {
        return await _context.BookCopies
            .FirstOrDefaultAsync(b => b.CopyId == copyId);
    }

    public async Task<List<BookCopy>> GetCopiesByBookId(int bookId)
    {
        return await _context.BookCopies
            .Where(c => c.BookId == bookId)
            .ToListAsync();
    }
}