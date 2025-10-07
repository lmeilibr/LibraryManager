using LibraryManager.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using LibraryManager.Communication.Requests;

namespace LibraryManager.Controllers;

public class BookController : ControllerBase
{
    private static readonly Dictionary<Guid, Book> _books = new();

    [HttpPost()]
    [Route("books")]
    public IActionResult Create([FromBody] CreateBookRequest book)
    {
        var id = Guid.NewGuid();
        Book newBook = new Book
        {
            Id = id, Author = book.Author, Genre = book.Genre, Price = book.Price, stock = book.stock
        };
            
        _books.Add(id, newBook);
        return Created("", newBook);
    }

    [HttpGet()]
    [Route("books")]
    public IActionResult GetAllBooks()
    {
        return Ok(_books.Values);
    }

    [HttpPut()]
    [Route("books/{id}")]
    public IActionResult EditBook([FromBody] CreateBookRequest book, Guid id)
    {
        if (!_books.ContainsKey(id))
        {
            return NotFound();
        }
        
        Book updatedBook = _books[id];
        updatedBook.Title = book.Title;
        updatedBook.Author = book.Author;
        updatedBook.Genre = book.Genre;
        updatedBook.Price = book.Price;
        updatedBook.stock = book.stock;
        
        _books[id] = updatedBook;
        return Ok(updatedBook);
    }

    [HttpDelete()]
    [Route("books/{id}")]
    public IActionResult DeleteBook(Guid id)
    {
        if (!_books.ContainsKey(id))
        {
            return NotFound();
        }

        _books.Remove(id);
        return NoContent();
    }

    [HttpGet()]
    [Route("books/{id}")]
    public IActionResult GetBookById(Guid id)
    {
        if (!_books.ContainsKey(id))
        {
            return NotFound();
        }

        return Ok(_books[id]);
    }
}