using MyWebApp.Data;
using Microsoft.AspNetCore.Mvc;
using MyWebApp.Models;
using Microsoft.EntityFrameworkCore;
using MyWebApp.Data.Service;

namespace MyWebApp.Controllers
{
    public class ExpensesController : Controller
    {
        private readonly IExpensesService _expensesService;

        public ExpensesController(IExpensesService expensesService)
        {
            _expensesService = expensesService;
        }

        public async Task<IActionResult> Index()
        {
            var expenses = await _expensesService.GetAllExpenses();
            return View(expenses);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Create(Expense expense)
        {
            if (ModelState.IsValid)
            {
                await _expensesService.AddExpense(expense);
                
                return RedirectToAction("Index");
            }
            return View(expense);
        }

        public ActionResult GetChart()
        {
            var data = _expensesService.GetExpensesForChart().ToList();
            return Json(data);
        }
    }
}
