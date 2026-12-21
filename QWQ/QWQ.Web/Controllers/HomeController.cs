using QWQ.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QWQ.Web.BLL;
using QWQ.Web.ViewModels.Statistics;
using QWQ.Web.ViewModels.Transaction;
using System.Diagnostics;
using System.Security.Claims;

namespace QWQ.Web.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IStatisticsBLL statisticsBLL;
        private readonly ITransactionBLL transactionBLL;
        private readonly IWalletBLL walletBLL;

        public HomeController(
            IStatisticsBLL statisticsBLL,
            ITransactionBLL transactionBLL,
            IWalletBLL walletBLL)
        {
            this.statisticsBLL = statisticsBLL;
            this.transactionBLL = transactionBLL;
            this.walletBLL = walletBLL;
        }

        public IActionResult Index()
        {
            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int userId))
            {
                return RedirectToAction("Login", "Account");
            }

            DateTime today = DateTime.Today;
            DateTime startDate = new DateTime(today.Year, today.Month, 1);

            // 取得本月統計資料
            ViewBag.Statistics = statisticsBLL.GetStatisticsByDateRange(
                userId,
                startDate,
                today
            );

            // 取得最近五筆收支紀錄
            TransactionViewModel transactionVM = new TransactionViewModel();

            transactionVM.RecentTransactions = transactionBLL.GetTransactionsByUserId(userId)
                .OrderByDescending(transaction => transaction.TransactionDate)
                .Take(5)
                .ToList();

            // 載入快速記帳表單選項
            SetFormOptions(transactionVM.TransactionEditor, userId);

            return View(transactionVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateTransaction(TransactionEditorViewModel transactionVM)
        {
            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int userId))
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "請確認收支資料是否填寫完整。";
                return RedirectToAction("Index");
            }

            string result = transactionBLL.CreateTransaction(transactionVM, userId);

            if (!string.IsNullOrEmpty(result))
            {
                TempData["ErrorMessage"] = result;
            }
            else
            {
                TempData["SuccessMessage"] = "交易紀錄已新增";
            }

            return RedirectToAction("Index");
        }

        private void SetFormOptions(TransactionEditorViewModel transactionVM, int userId)
        {
            transactionVM.WalletOptions = walletBLL.GetWalletsByUserId(userId)
                .Select(wallet => new SelectListItem
                {
                    Text = wallet.WalletName,
                    Value = wallet.WalletId.ToString()
                }).ToList();

            var incomeGroup = new SelectListGroup { Name = "收入" };
            var expenseGroup = new SelectListGroup { Name = "支出" };

            transactionVM.CategoryOptions = transactionBLL.GetCategoriesByUserId(userId)
                .Select(category => new SelectListItem
                {
                    Text = category.CategoryName,
                    Value = category.CategoryId.ToString(),
                    Group = category.TransactionType == "Income" ? incomeGroup : expenseGroup
                }).ToList();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
