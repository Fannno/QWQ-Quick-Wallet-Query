using QWQ.Web.ViewModels.Transaction;
using Microsoft.Data.SqlClient;
using System.Data;

namespace QWQ.Web.DAL
{
    public class StatisticsDAL : IStatisticsDAL
    {
        /// <summary>
        /// 取得資料庫連線字串
        /// </summary>
        /// <returns>資料庫連線字串</returns>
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
        /// 取得使用者指定日期區間內的交易紀錄
        /// </summary>
        /// <param name="userId">使用者 ID</param>
        /// <param name="startDate">開始日期</param>
        /// <param name="endDate">結束日期</param>
        /// <returns>交易紀錄清單</returns>
        public List<TransactionListItemViewModel> GetTransactionsByDateRange(int userId, DateTime startDate, DateTime endDate)
        {
            DataTable dt = new DataTable();
            string sql = @"SELECT
                                T.TransactionId, T.WalletId, W.WalletName, T.TransactionType, T.Title,
                                T.Amount, C.CategoryName, T.TransactionDate, T.Note
                           FROM Transactions T
                           INNER JOIN Wallets W ON T.WalletId = W.WalletId
                           INNER JOIN TransactionCategories C ON T.CategoryId = C.CategoryId
                           WHERE T.UserId = @UserId
                             AND T.IsDeleted = 0
                             AND T.TransactionDate >= @StartDate
                             AND T.TransactionDate <= @EndDate
                           ORDER BY T.TransactionDate DESC, T.CreatedAt DESC";

            using (SqlConnection conn = new SqlConnection(this.GetDBConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    cmd.Parameters.Add("@StartDate", SqlDbType.Date).Value = startDate.Date;
                    cmd.Parameters.Add("@EndDate", SqlDbType.Date).Value = endDate.Date;

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }

            List<TransactionListItemViewModel> transactionList = new List<TransactionListItemViewModel>();
            foreach (DataRow row in dt.Rows)
            {
                TransactionListItemViewModel transaction = new TransactionListItemViewModel
                {
                    TransactionId = Convert.ToInt32(row["TransactionId"]),
                    WalletId = Convert.ToInt32(row["WalletId"]),
                    WalletName = row["WalletName"].ToString() ?? "",
                    TransactionType = row["TransactionType"].ToString() ?? "",
                    Title = row["Title"].ToString() ?? "",
                    Amount = Convert.ToDecimal(row["Amount"]),
                    CategoryName = row["CategoryName"].ToString() ?? "",
                    TransactionDate = Convert.ToDateTime(row["TransactionDate"]),
                    Note = row["Note"] == DBNull.Value ? null : row["Note"].ToString()
                };
                transactionList.Add(transaction);
            }
            return transactionList;
        }
    }
}