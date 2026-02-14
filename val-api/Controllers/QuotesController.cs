using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RandomQuoteApi.Data;
using RandomQuoteApi.Models;

namespace RandomQuoteApi.Controllers;

[ApiController]
[Route("quotes")]
public class QuotesController : ControllerBase
{
    private readonly AppDbContext _context;

    public QuotesController(AppDbContext context)
    {
        _context = context;
    }

    // GET /quotes?category=funny
    [HttpGet]
    public async Task<ActionResult<List<QuoteDto>>> GetQuotes([FromQuery] string? category)
    {
        IQueryable<Quote> query = _context.Quotes.Include(q => q.Category);

        if (!string.IsNullOrWhiteSpace(category))
        {
            var normalized = category.Trim().ToLowerInvariant();
            query = query.Where(q => q.Category != null && q.Category.Name.ToLower() == normalized);
        }

        var result = await query
            .OrderBy(q => q.Id)
            .Select(q => new QuoteDto
            {
                Id = q.Id,
                Text = q.Text,
                Author = q.Author,
                Category = q.Category != null ? q.Category.Name : string.Empty
            })
            .ToListAsync();

        return Ok(result);
    }

    // Optional helper endpoint (useful for CreatedAtAction)
    // GET /quotes/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<QuoteDto>> GetQuoteById([FromRoute] int id)
    {
        var quote = await _context.Quotes
            .Include(q => q.Category)
            .FirstOrDefaultAsync(q => q.Id == id);

        if (quote == null)
        {
            return NotFound();
        }

        return Ok(new QuoteDto
        {
            Id = quote.Id,
            Text = quote.Text,
            Author = quote.Author,
            Category = quote.Category?.Name ?? string.Empty
        });
    }

    // POST /quotes
    [HttpPost]
    public async Task<ActionResult<QuoteDto>> CreateQuote([FromBody] CreateQuoteDto dto)
    {
        var text = dto.Text?.Trim();
        var author = dto.Author?.Trim();
        var categoryName = dto.Category?.Trim();

        if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(author) || string.IsNullOrWhiteSpace(categoryName))
        {
            return BadRequest("Text, author, and category are required.");
        }

        categoryName = categoryName.ToLowerInvariant();

        // Automatic categorization: create the category if it doesn't exist
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Name == categoryName);
        if (category == null)
        {
            category = new Category { Name = categoryName };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
        }

        var quote = new Quote
        {
            Text = text,
            Author = author,
            CategoryId = category.Id
        };

        _context.Quotes.Add(quote);
        await _context.SaveChangesAsync();

        var result = new QuoteDto
        {
            Id = quote.Id,
            Text = quote.Text,
            Author = quote.Author,
            Category = category.Name
        };

        return CreatedAtAction(nameof(GetQuoteById), new { id = quote.Id }, result);
    }
}
