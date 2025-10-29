using System.Collections.Generic;
using System.Linq;
using LibraryManagement.Models;

namespace LibraryManagement.Services
{
    public class InMemoryBookService : IBookService
    {
        private readonly List<Book> _books = new();
        private int _nextId = 1;

        public InMemoryBookService()
        {
            Create(new Book { Title = "The Alchemist", Author = "Paulo Coelho", ISBN = "9780061122415", PublishedYear = 1988, AvailableCopies = 3 });
            Create(new Book { Title = "Clean Code", Author = "Robert C. Martin", ISBN = "9780132350884", PublishedYear = 2008, AvailableCopies = 2 });
        }

        public Book Create(Book book)
        {
            book.Id = _nextId++;
            _books.Add(book);
            return book;
        }

        public bool Delete(int id)
        {
            var b = _books.FirstOrDefault(x => x.Id == id);
            if (b == null) return false;
            _books.Remove(b);
            return true;
        }

        public IEnumerable<Book> GetAll() => _books;

        public Book? GetById(int id) => _books.FirstOrDefault(x => x.Id == id);

        public bool Update(Book book)
        {
            var existing = _books.FirstOrDefault(x => x.Id == book.Id);
            if (existing == null) return false;
            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.ISBN = book.ISBN;
            existing.PublishedYear = book.PublishedYear;
            existing.AvailableCopies = book.AvailableCopies;
            return true;
        }
    }
}
