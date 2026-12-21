using QWQ.Web.BLL;
using QWQ.Web.ViewModels.Transaction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QWQ.Web.Models;
using System.Security.Claims;

namespace QWQ.Web.Controllers
{
    [Authorize]
    public class TransactionController : Controller
    {
        private readonly ITransactionBLL transactionBLL;
        private readonly IWalletBLL walletBLL;
        public TransactionController(ITransactionBLL transactionBLL, IWalletBLL walletBLL)
        {
            this.transactionBLL = transactionBLL;
            this.walletBLL = walletBLL;
        }

        /// <summary>
        /// 顯示目前使用者的收支紀錄
        /// </summary>
        public IActionResult Index(string? walletType, int? walletId)
        {
            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdValue))
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(userIdValue);
            List<Wallet> walletList = walletBLL.GetWalletsByUserId(userId);

            // 確認資產類型是否合法
            if (walletType != "Cash" && walletType != "Bank" && walletType != "EWallet")
            {
                walletType = "";
            }

            // 依資產類型篩選資產
            List<Wallet> filteredWallets = walletList;

            if (!string.IsNullOrEmpty(walletType))
            {
                filteredWallets = walletList.Where(wallet => wallet.WalletType == walletType).ToList();
            }

            // 確認選擇的資產是否屬於目前使用者及所選類型
            if (walletId.HasValue && !filteredWallets.Any(wallet => wallet.WalletId == walletId.Value))
            {
                walletId = null;
            }

            List<TransactionListItemViewModel> transactionList =
                transactionBLL.GetTransactionsByUserId(userId);

            // 依資產名稱篩選交易
            if (walletId.HasValue)
            {
                transactionList = transactionList.Where(transaction => transaction.WalletId == walletId.Value).ToList();
            }
            // 只選擇資產類型時，顯示該類型所有資產的交易
            else if (!string.IsNullOrEmpty(walletType))
            {
                List<int> walletIds = filteredWallets.Select(wallet => wallet.WalletId).ToList();
                transactionList = transactionList.Where(transaction => walletIds.Contains(transaction.WalletId)).ToList();
            }

            // 決定要顯示哪些資產的餘額
            List<Wallet> displayWallets = filteredWallets;

            if (walletId.HasValue)
            {
                displayWallets = filteredWallets
                    .Where(wallet => wallet.WalletId == walletId.Value)
                    .ToList();
            }

            TransactionViewModel viewModel = new TransactionViewModel
            {
                TransactionList = transactionList,
                WalletList = displayWallets,
                SelectedWalletType = walletType ?? "",
                SelectedWalletId = walletId
            };

            return View(viewModel);
        }

        /// <summary>
        /// 顯示新增交易頁面
        /// </summary>
        public IActionResult Create()
        {
            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdValue))
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(userIdValue);
            TransactionEditorViewModel transactionVM = new TransactionEditorViewModel();
            SetFormOptions(transactionVM, userId);

            if (transactionVM.WalletOptions.Count == 0)
            {
                TempData["ErrorMessage"] = "請先建立啟用中的資產";
                return RedirectToAction("Index", "Wallet");
            }

            if (transactionVM.CategoryOptions.Count == 0)
            {
                TempData["ErrorMessage"] = "目前沒有可使用的交易類別";
                return RedirectToAction("Index");
            }

            return View("Editor", transactionVM);
        }

        /// <summary>
        /// 處理新增交易資料
        /// </summary>
        /// <param name="transactionVM">新增交易表單資料</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TransactionEditorViewModel transactionVM)
        {
            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdValue))
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(userIdValue);
            if (!ModelState.IsValid)
            {
                SetFormOptions(transactionVM, userId);
                return View("Editor", transactionVM);
            }

            string result = transactionBLL.CreateTransaction(transactionVM, userId);
            if (!string.IsNullOrEmpty(result))
            {
                ModelState.AddModelError("", result);
                SetFormOptions(transactionVM, userId);
                return View("Editor", transactionVM);
            }

            TempData["SuccessMessage"] = "交易紀錄已新增";
            return RedirectToAction("Index");
        }

        /// <summary>
        /// 顯示編輯交易頁面
        /// </summary>
        /// <param name="id">交易 ID</param>
        public IActionResult Edit(int id)
        {
            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdValue))
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(userIdValue);
            TransactionEditorViewModel? transactionVM = transactionBLL.GetTransactionById(id, userId);
            if (transactionVM == null)
            {
                return RedirectToAction("Index");
            }

            SetFormOptions(transactionVM, userId);
            return View("Editor", transactionVM);
        }

        /// <summary>
        /// 處理交易編輯資料
        /// </summary>
        /// <param name="transactionVM">交易編輯資料</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(TransactionEditorViewModel transactionVM)
        {
            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdValue))
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(userIdValue);
            if (!ModelState.IsValid)
            {
                SetFormOptions(transactionVM, userId);
                return View("Editor", transactionVM);
            }

            string result = transactionBLL.UpdateTransaction(transactionVM, userId);
            if (!string.IsNullOrEmpty(result))
            {
                ModelState.AddModelError("", result);
                SetFormOptions(transactionVM, userId);
                return View("Editor", transactionVM);
            }

            TempData["SuccessMessage"] = "交易紀錄已更新";
            return RedirectToAction("Index");
        }

        /// <summary>
        /// 刪除交易紀錄
        /// </summary>
        /// <param name="id">交易 ID</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdValue))
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(userIdValue);
            string result = transactionBLL.DeleteTransaction(id, userId);
            if (!string.IsNullOrEmpty(result))
            {
                TempData["ErrorMessage"] = result;
            }
            else
            {
                TempData["SuccessMessage"] = "交易紀錄已刪除";
            }
            return RedirectToAction("Index");
        }

        /// <summary>
        /// 設定表單可選擇的資產與交易類別
        /// </summary>
        /// <param name="transactionVM">交易表單資料</param>
        /// <param name="userId">使用者 ID</param>
        private void SetFormOptions(TransactionEditorViewModel transactionVM, int userId)
        {
            transactionVM.WalletOptions = walletBLL.GetWalletsByUserId(userId).Select(wallet => new SelectListItem
            {
                Text = wallet.WalletName,
                Value = wallet.WalletId.ToString(),
                Selected = wallet.WalletId == transactionVM.WalletId
            }).ToList();

            var incomeGroup = new SelectListGroup { Name = "收入" };
            var expenseGroup = new SelectListGroup { Name = "支出" };

            transactionVM.CategoryOptions = transactionBLL.GetCategoriesByUserId(userId).Select(category => new SelectListItem
            {
                Text = category.CategoryName,
                Value = category.CategoryId.ToString(),
                Group = category.TransactionType == "Income" ? incomeGroup : expenseGroup,
                Selected = category.CategoryId == transactionVM.CategoryId
            }).ToList();
        }
    }
}