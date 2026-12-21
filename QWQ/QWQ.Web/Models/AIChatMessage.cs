namespace QWQ.Web.Models
{
    public class AIChatMessage
    {
        /// <summary>
        /// 訊息編號
        /// </summary>
        public int MessageId { get; set; }

        /// <summary>
        /// 所屬使用者 ID
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// 訊息角色（User / Assistant）
        /// </summary>
        public string Role { get; set; } = string.Empty;

        /// <summary>
        /// 訊息內容
        /// </summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// 訊息建立時間
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}