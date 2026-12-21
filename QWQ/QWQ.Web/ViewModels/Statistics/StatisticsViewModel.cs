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
    }
}