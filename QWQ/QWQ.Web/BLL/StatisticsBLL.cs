using QWQ.Web.DAL;
using QWQ.Web.Models;
using QWQ.Web.ViewModels.Statistics;
using QWQ.Web.ViewModels.Transaction;

namespace QWQ.Web.BLL
{
    public class StatisticsBLL : IStatisticsBLL
    {
        private readonly IStatisticsDAL statisticsDAL;
        private readonly IWalletBLL walletBLL;

        public StatisticsBLL(IStatisticsDAL statisticsDAL, IWalletBLL walletBLL)
        {
            this.statisticsDAL = statisticsDAL;
            this.walletBLL = walletBLL;
        }

        /// <summary>
        /// 取得指定日期區間的收支統計
        /// </summary>
        /// <param name="userId">使用者 ID</param>
        /// <param name="startDate">開始日期</param>
        /// <param name="endDate">結束日期</param>
        /// <returns>收支統計資料</returns>
        public StatisticsViewModel GetStatisticsByDateRange(int userId, DateTime startDate, DateTime endDate)
        {
            List<TransactionListItemViewModel> transactionList = statisticsDAL.GetTransactionsByDateRange(userId, startDate, endDate);
            List<TransactionListItemViewModel> incomeList = transactionList.Where(transaction => transaction.TransactionType == "Income").ToList();
            List<TransactionListItemViewModel> expenseList = transactionList.Where(transaction => transaction.TransactionType == "Expense").ToList();

            decimal totalIncome = incomeList.Sum(transaction => transaction.Amount);
            decimal totalExpense = expenseList.Sum(transaction => transaction.Amount);
            decimal netAmount = totalIncome - totalExpense;
            List<Wallet> walletList = walletBLL.GetWalletsByUserId(userId);

            StatisticsViewModel statisticsVM = new StatisticsViewModel
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalIncome = totalIncome,
                TotalExpense = totalExpense,
                NetAmount = netAmount,
                ExpenseRate = totalIncome > 0 ? Math.Round(totalExpense / totalIncome * 100, 2) : null,
                BalanceRate = totalIncome > 0 ? Math.Round(netAmount / totalIncome * 100, 2) : null,
                TotalAssets = walletList.Sum(wallet => wallet.CurrentBalance),
                CashAssets = walletList.Where(wallet => wallet.WalletType == "Cash").Sum(wallet => wallet.CurrentBalance),
                BankAssets = walletList.Where(wallet => wallet.WalletType == "Bank").Sum(wallet => wallet.CurrentBalance),
                EWalletAssets = walletList.Where(wallet => wallet.WalletType == "EWallet").Sum(wallet => wallet.CurrentBalance),
                IncomeCategories = GetCategoryStatistics(incomeList, totalIncome),
                ExpenseCategories = GetCategoryStatistics(expenseList, totalExpense),
                MonthlyStatistics = GetMonthlyStatistics(transactionList, startDate, endDate)
            };

            return statisticsVM;
        }

        /// <summary>
        /// 計算各交易類別的金額、筆數與比例
        /// </summary>
        /// <param name="transactionList">交易紀錄</param>
        /// <param name="totalAmount">該類型交易總金額</param>
        /// <returns>分類統計清單</returns>
        private List<StatisticsCategoryItemViewModel> GetCategoryStatistics(List<TransactionListItemViewModel> transactionList, decimal totalAmount)
        {
            return transactionList
                .GroupBy(transaction => transaction.CategoryName)
                .Select(group => new StatisticsCategoryItemViewModel
                {
                    CategoryName = group.Key,
                    TotalAmount = group.Sum(transaction => transaction.Amount),
                    TransactionCount = group.Count(),
                    Percentage = totalAmount > 0 ? Math.Round(group.Sum(transaction => transaction.Amount) / totalAmount * 100, 2) : 0
                })
                .OrderByDescending(category => category.TotalAmount)
                .ToList();
        }

        /// <summary>
        /// 計算指定日期區間內每個月份的收入與支出
        /// </summary>
        /// <param name="transactionList">交易紀錄</param>
        /// <param name="startDate">開始日期</param>
        /// <param name="endDate">結束日期</param>
        /// <returns>收支統計資料</returns>
        private List<MonthlyStatisticsItemViewModel> GetMonthlyStatistics(List<TransactionListItemViewModel> transactionList, DateTime startDate, DateTime endDate)
        {
            Dictionary<DateTime, List<TransactionListItemViewModel>> monthlyTransactions = transactionList
                .GroupBy(transaction => new DateTime(transaction.TransactionDate.Year, transaction.TransactionDate.Month, 1))
                .ToDictionary(group => group.Key, group => group.ToList());

            List<MonthlyStatisticsItemViewModel> monthlyStatistics = new List<MonthlyStatisticsItemViewModel>();
            DateTime currentMonth = new DateTime(startDate.Year, startDate.Month, 1);
            DateTime endMonth = new DateTime(endDate.Year, endDate.Month, 1);

            while (currentMonth <= endMonth)
            {
                monthlyTransactions.TryGetValue(currentMonth, out List<TransactionListItemViewModel>? monthTransactions);

                monthlyStatistics.Add(new MonthlyStatisticsItemViewModel
                {
                    MonthLabel = currentMonth.ToString("yyyy/MM"),
                    TotalIncome = monthTransactions?.Where(transaction => transaction.TransactionType == "Income").Sum(transaction => transaction.Amount) ?? 0,
                    TotalExpense = monthTransactions?.Where(transaction => transaction.TransactionType == "Expense").Sum(transaction => transaction.Amount) ?? 0
                });

                currentMonth = currentMonth.AddMonths(1);
            }

            return monthlyStatistics;
        }
    }
}