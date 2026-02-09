using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;

public class ProductController : Controller
{
    private readonly ApplicationDbContext _context;
    public ProductController(ApplicationDbContext context)
    {
        _context = context;
    }
    // GET: Products
    public async Task<IActionResult> Index()
    {
        return View(await _context.Products.ToListAsync());
    }
    // GET: Products/Details/5
    public async Task<IActionResult> Details(int? Id)
    {
        if (Id == null) return NotFound();
        var product = await _context.Products.FirstOrDefaultAsync(m => m.Id == Id);
        if (product == null) return NotFound();
        return View(product);
    }
    // GET: Products/Create
    public IActionResult Create()
    {
        return View();
    }
    // POST: Products/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Cost")] Product product)
    {
        if (ModelState.IsValid)
        {
            _context.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(product);
    }
    // GET: Products/Edit/5
    public async Task<IActionResult> Edit(int? Id)
    {
        if (Id == null) return NotFound();
        var product = await _context.Products.FindAsync(Id);
        if (product == null) return NotFound();
        return View(product);
    }
    // POST: Products/Edit/5
   [HttpPost]
   [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int Id, [Bind("Id,Name,Cost")] Product product)
    {
        if (Id != product.Id) return NotFound();
        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(product);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Products.Any(e => e.Id == product.Id))
                    return NotFound();
                else
                    throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(product);
    }
    //GET: Products/Delete/5
    public async Task<IActionResult> Delete(int? Id)
    {
        if (Id == null) return NotFound();
        var product = await _context.Products.FirstOrDefaultAsync(m => m.Id == Id);
        if (product == null) return NotFound();
        return View(product);
    }
    // POST: Products/Delete/5
   [HttpPost, ActionName("Delete")]
   [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int Id)
    {
        var Product = await _context.Products.FindAsync(Id);
        _context.Products.Remove(Product);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}