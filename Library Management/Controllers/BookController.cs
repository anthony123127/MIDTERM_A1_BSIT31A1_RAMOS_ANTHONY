using Library_Management.Models;
using Microsoft.AspNetCore.Mvc;

namespace Library_Management.Controllers
{
    public class BookController : Controller
    {
        public IActionResult Index()
        {
            var books = BookService.Instance.GetBooks();
            return View(books);
        }

        public IActionResult AddModal()
        {
            return PartialView("_AddBookPartial");
        }

        [HttpPost]
        public IActionResult Add(AddBookViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View("AddModal", vm); // Re-render the modal with validation errors
            }

            BookService.Instance.AddBook(vm);

            return RedirectToAction("Index");
        }


        public IActionResult EditModal(Guid id)
        {
            var editBookViewModel = BookService.Instance.GetBookById(id);
            if (editBookViewModel == null)
                return NotFound();

            return PartialView("_EditBookPartial", editBookViewModel);
        }

        [HttpPost]
        public IActionResult Edit(EditBookViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            BookService.Instance.UpdateBook(vm);
            return Ok();
        }

        
        public IActionResult DeleteModal(Guid id)
        {
            var book = BookService.Instance.GetBookById(id);
            if (book == null)
                return NotFound();

            return PartialView("_DeleteBookPartial", book);
        }

        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var book = BookService.Instance.GetBookById(id);
            if (book == null)
                return NotFound();

            BookService.Instance.DeleteBook(id);
            return Ok(); 
        }

        private readonly BookService _bookService = BookService.Instance;
        
        [HttpGet]
        public IActionResult AddCopy(Guid bookId)
        {
            var vm = new AddBookCopyViewModel
            {
                BookId = bookId
            };
            return View(vm);
        }

        
        [HttpPost]
        public IActionResult AddCopy(AddBookCopyViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            _bookService.AddBookCopy(vm);
            return RedirectToAction("Details", new { id = vm.BookId }); // Redirect to book details
        }

        public IActionResult PulloutModal(Guid bookCopyId)
        {
            var bookCopy = _bookService.GetBookCopyById(bookCopyId);
            if (bookCopy == null)
                return NotFound();

            var vm = new PulloutBookCopyViewModel
            {
                BookCopyId = bookCopyId,
                BookTitle = bookCopy.Book?.Title,
                CoverImageUrl = bookCopy.CoverImageUrl,
                Condition = bookCopy.Condition
            };

            return PartialView("_PulloutBookCopyPartial", vm);
        }

        [HttpPost]
        public IActionResult Pullout(PulloutBookCopyViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                _bookService.PulloutBookCopy(vm.BookCopyId, vm.PulloutReason!);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult RestoreBookCopy(Guid bookCopyId)
        {
            try
            {
                _bookService.RestoreBookCopy(bookCopyId);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        public IActionResult Archive(Guid id)
        {
            try
            {
                _bookService.ArchiveBook(id);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        public IActionResult RestoreBook(Guid id)
        {
            try
            {
                _bookService.RestoreBook(id);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // Archive view - shows archived books
        public IActionResult Archive()
        {
            var archivedBooks = _bookService.GetBooks(includeArchived: true)
                .Where(b => b.IsArchived);
            return View("Archive", archivedBooks);
        }

        // Details action to include book copies
        public IActionResult Details(Guid id)
        {
            var book = _bookService.GetBooks().FirstOrDefault(b => b.BookId == id);
            if (book == null)
                return NotFound();

            // Get book copies for this book
            var bookCopies = _bookService.GetBookCopiesByBookId(id);
            ViewBag.BookCopies = bookCopies;

            return View(book);
        }

    }
}
