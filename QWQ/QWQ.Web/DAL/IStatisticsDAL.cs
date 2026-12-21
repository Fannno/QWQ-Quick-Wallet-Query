using QWQ.Web.ViewModels.Transaction;

namespace QWQ.Web.DAL
{
    public interface IStatisticsDAL
    {
        /// <summary>
        /// 取得使用者指定日期區間內的交易紀錄
        /// </summary>
        /// <param name="userId">使用者 ID</param>
        /// <param name="startDate">開始日期</param>
        /// <param name="endDate">結束日期</param>
        /// <returns>交易紀錄清單</returns>
        List<TransactionListItemViewModel> GetTransactionsByDateRange(int userId, DateTime startDate, DateTime endDate);
    }
}