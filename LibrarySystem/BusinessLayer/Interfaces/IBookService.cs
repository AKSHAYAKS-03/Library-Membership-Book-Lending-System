using Models.Entities;
using Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Interfaces
{
    public interface IBookService
    {
        Task<Book> AddBook(int categoryId, string title, string author, string? description);
        Task<BookCopy> AddBookCopy(int bookId);
        Task<List<BookCategory>> GetCategories();
        Task<List<BookCopy>>  GetAvailableBooks();
        Task<List<Book>> SearchBooks(string? title, string? author, int? categoryId);
        Task MarkCopyStatus(int copyId, CopyStatus status);
        Task<Book?> GetBookById(int bookId);
        Task<BookCopy?> GetCopyById(int copyId);
        Task<List<BookCopy>> GetCopiesByBookId(int bookId);
    }
}
