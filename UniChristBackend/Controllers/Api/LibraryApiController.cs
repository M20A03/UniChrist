using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;

namespace UniChristBackend.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibraryApiController : ControllerBase
    {
        private readonly UniChristDbContext _context;

        public LibraryApiController(UniChristDbContext context)
        {
            _context = context;
        }

        [HttpGet("books")]
        public async Task<IActionResult> GetBooks([FromQuery] string? query = null, [FromQuery] int? categoryId = null, [FromQuery] string? availability = null)
        {
            var booksQuery = _context.LibraryBooks
                .AsNoTracking()
                .Include(b => b.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query))
            {
                var q = query.Trim().ToLower();
                booksQuery = booksQuery.Where(b =>
                    b.Title.ToLower().Contains(q) ||
                    b.Author.ToLower().Contains(q) ||
                    b.Isbn.Contains(q) ||
                    (b.Publisher != null && b.Publisher.ToLower().Contains(q)) ||
                    (b.ShelfLocation != null && b.ShelfLocation.ToLower().Contains(q)));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                booksQuery = booksQuery.Where(b => b.CategoryId == categoryId.Value);
            }

            if (string.Equals(availability, "available", StringComparison.OrdinalIgnoreCase))
            {
                booksQuery = booksQuery.Where(b => b.AvailableCopies > 0);
            }
            else if (string.Equals(availability, "checkedout", StringComparison.OrdinalIgnoreCase))
            {
                booksQuery = booksQuery.Where(b => b.AvailableCopies == 0);
            }

            var books = await booksQuery.OrderBy(b => b.Title).Take(200).ToListAsync();
            return Ok(books);
        }
    }
}

