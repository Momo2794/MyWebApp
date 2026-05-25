using MyWebApp.Models;

namespace MyWebApp.Data.Service
{
    public interface IExpensesService
    {
        Task<IEnumerable<Expense>> GetAllExpenses();
        Task AddExpense(Expense expense);
        IQueryable<Expense> GetExpensesForChart();
    }
}