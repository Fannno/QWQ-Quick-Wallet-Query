using QWQ.Web.DAL;
using QWQ.Web.ViewModels.Statistics;
using QWQ.Web.ViewModels.Transaction;

namespace QWQ.Web.BLL
{
    public class StatisticsBLL : IStatisticsBLL
    {
        private readonly IStatisticsDAL statisticsDAL;

        public StatisticsBLL(IStatisticsDAL statisticsDAL)
        {
            this.statisticsDAL = statisticsDAL;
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
            List<TransactionListItemViewModel> transactionList =
                statisticsDAL.GetTransactionsByDateRange(userId, startDate, endDate);

            List<TransactionListItemViewModel> incomeList = transactionList
                .Where(transaction => transaction.TransactionType == "Income")
                .ToList();

            List<TransactionListItemViewModel> expenseList = transactionList
                .Where(transaction => transaction.TransactionType == "Expense")
                .ToList();

            decimal totalIncome = incomeList.Sum(transaction => transaction.Amount);
            decimal totalExpense = expenseList.Sum(transaction => transaction.Amount);

            StatisticsViewModel statisticsVM = new StatisticsViewModel
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalIncome = totalIncome,
                TotalExpense = totalExpense,
                NetAmount = totalIncome - totalExpense,
                IncomeCategories = GetCategoryStatistics(incomeList, totalIncome),
                ExpenseCategories = GetCategoryStatistics(expenseList, totalExpense)
            };

            return statisticsVM;
        }

        /// <summary>
        /// 計算各交易類別的金額、筆數與比例
        /// </summary>
        /// <param name="transactionList">交易紀錄</param>
        /// <param name="totalAmount">該類型交易總金額</param>
        /// <returns>分類統計清單</returns>
        private List<StatisticsCategoryItemViewModel> GetCategoryStatistics(
            List<TransactionListItemViewModel> transactionList,
            decimal totalAmount)
        {
            return transactionList
                .GroupBy(transaction => transaction.CategoryName)
                .Select(group => new StatisticsCategoryItemViewModel
                {
                    CategoryName = group.Key,
                    TotalAmount = group.Sum(transaction => transaction.Amount),
                    TransactionCount = group.Count(),
                    Percentage = totalAmount > 0
                        ? Math.Round(group.Sum(transaction => transaction.Amount) / totalAmount * 100, 2)
                        : 0
                })
                .OrderByDescending(category => category.TotalAmount)
                .ToList();
        }
    }
}