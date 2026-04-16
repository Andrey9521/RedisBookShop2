using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RedisBookShop2.Models;
using RedisBookShop2.Services;

namespace RedisBookShop2.Controllers;

public class HomeController : Controller
{
    private readonly BookService _bookService;

    public HomeController(BookService bookService)
    {
        _bookService = bookService;
    }

    public async Task<IActionResult> Index()
    {
        var books = await _bookService.GetAllBooksAsync();
        return View(books);
    }

    public async Task<IActionResult> Details(int id)
    {
        if (id <= 0) return NotFound();
        var books = await _bookService.GetBookByIdAsync(id);
        if (books == null) return NotFound();
        return View(books);
    }


    public async Task<IActionResult> Created()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Created(Book book)
    {
        if(!ModelState.IsValid) return View(book);
        
        await _bookService.CreateBookAsync(book);
        return RedirectToAction(nameof(Index));
    }
    
    public async Task<IActionResult> Edit(int id)
    {
        if (id <= 0) return NotFound();
        var book = await _bookService.GetBookByIdAsync(id);
        if (book == null) return NotFound();
        return View(book);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Book book)
    {
        if (!ModelState.IsValid) return View(book);

        var oldBook = await _bookService.GetBookByIdAsync(book.Id);
        if (oldBook == null) return NotFound();
        
        oldBook.Title = book.Title;
        oldBook.Author = book.Author;
        oldBook.Genre = book.Genre;
        oldBook.Price = book.Price;
        oldBook.Year = book.Year;
        oldBook.InStock = book.InStock;

        await _bookService.UpdateBookAsync(oldBook);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0) return NotFound();
        var book = await _bookService.GetBookByIdAsync(id);
        if (book == null) return NotFound();
        return View(book);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (id <= 0) return NotFound();
        var book = await _bookService.GetBookByIdAsync(id);
        if (book == null) return NotFound();
        await _bookService.DeleteBookAsync(id);
        return RedirectToAction(nameof(Index));
    }


}