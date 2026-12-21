using QWQ.Web.ViewModels.Statistics;

namespace QWQ.Web.BLL
{
    public interface IStatisticsBLL
    {
        /// <summary>
        /// 取得指定日期區間的收支統計
        /// </summary>
        /// <param name="userId">使用者 ID</param>
        /// <param name="startDate">開始日期</param>
        /// <param name="endDate">結束日期</param>
        /// <returns>收支統計資料</returns>
        StatisticsViewModel GetStatisticsByDateRange(int userId, DateTime startDate, DateTime endDate);
    }
}