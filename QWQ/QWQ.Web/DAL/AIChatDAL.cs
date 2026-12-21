using Microsoft.Data.SqlClient;
using QWQ.Web.Models;
using System.Data;

namespace QWQ.Web.DAL
{
    public class AIChatDAL : IAIChatDAL
    {
        /// <summary>
        /// 取得資料庫連線字串
        /// </summary>
        private string GetDBConnectionString()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true)
                .Build();

            return config.GetConnectionString("DBConn");
        }

        /// <summary>
        /// 新增聊天訊息
        /// </summary>
        public AIChatMessage? CreateMessage(int userId, string role, string content)
        {
            if (role != "User" && role != "Assistant")
            {
                throw new ArgumentException("訊息角色不正確。");
            }

            string sql = @"INSERT INTO AIChatMessages
                           (UserId, Role, Content)
                           OUTPUT INSERTED.MessageId, INSERTED.UserId, INSERTED.Role, INSERTED.Content, INSERTED.CreatedAt
                           VALUES (@UserId, @Role, @Content)";

            using (SqlConnection conn = new SqlConnection(this.GetDBConnectionString()))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@Role", role);
                    cmd.Parameters.Add("@Content", SqlDbType.NVarChar, -1).Value = content;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            return null;
                        }

                        return MapMessage(reader);
                    }
                }
            }
        }

        /// <summary>
        /// 取得使用者的所有聊天紀錄
        /// </summary>
        public List<AIChatMessage> GetMessagesByUserId(int userId)
        {
            string sql = @"SELECT MessageId, UserId, Role, Content, CreatedAt
                           FROM AIChatMessages
                           WHERE UserId = @UserId
                           ORDER BY CreatedAt ASC, MessageId ASC";

            return ExecuteQuery(sql, userId, null, null, null);
        }

        /// <summary>
        /// 搜尋使用者的聊天紀錄
        /// </summary>
        public List<AIChatMessage> SearchMessages(int userId, string? keyword, DateTime? startDate, DateTime? endDate)
        {
            string sql = @"SELECT MessageId, UserId, Role, Content, CreatedAt
                           FROM AIChatMessages
                           WHERE UserId = @UserId
                             AND (@Keyword IS NULL OR Content LIKE '%' + @Keyword + '%')
                             AND (@StartDate IS NULL OR CreatedAt >= @StartDate)
                             AND (@EndDate IS NULL OR CreatedAt < DATEADD(DAY, 1, @EndDate))
                           ORDER BY CreatedAt ASC, MessageId ASC";

            return ExecuteQuery(sql, userId, keyword, startDate, endDate);
        }

        /// <summary>
        /// 執行聊天紀錄查詢
        /// </summary>
        private List<AIChatMessage> ExecuteQuery(string sql, int userId, string? keyword, DateTime? startDate, DateTime? endDate)
        {
            List<AIChatMessage> messages = new List<AIChatMessage>();

            using (SqlConnection conn = new SqlConnection(this.GetDBConnectionString()))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@Keyword", string.IsNullOrWhiteSpace(keyword) ? DBNull.Value : keyword.Trim());
                    cmd.Parameters.AddWithValue("@StartDate", (object?)startDate?.Date ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@EndDate", (object?)endDate?.Date ?? DBNull.Value);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            messages.Add(MapMessage(reader));
                        }
                    }
                }
            }

            return messages;
        }

        /// <summary>
        /// 將資料庫資料轉換成聊天訊息 Model
        /// </summary>
        private AIChatMessage MapMessage(SqlDataReader reader)
        {
            return new AIChatMessage
            {
                MessageId = Convert.ToInt32(reader["MessageId"]),
                UserId = Convert.ToInt32(reader["UserId"]),
                Role = reader["Role"].ToString() ?? string.Empty,
                Content = reader["Content"].ToString() ?? string.Empty,
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
            };
        }
    }
}