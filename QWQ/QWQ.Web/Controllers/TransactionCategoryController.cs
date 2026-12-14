using QWQ.Web.BLL;
using QWQ.Web.ViewModels.Transaction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace QWQ.Web.Controllers
{
    [Authorize]
    public class TransactionCategoryController : Controller
    {
        private readonly ITransactionBLL transactionBLL;

        public TransactionCategoryController(ITransactionBLL transactionBLL)
        {
            this.transactionBLL = transactionBLL;
        }

        /// <summary>
        /// 顯示目前使用者的交易類別
        /// </summary>
        public IActionResult Overview()
        {
            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdValue))
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(userIdValue);
            var categoryList = transactionBLL.GetAllCategoriesByUserId(userId);
            return View(categoryList);
        }

        /// <summary>
        /// 顯示新增交易類別頁面
        /// </summary>
        public IActionResult Create()
        {
            TransactionCategoryEditorViewModel categoryVM = new TransactionCategoryEditorViewModel();
            return View("Editor", categoryVM);
        }

        /// <summary>
        /// 處理新增交易類別
        /// </summary>
        /// <param name="categoryVM">交易類別表單資料</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TransactionCategoryEditorViewModel categoryVM)
        {
            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdValue))
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(userIdValue);
            if (!ModelState.IsValid)
            {
                return View("Editor", categoryVM);
            }

            string result = transactionBLL.CreateCategory(categoryVM, userId);
            if (!string.IsNullOrEmpty(result))
            {
                ModelState.AddModelError("", result);
                return View("Editor", categoryVM);
            }

            TempData["SuccessMessage"] = "交易類別已新增";
            return RedirectToAction("Overview");
        }

        /// <summary>
        /// 顯示編輯交易類別頁面
        /// </summary>
        /// <param name="id">類別 ID</param>
        public IActionResult Edit(int id)
        {
            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdValue))
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(userIdValue);
            TransactionCategoryEditorViewModel? categoryVM = transactionBLL.GetCategoryById(id, userId);
            if (categoryVM == null)
            {
                TempData["ErrorMessage"] = "找不到交易類別";
                return RedirectToAction("Overview");
            }
            return View("Editor", categoryVM);
        }

        /// <summary>
        /// 處理交易類別編輯
        /// </summary>
        /// <param name="categoryVM">交易類別表單資料</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(TransactionCategoryEditorViewModel categoryVM)
        {
            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdValue))
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(userIdValue);

            if (!ModelState.IsValid)
            {
                return View("Editor", categoryVM);
            }

            string result = transactionBLL.UpdateCategory(categoryVM, userId);
            if (!string.IsNullOrEmpty(result))
            {
                ModelState.AddModelError("", result);
                return View("Editor", categoryVM);
            }

            TempData["SuccessMessage"] = "交易類別已更新";
            return RedirectToAction("Overview");
        }

        /// <summary>
        /// 更新交易類別啟用狀態
        /// </summary>
        /// <param name="id">類別 ID</param>
        /// <param name="isActive">是否啟用</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SetStatus(int id, bool isActive)
        {
            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdValue))
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(userIdValue);
            string result = transactionBLL.SetCategoryStatus(id, userId, isActive);
            if (!string.IsNullOrEmpty(result))
            {
                TempData["ErrorMessage"] = result;
            }
            else
            {
                TempData["SuccessMessage"] = isActive ? "交易類別已啟用" : "交易類別已停用";
            }
            return RedirectToAction("Overview");
        }
    }
}
