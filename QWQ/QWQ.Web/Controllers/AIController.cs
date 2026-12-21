using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QWQ.Web.BLL;
using QWQ.Web.DAL;
using QWQ.Web.Services;
using QWQ.Web.ViewModels.AI;
using QWQ.Web.ViewModels.Transaction;
using System.Globalization;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace QWQ.Web.Controllers
{
    [Authorize]
    public class AIController : Controller
    {
        private readonly ITransactionBLL transactionBLL;
        private readonly IWalletBLL walletBLL;
        private readonly IStatisticsBLL statisticsBLL;
        private readonly IGroqAIService groqAIService;
        private readonly IAIChatDAL aiChatDAL;

        public AIController(ITransactionBLL transactionBLL, IWalletBLL walletBLL, IStatisticsBLL statisticsBLL, IGroqAIService groqAIService, IAIChatDAL aiChatDAL)
        {
            this.transactionBLL = transactionBLL;
            this.walletBLL = walletBLL;
            this.statisticsBLL = statisticsBLL;
            this.groqAIService = groqAIService;
            this.aiChatDAL = aiChatDAL;
        }

        /// <summary>
        /// 顯示 AI 問答頁面
        /// </summary>
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// 取得使用者的聊天紀錄
        /// </summary>
        [HttpGet]
        public IActionResult GetHistory()
        {
            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int userId))
            {
                return Unauthorized(new { success = false, error = "登入狀態已失效，請重新登入。" });
            }

            try
            {
                var messages = aiChatDAL.GetMessagesByUserId(userId);
                return Json(new { success = true, messages });
            }
            catch (Exception)
            {
                return StatusCode(500, new { success = false, error = "無法載入聊天紀錄。" });
            }
        }

        /// <summary>
        /// 搜尋使用者的聊天紀錄
        /// </summary>
        [HttpGet]
        public IActionResult SearchHistory(string? keyword, DateTime? startDate, DateTime? endDate)
        {
            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int userId))
            {
                return Unauthorized(new { success = false, error = "登入狀態已失效，請重新登入。" });
            }

            if (startDate.HasValue && endDate.HasValue && startDate.Value.Date > endDate.Value.Date)
            {
                return BadRequest(new { success = false, error = "開始日期不能晚於結束日期。" });
            }

            try
            {
                var messages = aiChatDAL.SearchMessages(
                    userId,
                    string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim(),
                    startDate,
                    endDate
                );

                return Json(new { success = true, messages });
            }
            catch (Exception)
            {
                return StatusCode(500, new { success = false, error = "搜尋聊天紀錄失敗，請稍後再試。" });
            }
        }

        /// <summary>
        /// AI 新增交易
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateTransactionByAI(TransactionEditorViewModel model)
        {
            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int userId))
                return Unauthorized(new { success = false, error = "登入狀態已失效，請重新登入。" });

            if (!ModelState.IsValid)
                return BadRequest(new { success = false, error = "交易資料不完整或格式錯誤。" });

            string result = transactionBLL.CreateTransaction(model, userId);

            if (!string.IsNullOrEmpty(result))
                return BadRequest(new { success = false, error = result });

            string typeText = model.TransactionType == "Income" ? "收入" : "支出";

            string successMessage = $"已成功新增{typeText}：「{model.Title}」，金額 NT${model.Amount:N0}，日期：{model.TransactionDate:yyyy-MM-dd}。";

            // 儲存記帳成功訊息
            aiChatDAL.CreateMessage(userId, "Assistant", successMessage);

            return Json(new
            {
                success = true,
                message = successMessage
            });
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
                aiChatDAL.CreateMessage(userId, "User", model.Question.Trim());

                // 先判斷使用者是否想新增交易
                string transactionJson = await groqAIService.ExtractTransactionAsync(
                    model.Question.Trim(), cancellationToken);

                using (JsonDocument transactionDocument = JsonDocument.Parse(transactionJson))
                {
                    JsonElement root = transactionDocument.RootElement;

                    bool isTransaction = root.TryGetProperty("isTransaction", out JsonElement intentElement)
                        && intentElement.ValueKind == JsonValueKind.True;

                    if (isTransaction)
                    {
                        string? transactionType = root.TryGetProperty("transactionType", out JsonElement typeElement)
                            && typeElement.ValueKind == JsonValueKind.String
                            ? typeElement.GetString()
                            : null;

                        string? title = root.TryGetProperty("title", out JsonElement titleElement)
                            && titleElement.ValueKind == JsonValueKind.String
                            ? titleElement.GetString()
                            : null;

                        decimal? amount = null;
                        if (root.TryGetProperty("amount", out JsonElement amountElement))
                        {
                            if (amountElement.ValueKind == JsonValueKind.Number &&
                                amountElement.TryGetDecimal(out decimal parsedAmount))
                            {
                                amount = parsedAmount;
                            }
                            else if (amountElement.ValueKind == JsonValueKind.String &&
                                     decimal.TryParse(amountElement.GetString(), out decimal stringAmount))
                            {
                                amount = stringAmount;
                            }
                        }

                        DateTime? transactionDate = null;
                        if (root.TryGetProperty("transactionDate", out JsonElement dateElement) &&
                            dateElement.ValueKind == JsonValueKind.String &&
                            DateTime.TryParse(dateElement.GetString(), out DateTime parsedDate))
                        {
                            transactionDate = parsedDate.Date;
                        }

                        string? note = root.TryGetProperty("note", out JsonElement noteElement) &&
                                       noteElement.ValueKind == JsonValueKind.String
                            ? noteElement.GetString()
                            : null;

                        // 必要資料不足時，先請使用者補充
                        if ((transactionType != "Income" && transactionType != "Expense") ||
                            string.IsNullOrWhiteSpace(title) ||
                            !amount.HasValue ||
                            amount.Value <= 0 ||
                            !transactionDate.HasValue)
                        {
                            string missingAnswer = "我可以幫你新增這筆交易，但目前還缺少必要資料。請補充交易類型、名稱、金額及日期。";

                            aiChatDAL.CreateMessage(userId, "Assistant", missingAnswer);

                            return Json(new
                            {
                                success = true,
                                answer = missingAnswer,
                                pendingTransaction = (object?)null
                            });
                        }

                        var availableWallets = walletBLL.GetWalletsByUserId(userId)
                            .Where(w => w.IsActive)
                            .Select(w => new
                            {
                                walletId = w.WalletId,
                                walletName = w.WalletName,
                                walletType = GetWalletTypeName(w.WalletType)
                            })
                            .ToList();

                        var availableCategories = transactionBLL.GetCategoriesByUserId(userId)
                            .Where(c => c.IsActive && c.TransactionType == transactionType)
                            .Select(c => new
                            {
                                categoryId = c.CategoryId,
                                categoryName = c.CategoryName
                            })
                            .ToList();

                        if (availableWallets.Count == 0 || availableCategories.Count == 0)
                        {
                            string unavailableAnswer = "目前找不到可用的資產或交易類別，請先到記帳系統確認設定。";

                            aiChatDAL.CreateMessage(userId, "Assistant", unavailableAnswer);

                            return Json(new
                            {
                                success = true,
                                answer = unavailableAnswer,
                                pendingTransaction = (object?)null
                            });
                        }

                        string confirmAnswer = "我整理了這筆交易，請確認資料及選擇資產與交易類別後再記帳。";

                        aiChatDAL.CreateMessage(userId, "Assistant", confirmAnswer);

                        return Json(new
                        {
                            success = true,
                            answer = confirmAnswer,
                            pendingTransaction = new
                            {
                                transactionType,
                                title,
                                amount,
                                transactionDate = transactionDate.Value.ToString("yyyy-MM-dd"),
                                note,
                                wallets = availableWallets,
                                categories = availableCategories
                            }
                        });
                    }
                }

                DateTime today = DateTime.Today;
                DateTime startDate = GetStartDate(model.Question, today);
                DateTime endDate = today;

                var transactions = transactionBLL.GetTransactionsByUserId(userId);
                var wallets = walletBLL.GetWalletsByUserId(userId);

                var statistics = statisticsBLL.GetStatisticsByDateRange(
                    userId, startDate, endDate);

                DateTime previousEndDate = startDate.AddDays(-1);
                DateTime previousStartDate = previousEndDate.AddDays(
                    (endDate - startDate).Days * -1);

                var previousStatistics = statisticsBLL.GetStatisticsByDateRange(
                    userId, previousStartDate, previousEndDate);

                var trendStartDate = new DateTime(today.Year, today.Month, 1).AddMonths(-5);
                var trendStatistics = statisticsBLL.GetStatisticsByDateRange(
                    userId, trendStartDate, today);

                StringBuilder context = new StringBuilder();

                context.AppendLine("【目前資產餘額】");
                foreach (var wallet in wallets)
                {
                    context.AppendLine(
                        $"{wallet.WalletName}（{GetWalletTypeName(wallet.WalletType)}）：NT$ {wallet.CurrentBalance:N0}");
                }

                context.AppendLine(
                    $"目前總資產：NT$ {wallets.Sum(wallet => wallet.CurrentBalance):N0}");

                context.AppendLine();
                context.AppendLine($"【指定期間收支統計：{startDate:yyyy/MM/dd}～{endDate:yyyy/MM/dd}】");
                context.AppendLine($"總收入：NT$ {statistics.TotalIncome:N0}");
                context.AppendLine($"總支出：NT$ {statistics.TotalExpense:N0}");
                context.AppendLine($"收支結餘：NT$ {statistics.NetAmount:N0}");
                context.AppendLine($"支出率：{statistics.ExpenseRate?.ToString("N2") ?? "無法計算"}%");
                context.AppendLine($"結餘率：{statistics.BalanceRate?.ToString("N2") ?? "無法計算"}%");

                context.AppendLine();
                context.AppendLine($"【前一期間比較：{previousStartDate:yyyy/MM/dd}～{previousEndDate:yyyy/MM/dd}】");
                context.AppendLine($"前期收入：NT$ {previousStatistics.TotalIncome:N0}");
                context.AppendLine($"前期支出：NT$ {previousStatistics.TotalExpense:N0}");
                context.AppendLine($"收入差異：NT$ {statistics.TotalIncome - previousStatistics.TotalIncome:N0}");
                context.AppendLine($"支出差異：NT$ {statistics.TotalExpense - previousStatistics.TotalExpense:N0}");

                context.AppendLine();
                context.AppendLine("【指定期間支出分類】");
                if (statistics.ExpenseCategories.Count == 0)
                    context.AppendLine("目前沒有支出紀錄。");
                else
                {
                    foreach (var category in statistics.ExpenseCategories)
                    {
                        context.AppendLine(
                            $"{category.CategoryName}：NT$ {category.TotalAmount:N0}，" +
                            $"{category.Percentage:N2}%，共 {category.TransactionCount} 筆");
                    }
                }

                context.AppendLine();
                context.AppendLine("【指定期間收入分類】");
                foreach (var category in statistics.IncomeCategories)
                {
                    context.AppendLine(
                        $"{category.CategoryName}：NT$ {category.TotalAmount:N0}，" +
                        $"{category.Percentage:N2}%，共 {category.TransactionCount} 筆");
                }

                context.AppendLine();
                context.AppendLine("【近六個月收支趨勢】");
                foreach (var month in trendStatistics.MonthlyStatistics)
                {
                    context.AppendLine(
                        $"{month.MonthLabel}：收入 NT$ {month.TotalIncome:N0}，" +
                        $"支出 NT$ {month.TotalExpense:N0}，" +
                        $"結餘 NT$ {month.TotalIncome - month.TotalExpense:N0}");
                }

                context.AppendLine();
                context.AppendLine("【全部歷史交易的消費分類】");
                var allExpense = transactions
                    .Where(t => t.TransactionType == "Expense")
                    .GroupBy(t => t.CategoryName)
                    .Select(g => new
                    {
                        Category = g.Key,
                        Amount = g.Sum(t => t.Amount),
                        Count = g.Count()
                    })
                    .OrderByDescending(g => g.Amount);

                foreach (var category in allExpense)
                {
                    context.AppendLine(
                        $"{category.Category}：NT$ {category.Amount:N0}，共 {category.Count} 筆");
                }

                context.AppendLine();
                context.AppendLine("【指定期間交易明細】");

                var periodTransactions = transactions
                    .Where(t => t.TransactionDate.Date >= startDate.Date &&
                                t.TransactionDate.Date <= endDate.Date)
                    .OrderByDescending(t => t.TransactionDate)
                    .ToList();

                foreach (var transaction in periodTransactions.Take(100))
                {
                    string type = transaction.TransactionType == "Income" ? "收入" : "支出";

                    context.AppendLine(
                        $"{transaction.TransactionDate:yyyy/MM/dd}｜{type}｜" +
                        $"{transaction.CategoryName}｜{transaction.Title}｜" +
                        $"NT$ {transaction.Amount:N0}｜{transaction.WalletName}");
                }

                if (periodTransactions.Count > 100)
                    context.AppendLine("僅提供最近 100 筆明細，統計數字仍以完整資料計算。");

                AddBudgetContext(context, model.Question, statistics.TotalExpense);

                string answer = await groqAIService.AskAsync(model.Question.Trim(), context.ToString(), cancellationToken);

                // 儲存 AI 回覆
                aiChatDAL.CreateMessage(userId, "Assistant", answer);

                return Json(new { success = true, answer });
            }
            catch (HttpRequestException)
            {
                return StatusCode(503, new
                {
                    success = false,
                    error = "目前無法連線至 AI 服務，請稍後再試。"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    success = false,
                    error = "AI 暫時無法回答，請稍後再試。"
                });
            }
        }

        private DateTime GetStartDate(string question, DateTime today)
        {
            Match daysMatch = Regex.Match(question, @"最近\s*(\d+)\s*天");
            if (daysMatch.Success &&
                int.TryParse(daysMatch.Groups[1].Value, out int days))
            {
                days = Math.Clamp(days, 1, 3650);
                return today.AddDays(-days + 1);
            }

            if (question.Contains("上個月") || question.Contains("上月"))
            {
                return new DateTime(today.Year, today.Month, 1).AddMonths(-1);
            }

            if (question.Contains("今年"))
                return new DateTime(today.Year, 1, 1);

            if (question.Contains("去年"))
                return new DateTime(today.Year - 1, 1, 1);

            Match monthMatch = Regex.Match(question, @"(\d{4})\s*[年/-]\s*(\d{1,2})\s*月?");
            if (monthMatch.Success &&
                int.TryParse(monthMatch.Groups[1].Value, out int year) &&
                int.TryParse(monthMatch.Groups[2].Value, out int month) &&
                month >= 1 && month <= 12)
            {
                return new DateTime(year, month, 1);
            }

            Match dateMatch = Regex.Match(
                question,
                @"(\d{4})[/-](\d{1,2})[/-](\d{1,2})");

            if (dateMatch.Success &&
                int.TryParse(dateMatch.Groups[1].Value, out int dateYear) &&
                int.TryParse(dateMatch.Groups[2].Value, out int dateMonth) &&
                int.TryParse(dateMatch.Groups[3].Value, out int dateDay))
            {
                try
                {
                    return new DateTime(dateYear, dateMonth, dateDay);
                }
                catch
                {
                    // 日期格式不正確時，使用預設期間。
                }
            }

            if (question.Contains("全部") || question.Contains("所有") ||
                question.Contains("歷史") || question.Contains("累積"))
            {
                return new DateTime(2000, 1, 1);
            }

            if (question.Contains("本月") || question.Contains("這個月"))
                return new DateTime(today.Year, today.Month, 1);

            return new DateTime(today.Year, today.Month, 1);
        }

        private void AddBudgetContext(
            StringBuilder context,
            string question,
            decimal totalExpense)
        {
            if (!question.Contains("預算"))
                return;

            Match budgetMatch = Regex.Match(
                question,
                @"預算(?:是|為|設定為|設定|抓)?\s*(?:NT\$|NT|新台幣|\$)?\s*([\d,]+)");

            context.AppendLine();
            context.AppendLine("【預算分析】");

            if (!budgetMatch.Success ||
                !decimal.TryParse(
                    budgetMatch.Groups[1].Value.Replace(",", ""),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out decimal budget))
            {
                context.AppendLine("使用者尚未提供明確預算金額，請先詢問預算金額。");
                return;
            }

            decimal remaining = budget - totalExpense;
            decimal usageRate = budget > 0 ? totalExpense / budget * 100 : 0;

            context.AppendLine($"使用者提供的預算：NT$ {budget:N0}");
            context.AppendLine($"目前期間支出：NT$ {totalExpense:N0}");
            context.AppendLine($"預算剩餘：NT$ {remaining:N0}");
            context.AppendLine($"預算使用率：{usageRate:N2}%");
        }

        private string GetWalletTypeName(string walletType)
        {
            return walletType switch
            {
                "Cash" => "現金",
                "Bank" => "銀行",
                "EWallet" => "電子錢包",
                _ => walletType
            };
        }
    }
}