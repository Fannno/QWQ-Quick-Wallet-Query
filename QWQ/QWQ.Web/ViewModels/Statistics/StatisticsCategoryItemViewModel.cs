namespace QWQ.Web.ViewModels.Statistics
{
    public class StatisticsCategoryItemViewModel
    {
        /// <summary>
        /// 分類名稱
        /// </summary>
        public string CategoryName { get; set; } = "";

        /// <summary>
        /// 分類總金額
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// 交易筆數
        /// </summary>
        public int TransactionCount { get; set; }

        /// <summary>
        /// 占該類型總金額的比例
        /// </summary>
        public decimal Percentage { get; set; }
    }
}