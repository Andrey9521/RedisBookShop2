using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using RedisBookShop2.Data;
using RedisBookShop2.Models;

namespace RedisBookShop2.Services;

public class BookService
{
    private readonly BookShopDbContext _db;
    private readonly IDistributedCache _cache;

    public BookService(BookShopDbContext db, IDistributedCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task<List<Book>> GetAllBooksAsync()
    {
        var cached = await _cache.GetStringAsync("books_all");

        if (cached != null)
        {
            Console.WriteLine("Redis has data in cached");
            return JsonSerializer.Deserialize<List<Book>>(cached)!;
        }
        
        Console.WriteLine("Sql q to database");
        var books = _db.Books.OrderBy(b => b.Title).ToList();

        await _cache.SetStringAsync("book_all", JsonSerializer.Serialize(books), new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
        });
        return books;
    }

    public async Task<Book> GetBookByIdAsync(int id)
    {
        var cachedKey = $"book_{id}";
    
        var cached = await _cache.GetStringAsync(cachedKey);
        if (cached != null)
        {
            Console.WriteLine($"REDIS HAS THIS BOOK {id}");
            return JsonSerializer.Deserialize<Book>(cached)!;
        }
    
        Console.WriteLine($"Get form sql book by id {id}");
        var book = await _db.Books.FindAsync(id);

        if (book != null)
        {
            await _cache.SetStringAsync(cachedKey,
                JsonSerializer.Serialize(book),
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow =  TimeSpan.FromMinutes(10)
                }
            );
        }
        return book;
    }

    public async Task InvalidateCacheAsync()
    {
        Console.WriteLine("Redis cache clear");
        await _cache.RemoveAsync("book_all");
    }

    public async Task CreateBookAsync(Book book)
    {
        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        
        var json = JsonSerializer.Serialize(book);
        var key = $"book_{book.Id}";
        await _cache.SetStringAsync(key, json);
    }
    public async Task UpdateBookAsync(Book book)
    {
        _db.Books.Update(book);
        await _db.SaveChangesAsync();
        
        var key = $"book_{book.Id}";
        await _cache.SetStringAsync(key, JsonSerializer.Serialize(book));
    }

    public async Task DeleteBookAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Book ID must be greater than 0", nameof(id));
        }

        var book = await _db.Books.FindAsync(id);
        if (book == null)
        {
            throw new KeyNotFoundException($"Book with ID {id} not found");
        }

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();

        Console.WriteLine("Redis delete book");
        await _cache.RemoveAsync($"book:{id}");
    }

}