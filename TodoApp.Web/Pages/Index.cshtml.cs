using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using TodoApp.Web.Data;
using TodoApp.Web.Models;

namespace TodoApp.Web.Pages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly IMemoryCache _cache;
    private const string CacheKey = "TodoListCache";

    public IndexModel(AppDbContext context, IMemoryCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public List<TodoItem> TodoItems { get; set; } = new();

    [BindProperty]
    public string NewTodoTitle { get; set; } = string.Empty;

    public async Task OnGetAsync()
    {
        if (!_cache.TryGetValue(CacheKey, out List<TodoItem>? items))
        {
            items = await _context.TodoItems.ToListAsync();
            var cacheOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(5));
            _cache.Set(CacheKey, items, cacheOptions);
        }
        TodoItems = items ?? new();
    }

    public async Task<IActionResult> OnPostAddAsync()
    {
        if (string.IsNullOrWhiteSpace(NewTodoTitle)) return RedirectToPage();

        var item = new TodoItem { Title = NewTodoTitle };
        _context.TodoItems.Add(item);
        await _context.SaveChangesAsync();
        _cache.Remove(CacheKey);

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var item = await _context.TodoItems.FindAsync(id);
        if (item != null)
        {
            _context.TodoItems.Remove(item);
            await _context.SaveChangesAsync();
            _cache.Remove(CacheKey);
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleAsync(int id)
    {
        var item = await _context.TodoItems.FindAsync(id);
        if (item != null)
        {
            item.IsCompleted = !item.IsCompleted;
            await _context.SaveChangesAsync();
            _cache.Remove(CacheKey);
        }
        return RedirectToPage();
    }
}