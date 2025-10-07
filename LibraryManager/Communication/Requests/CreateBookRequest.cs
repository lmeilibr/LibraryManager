using LibraryManager.Entities;

namespace LibraryManager.Communication.Requests;

public class CreateBookRequest
{
    public string Title { get; set; }
    public string Author { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    public Genre Genre { get; set; }

    public Decimal Price { get; set; }
    public int stock { get; set; }
}