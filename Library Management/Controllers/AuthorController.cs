using Library_Management.Models;
using Library_Management.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library_Management.Controllers
{
    public class AuthorController : Controller
    {
        private readonly AuthorService _authorService = AuthorService.Instance;

        public IActionResult Index()
        {
            var authors = _authorService.GetAuthors();
            return View(authors);
        }

        public IActionResult Details(Guid id)
        {
            var author = _authorService.GetAuthorById(id);
            if (author == null)
                return NotFound();

            return View(author);
        }

        public IActionResult AddModal()
        {
            return PartialView("_AddAuthorPartial");
        }

        [HttpPost]
        public IActionResult Add(AddAuthorViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _authorService.AddAuthor(vm);
            return Ok();
        }

        public IActionResult EditModal(Guid id)
        {
            var editAuthorViewModel = _authorService.GetAuthorForEdit(id);
            if (editAuthorViewModel == null)
                return NotFound();

            return PartialView("_EditAuthorPartial", editAuthorViewModel);
        }

        [HttpPost]
        public IActionResult Edit(EditAuthorViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                _authorService.UpdateAuthor(vm);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        public IActionResult DeleteModal(Guid id)
        {
            var author = _authorService.GetAuthorById(id);
            if (author == null)
                return NotFound();

            return PartialView("_DeleteAuthorPartial", author);
        }

        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            try
            {
                _authorService.DeleteAuthor(id);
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
        public IActionResult Archive(Guid id)
        {
            try
            {
                _authorService.ArchiveAuthor(id);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        public IActionResult Restore(Guid id)
        {
            try
            {
                _authorService.RestoreAuthor(id);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // Archive view - shows archived authors
        public IActionResult Archive()
        {
            var archivedAuthors = _authorService.GetAuthors(includeArchived: true)
                .Where(a => a.IsArchived);
            return View("Archive", archivedAuthors);
        }
    }
}
