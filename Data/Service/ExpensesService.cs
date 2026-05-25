using Microsoft.EntityFrameworkCore;
using MyWebApp.Models;

namespace MyWebApp.Data.Service
{
    public class ExpensesService : IExpensesService
    {
        private readonly FinanceAppContext _context;
        public ExpensesService(FinanceAppContext context)
        {
            _context = context;
        }

        public async Task AddExpense(Expense expense)
        {
            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Expense>> GetAllExpenses()
        {
            var expenses = await _context.Expenses.ToListAsync();
            return expenses;
        }

        public IQueryable<Expense> GetExpensesForChart()
        {
            var data = _context.Expenses
                .GroupBy(e => e.Category)
                .Select(g => new Expense
                {
                    Category = g.Key,
                    Amount = g.Sum(e => e.Amount)
                });

            return data;
        }
    }
}