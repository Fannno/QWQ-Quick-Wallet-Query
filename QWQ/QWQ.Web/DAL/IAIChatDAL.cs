using QWQ.Web.Models;

namespace QWQ.Web.DAL
{
    public interface IAIChatDAL
    {
        /// <summary>
        /// 新增聊天訊息
        /// </summary>
        AIChatMessage? CreateMessage(int userId, string role, string content);

        /// <summary>
        /// 取得使用者的所有聊天紀錄
        /// </summary>
        List<AIChatMessage> GetMessagesByUserId(int userId);

        /// <summary>
        /// 搜尋使用者的聊天紀錄
        /// </summary>
        List<AIChatMessage> SearchMessages(int userId, string? keyword, DateTime? startDate, DateTime? endDate);
    }
}