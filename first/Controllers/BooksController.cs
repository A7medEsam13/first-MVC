using first.Data;
using first.Models;
using first.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace first.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BooksController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var books = await _context.Books
                .Include(b => b.Auther)
                .ToListAsync();
            var bookVMs = books.Select(b => new BookViewModel
            {
                Id = b.Id,
                Name = b.Name,
                Description = b.Description,
                Price = b.Price,
                Stock = b.Stock,
                AutherName = b.Auther.Name
            }).ToList();

            return View(bookVMs);
        }
        
        

        public async Task<IActionResult> Create()
        {
            var authers = await _context.Authers.ToListAsync();
            ViewBag.Authers = authers.Select(a => new SelectListItem { Value = a.Id.ToString(), Text = a.Name }).ToList();
            return View();
        }

        public async Task<IActionResult> SaveCreate(Book book)
        {
            book.AutherId = 1;
            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var book = await _context.Books.FindAsync(id);
            return View(book);
        }

        public async Task<IActionResult> SaveEdit(Book book)
        {
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var book = await _context.Books.FindAsync(id);
            return View(book);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books.FindAsync(id);
            _context.Books.Remove(book);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
