using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Caching.Memory;
using TodoApp.Web.Data;
using TodoApp.Web.Models;

namespace TodoApp.Web.Pages;

public class EditModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly IMemoryCache _cache;

    public EditModel(AppDbContext context, IMemoryCache cache)
    {
        _context = context;
        _cache = cache;
    }

    [BindProperty]
    public TodoItem TodoItem { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await _context.TodoItems.FindAsync(id);
        if (item == null) return RedirectToPage("./Index");

        TodoItem = item;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var itemToUpdate = await _context.TodoItems.FindAsync(TodoItem.Id);
        if (itemToUpdate == null) return RedirectToPage("./Index");

        itemToUpdate.Title = TodoItem.Title;
        itemToUpdate.IsCompleted = TodoItem.IsCompleted;

        await _context.SaveChangesAsync();
        _cache.Remove("TodoListCache");

        return RedirectToPage("./Index");
    }
}