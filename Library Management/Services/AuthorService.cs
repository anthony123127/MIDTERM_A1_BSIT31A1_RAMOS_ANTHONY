using Library_Management.Models;
using Library_Management_Domain.Entities;

namespace Library_Management.Services
{
    public class AuthorService
    {
        private readonly BookService _bookService = BookService.Instance;

        // Get the authors collection from BookService
        private ICollection<Author> Authors => _bookService.GetType()
            .GetField("_authors", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.GetValue(_bookService) as ICollection<Author> ?? new List<Author>();

        private ICollection<Book> Books => _bookService.GetType()
            .GetField("_books", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.GetValue(_bookService) as ICollection<Book> ?? new List<Book>();

        private ICollection<BookCopy> BookCopies => _bookService.GetType()
            .GetField("_bookCopies", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.GetValue(_bookService) as ICollection<BookCopy> ?? new List<BookCopy>();

        public void AddAuthor(AddAuthorViewModel authorViewModel)
        {
            ArgumentNullException.ThrowIfNull(authorViewModel, nameof(authorViewModel));

            var newAuthor = new Author
            {
                Id = Guid.NewGuid(),
                Name = authorViewModel.Name,
                Biography = authorViewModel.Biography,
                BirthDate = authorViewModel.BirthDate,
                ProfileImageUrl = authorViewModel.ProfileImageUrl,
                Books = new List<Book>(),
                IsArchived = false
            };

            Authors.Add(newAuthor);
        }

        public IEnumerable<AuthorListViewModel> GetAuthors(bool includeArchived = false)
        {
            var authorsQuery = Authors.AsQueryable();
            
            if (!includeArchived)
            {
                authorsQuery = authorsQuery.Where(a => !a.IsArchived);
            }

            return authorsQuery.Select(a => new AuthorListViewModel
            {
                AuthorId = a.Id,
                Name = a.Name,
                Biography = a.Biography,
                BirthDate = a.BirthDate,
                ProfileImageUrl = a.ProfileImageUrl,
                TotalBooks = a.Books.Count(b => !b.IsArchived),
                IsArchived = a.IsArchived
            }).OrderBy(a => a.Name);
        }

        public AuthorDetailsViewModel? GetAuthorById(Guid id)
        {
            var author = Authors.FirstOrDefault(a => a.Id == id);
            if (author == null) return null;

            var authorBooks = author.Books.Where(b => !b.IsArchived).Select(b => new BookListViewModel
            {
                BookId = b.Id,
                Title = b.Title,
                ISBN = b.ISBN,
                Description = b.Description,
                Genre = b.Genre,
                PublishedDate = b.PublishedDate,
                CoverImageUrl = BookCopies.FirstOrDefault(bc => bc.Book.Id == b.Id)?.CoverImageUrl,
                AuthorName = author.Name,
                AuthorProfileImageUrl = author.ProfileImageUrl,
                TotalCopies = BookCopies.Count(bc => bc.Book.Id == b.Id),
                AvailableCopies = BookCopies.Count(bc => bc.Book.Id == b.Id && bc.PulloutDate == null)
            }).ToList();

            return new AuthorDetailsViewModel
            {
                AuthorId = author.Id,
                Name = author.Name,
                Biography = author.Biography,
                BirthDate = author.BirthDate,
                ProfileImageUrl = author.ProfileImageUrl,
                IsArchived = author.IsArchived,
                Books = authorBooks
            };
        }

        public EditAuthorViewModel? GetAuthorForEdit(Guid id)
        {
            var author = Authors.FirstOrDefault(a => a.Id == id);
            if (author == null) return null;

            return new EditAuthorViewModel
            {
                AuthorId = author.Id,
                Name = author.Name,
                Biography = author.Biography,
                BirthDate = author.BirthDate,
                ProfileImageUrl = author.ProfileImageUrl
            };
        }

        public void UpdateAuthor(EditAuthorViewModel authorViewModel)
        {
            ArgumentNullException.ThrowIfNull(authorViewModel, nameof(authorViewModel));

            var author = Authors.FirstOrDefault(a => a.Id == authorViewModel.AuthorId);
            if (author == null)
                throw new KeyNotFoundException("Author not found.");

            author.Name = authorViewModel.Name;
            author.Biography = authorViewModel.Biography;
            author.BirthDate = authorViewModel.BirthDate;
            author.ProfileImageUrl = authorViewModel.ProfileImageUrl;
        }

        public void DeleteAuthor(Guid id)
        {
            var author = Authors.FirstOrDefault(a => a.Id == id);
            if (author == null)
                throw new KeyNotFoundException("Author not found.");

            // Check if author has books - if so, archive instead of delete
            if (author.Books.Any(b => !b.IsArchived))
            {
                throw new InvalidOperationException("Cannot delete author with active books. Archive the author instead.");
            }

            // Remove all book copies and books for this author
            var authorBooks = author.Books.ToList();
            foreach (var book in authorBooks)
            {
                var bookCopies = BookCopies.Where(bc => bc.Book.Id == book.Id).ToList();
                foreach (var bookCopy in bookCopies)
                {
                    BookCopies.Remove(bookCopy);
                }
                Books.Remove(book);
            }

            Authors.Remove(author);
        }

        public void ArchiveAuthor(Guid id)
        {
            var author = Authors.FirstOrDefault(a => a.Id == id);
            if (author == null)
                throw new KeyNotFoundException("Author not found.");

            author.IsArchived = true;
            
            // Archive all books by this author
            foreach (var book in author.Books)
            {
                book.IsArchived = true;
            }
        }

        public void RestoreAuthor(Guid id)
        {
            var author = Authors.FirstOrDefault(a => a.Id == id);
            if (author == null)
                throw new KeyNotFoundException("Author not found.");

            author.IsArchived = false;
            
            // Restore all books by this author
            foreach (var book in author.Books)
            {
                book.IsArchived = false;
            }
        }

        // Singleton pattern
        private static AuthorService? _instance;
        public static AuthorService Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new AuthorService();
                }
                return _instance;
            }
        }
    }
}
