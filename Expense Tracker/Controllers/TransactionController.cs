using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Expense_Tracker.Models;

public class TransactionController : Controller
{
    private readonly ApplicationDbContext _context;

    public TransactionController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Transaction
    public async Task<IActionResult> Index()
    {
        var transactions = await _context.Transactions
            .Include(t => t.Category)
            .OrderByDescending(t => t.Date)
            .ToListAsync();
        return View(transactions);
    }

    // GET: Transaction/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var transaction = await _context.Transactions
            .Include(t => t.Category)
            .FirstOrDefaultAsync(m => m.TransactionId == id);

        if (transaction == null) return NotFound();

        return View(transaction);
    }

    // GET: Transaction/Create
    public IActionResult Create()
    {
        PopulateCategoryDropdown();
        return View(new Transaction());
    }

    // POST: Transaction/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("TransactionId,CategoryId,Amount,Note,Date")] Transaction transaction)
    {
        if (ModelState.IsValid)
        {
            _context.Add(transaction);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        PopulateCategoryDropdown(transaction.CategoryId);
        return View(transaction);
    }

    // GET: Transaction/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var transaction = await _context.Transactions.FindAsync(id);
        if (transaction == null) return NotFound();

        PopulateCategoryDropdown(transaction.CategoryId);
        return View(transaction);
    }

    // POST: Transaction/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("TransactionId,CategoryId,Amount,Note,Date")] Transaction transaction)
    {
        if (id != transaction.TransactionId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(transaction);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TransactionExists(transaction.TransactionId))
                    return NotFound();
                else
                    throw;
            }
            return RedirectToAction(nameof(Index));
        }
        PopulateCategoryDropdown(transaction.CategoryId);
        return View(transaction);
    }

    // GET: Transaction/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var transaction = await _context.Transactions
            .Include(t => t.Category)
            .FirstOrDefaultAsync(m => m.TransactionId == id);

        if (transaction == null) return NotFound();

        return View(transaction);
    }

    // POST: Transaction/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var transaction = await _context.Transactions.FindAsync(id);
        if (transaction != null)
        {
            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool TransactionExists(int id)
    {
        return _context.Transactions.Any(e => e.TransactionId == id);
    }

    private void PopulateCategoryDropdown(int? selectedId = null)
    {
        ViewBag.Categories = new SelectList(
            _context.Categories.OrderBy(c => c.Title),
            "CategoryId", "Title", selectedId
        );
        ViewBag.CategoryWithType = _context.Categories
            .OrderBy(c => c.Title)
            .Select(c => new { c.CategoryId, c.Title, c.Icon, c.Type })
            .ToList();
    }
}
