using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QWQ.Web.BLL;
using QWQ.Web.Services;
using QWQ.Web.ViewModels.AI;
using System.Security.Claims;

namespace QWQ.Web.Controllers
{
    [Authorize]
    public class AIController : Controller
    {
        private readonly ITransactionBLL transactionBLL;
        private readonly IWalletBLL walletBLL;
        private readonly IGroqAIService groqAIService;

        public AIController(
            ITransactionBLL transactionBLL,
            IWalletBLL walletBLL,
            IGroqAIService groqAIService)
        {
            this.transactionBLL = transactionBLL;
            this.walletBLL = walletBLL;
            this.groqAIService = groqAIService;
        }

        /// <summary>
        /// 顯示 AI 問答頁面
        /// </summary>
        public IActionResult Index()
        {
            return View(new AIChatViewModel());
        }

        /// <summary>
        /// 處理 AI 問答
        /// </summary>
        /// <param name="model">使用者問題</param>

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ask(AIChatViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, error = "請輸入問題，且不可超過 500 個字。" });

            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdValue, out int userId))
                return Unauthorized(new { success = false, error = "登入狀態已失效，請重新登入。" });

            try
            {
                var transactions = transactionBLL.GetTransactionsByUserId(userId);
                var wallets = walletBLL.GetWalletsByUserId(userId);

                string context = "使用者的資金帳戶：\n" +
                    string.Join("\n", wallets.Select(w =>
                        $"{w.WalletName}（初始金額：NT${w.InitialBalance:N0}）"));

                context += "\n\n使用者最近的收支紀錄：\n";

                var recentTransactions = transactions
                    .OrderByDescending(t => t.TransactionDate)
                    .Take(50)
                    .ToList();

                if (recentTransactions.Count == 0)
                    context += "目前沒有任何收支紀錄。";
                else
                    context += string.Join("\n", recentTransactions.Select(t =>
                        $"{t.TransactionDate:yyyy/MM/dd}｜{(t.TransactionType == "Income" ? "收入" : "支出")}｜" +
                        $"{t.CategoryName}｜{t.Title}｜NT${t.Amount:N0}"));

                string answer = await groqAIService.AskAsync(
                    model.Question.Trim(), context, cancellationToken);

                return Json(new { success = true, answer });
            }
            catch (HttpRequestException)
            {
                return StatusCode(503, new { success = false, error = "目前無法連線至 AI 服務，請稍後再試。" });
            }
            catch (Exception)
            {
                return StatusCode(500, new { success = false, error = "AI 暫時無法回答，請稍後再試。" });
            }
        }
    }
}