using System.ComponentModel.DataAnnotations;

namespace RandomQuoteApi.Models;

public class QuoteDto
{
    public int Id { get; set; }
    public string Text { get; set; } = "";
    public string Author { get; set; } = "";
    public string Category { get; set; } = "";
}

public class CreateQuoteDto
{
    [Required]
    public string Text { get; set; } = "";

    [Required]
    public string Author { get; set; } = "";

    [Required]
    public string Category { get; set; } = "";
}
