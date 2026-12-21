namespace QWQ.Web.ViewModels.Statistics
{
    public class StatisticsViewModel
    {
        /// <summary>
        /// 統計開始日期
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// 統計結束日期
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// 總收入
        /// </summary>
        public decimal TotalIncome { get; set; }

        /// <summary>
        /// 總支出
        /// </summary>
        public decimal TotalExpense { get; set; }

        /// <summary>
        /// 收支結餘
        /// </summary>
        public decimal NetAmount { get; set; }

        /// <summary>
        /// 支出率
        /// </summary>
        public decimal? ExpenseRate { get; set; }

        /// <summary>
        /// 結餘率
        /// </summary>
        public decimal? BalanceRate { get; set; }

        /// <summary>
        /// 目前總資產
        /// </summary>
        public decimal TotalAssets { get; set; }

        /// <summary>
        /// 現金資產總額
        /// </summary>
        public decimal CashAssets { get; set; }

        /// <summary>
        /// 銀行資產總額
        /// </summary>
        public decimal BankAssets { get; set; }

        /// <summary>
        /// 電子錢包資產總額
        /// </summary>
        public decimal EWalletAssets { get; set; }

        /// <summary>
        /// 收入分類統計
        /// </summary>
        public List<StatisticsCategoryItemViewModel> IncomeCategories { get; set; } = new List<StatisticsCategoryItemViewModel>();

        /// <summary>
        /// 支出分類統計
        /// </summary>
        public List<StatisticsCategoryItemViewModel> ExpenseCategories { get; set; } = new List<StatisticsCategoryItemViewModel>();

        /// <summary>
        /// 查詢錯誤訊息
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// 每月收支統計
        /// </summary>
        public List<MonthlyStatisticsItemViewModel> MonthlyStatistics { get; set; } = new List<MonthlyStatisticsItemViewModel>();
    }
}