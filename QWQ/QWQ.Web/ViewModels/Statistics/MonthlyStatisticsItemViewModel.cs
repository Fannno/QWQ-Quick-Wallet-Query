namespace QWQ.Web.ViewModels.Statistics
{
    public class MonthlyStatisticsItemViewModel
    {
        /// <summary>
        /// 月份標籤
        /// </summary>
        public string MonthLabel { get; set; } = "";

        /// <summary>
        /// 當月總收入
        /// </summary>
        public decimal TotalIncome { get; set; }

        /// <summary>
        /// 當月總支出
        /// </summary>
        public decimal TotalExpense { get; set; }
    }
}