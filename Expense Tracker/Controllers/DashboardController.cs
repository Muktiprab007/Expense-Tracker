using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Expense_Tracker.Models;

namespace Expense_Tracker.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Last 7 days
            var startDate = DateTime.Today.AddDays(-6);
            var endDate = DateTime.Today;

            var transactions = await _context.Transactions
                .Include(t => t.Category)
                .Where(t => t.Date >= startDate && t.Date <= endDate)
                .ToListAsync();

            // Total Income
            ViewBag.TotalIncome = transactions
                .Where(t => t.Category?.Type == "Income")
                .Sum(t => t.Amount);

            // Total Expense
            ViewBag.TotalExpense = transactions
                .Where(t => t.Category?.Type == "Expense")
                .Sum(t => t.Amount);

            // Balance
            ViewBag.Balance = ViewBag.TotalIncome - ViewBag.TotalExpense;

            // Donut Chart — expense by category
            var expenseByCategory = transactions
                .Where(t => t.Category?.Type == "Expense")
                .GroupBy(t => t.Category!.Title)
                .Select(g => new
                {
                    Label = g.Key,
                    Amount = g.Sum(t => t.Amount)
                })
                .OrderByDescending(x => x.Amount)
                .ToList();

            ViewBag.DonutLabels = System.Text.Json.JsonSerializer.Serialize(
                expenseByCategory.Select(x => x.Label).ToList());
            ViewBag.DonutData = System.Text.Json.JsonSerializer.Serialize(
                expenseByCategory.Select(x => x.Amount).ToList());

            // Spline Chart — income vs expense per day (last 7 days)
            var days = Enumerable.Range(0, 7)
                .Select(i => startDate.AddDays(i))
                .ToList();

            var incomePerDay = days.Select(day =>
                transactions
                    .Where(t => t.Date.Date == day && t.Category?.Type == "Income")
                    .Sum(t => t.Amount)
            ).ToList();

            var expensePerDay = days.Select(day =>
                transactions
                    .Where(t => t.Date.Date == day && t.Category?.Type == "Expense")
                    .Sum(t => t.Amount)
            ).ToList();

            ViewBag.SplineLabels = System.Text.Json.JsonSerializer.Serialize(
                days.Select(d => d.ToString("dd MMM")).ToList());
            ViewBag.IncomeData = System.Text.Json.JsonSerializer.Serialize(incomePerDay);
            ViewBag.ExpenseData = System.Text.Json.JsonSerializer.Serialize(expensePerDay);

            // Recent Transactions (last 5)
            var recentTransactions = await _context.Transactions
                .Include(t => t.Category)
                .OrderByDescending(t => t.Date)
                .Take(5)
                .ToListAsync();

            ViewBag.RecentTransactions = recentTransactions;

            return View();
        }
    }
}