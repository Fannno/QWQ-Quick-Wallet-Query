using QWQ.Web.Models;
using QWQ.Web.ViewModels.Transaction;
using Microsoft.Data.SqlClient;
using System.Data;

namespace QWQ.Web.DAL
{
    public class TransactionDAL : ITransactionDAL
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
        /// 取得使用者的交易紀錄
        /// </summary>
        /// <param name="userId">使用者 ID</param>
        /// <returns>交易紀錄清單</returns>
        public List<TransactionListItemViewModel> GetTransactionsByUserId(int userId)
        {
            DataTable dt = new DataTable();
            string sql = @"SELECT
                                T.TransactionId, T.WalletId, W.WalletName, T.TransactionType, T.Title,
                                T.Amount, C.CategoryName, T.TransactionDate, T.Note
                           FROM Transactions T
                           INNER JOIN Wallets W ON T.WalletId = W.WalletId
                           INNER JOIN TransactionCategories C ON T.CategoryId = C.CategoryId
                           WHERE T.UserId = @UserId AND T.IsDeleted = 0
                           ORDER BY T.TransactionDate DESC, T.CreatedAt DESC";

            using (SqlConnection conn = new SqlConnection(this.GetDBConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);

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
                    WalletName = row["WalletName"].ToString(),
                    TransactionType = row["TransactionType"].ToString(),
                    Title = row["Title"].ToString(),
                    Amount = Convert.ToDecimal(row["Amount"]),
                    CategoryName = row["CategoryName"].ToString(),
                    TransactionDate = Convert.ToDateTime(row["TransactionDate"]),
                    Note = row["Note"] == DBNull.Value ? null : row["Note"].ToString()
                };
                transactionList.Add(transaction);
            }
            return transactionList;
        }

        /// <summary>
        /// 取得使用者啟用中的交易類別
        /// </summary>
        /// <param name="userId">使用者 ID</param>
        /// <returns>交易類別清單</returns>
        public List<TransactionCategory> GetCategoriesByUserId(int userId)
        {
            DataTable dt = new DataTable();
            string sql = @"SELECT
                                CategoryId, UserId, CategoryName, TransactionType,
                                IsActive, SortOrder, CreatedAt, UpdatedAt
                           FROM TransactionCategories
                           WHERE UserId = @UserId AND IsActive = 1
                           ORDER BY TransactionType, SortOrder, CategoryId";

            using (SqlConnection conn = new SqlConnection(this.GetDBConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }

            List<TransactionCategory> categoryList = new List<TransactionCategory>();
            foreach (DataRow row in dt.Rows)
            {
                TransactionCategory category = new TransactionCategory
                {
                    CategoryId = Convert.ToInt32(row["CategoryId"]),
                    UserId = Convert.ToInt32(row["UserId"]),
                    CategoryName = row["CategoryName"].ToString(),
                    TransactionType = row["TransactionType"].ToString(),
                    IsActive = Convert.ToBoolean(row["IsActive"]),
                    SortOrder = Convert.ToInt32(row["SortOrder"]),
                    CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
                    UpdatedAt = row["UpdatedAt"] == DBNull.Value ? null : Convert.ToDateTime(row["UpdatedAt"])
                };
                categoryList.Add(category);
            }
            return categoryList;
        }

        /// <summary>
        /// 取得指定交易類別
        /// </summary>
        /// <param name="categoryId">類別 ID</param>
        /// <param name="userId">使用者 ID</param>
        /// <returns>交易類別資料</returns>
        public TransactionCategory? GetCategoryById(int categoryId, int userId)
        {
            DataTable dt = new DataTable();
            string sql = @"SELECT
                                CategoryId, UserId, CategoryName, TransactionType,
                                IsActive, SortOrder, CreatedAt, UpdatedAt
                           FROM TransactionCategories
                           WHERE CategoryId = @CategoryId
                             AND UserId = @UserId
                             AND IsActive = 1";

            using (SqlConnection conn = new SqlConnection(this.GetDBConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }

            if (dt.Rows.Count == 0)
            {
                return null;
            }

            DataRow row = dt.Rows[0];
            TransactionCategory category = new TransactionCategory
            {
                CategoryId = Convert.ToInt32(row["CategoryId"]),
                UserId = Convert.ToInt32(row["UserId"]),
                CategoryName = row["CategoryName"].ToString(),
                TransactionType = row["TransactionType"].ToString(),
                IsActive = Convert.ToBoolean(row["IsActive"]),
                SortOrder = Convert.ToInt32(row["SortOrder"]),
                CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
                UpdatedAt = row["UpdatedAt"] == DBNull.Value ? null : Convert.ToDateTime(row["UpdatedAt"])
            };
            return category;
        }

        /// <summary>
        /// 取得指定交易
        /// </summary>
        /// <param name="transactionId">交易 ID</param>
        /// <param name="userId">使用者 ID</param>
        /// <returns>交易資料</returns>
        public Transaction? GetTransactionById(int transactionId, int userId)
        {
            DataTable dt = new DataTable();
            string sql = @"SELECT
                                TransactionId, UserId, WalletId, CategoryId, TransactionType, Title,
                                Amount, TransactionDate, Note, IsDeleted, CreatedAt, UpdatedAt
                           FROM Transactions
                           WHERE TransactionId = @TransactionId AND UserId = @UserId AND IsDeleted = 0";

            using (SqlConnection conn = new SqlConnection(this.GetDBConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TransactionId", transactionId);
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }

            if (dt.Rows.Count == 0)
            {
                return null;
            }

            DataRow row = dt.Rows[0];
            Transaction transaction = new Transaction
            {
                TransactionId = Convert.ToInt32(row["TransactionId"]),
                UserId = Convert.ToInt32(row["UserId"]),
                WalletId = Convert.ToInt32(row["WalletId"]),
                CategoryId = Convert.ToInt32(row["CategoryId"]),
                TransactionType = row["TransactionType"].ToString(),
                Title = row["Title"].ToString(),
                Amount = Convert.ToDecimal(row["Amount"]),
                TransactionDate = Convert.ToDateTime(row["TransactionDate"]),
                Note = row["Note"] == DBNull.Value ? null : row["Note"].ToString(),
                IsDeleted = Convert.ToBoolean(row["IsDeleted"]),
                CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
                UpdatedAt = row["UpdatedAt"] == DBNull.Value ? null : Convert.ToDateTime(row["UpdatedAt"])
            };
            return transaction;
        }

        /// <summary>
        /// 取得使用者的所有交易類別（包含停用）
        /// </summary>
        /// <param name="userId">使用者 ID</param>
        /// <returns>交易類別清單</returns>
        public List<TransactionCategory> GetAllCategoriesByUserId(int userId)
        {
            DataTable dt = new DataTable();
            string sql = @"SELECT
                                CategoryId, UserId, CategoryName, TransactionType,
                                IsActive, SortOrder, CreatedAt, UpdatedAt
                           FROM TransactionCategories
                           WHERE UserId = @UserId
                           ORDER BY TransactionType, SortOrder, CategoryId";

            using (SqlConnection conn = new SqlConnection(this.GetDBConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }

            List<TransactionCategory> categoryList = new List<TransactionCategory>();
            foreach (DataRow row in dt.Rows)
            {
                TransactionCategory category = new TransactionCategory
                {
                    CategoryId = Convert.ToInt32(row["CategoryId"]),
                    UserId = Convert.ToInt32(row["UserId"]),
                    CategoryName = row["CategoryName"].ToString(),
                    TransactionType = row["TransactionType"].ToString(),
                    IsActive = Convert.ToBoolean(row["IsActive"]),
                    SortOrder = Convert.ToInt32(row["SortOrder"]),
                    CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
                    UpdatedAt = row["UpdatedAt"] == DBNull.Value ? null : Convert.ToDateTime(row["UpdatedAt"])
                };
                categoryList.Add(category);
            }
            return categoryList;
        }

        /// <summary>
        /// 檢查交易類別名稱是否重複
        /// </summary>
        /// <param name="userId">使用者 ID</param>
        /// <param name="categoryName">類別名稱</param>
        /// <param name="transactionType">交易類型</param>
        /// <param name="categoryId">排除的類別 ID</param>
        /// <returns>是否重複</returns>
        public bool IsCategoryNameExists(int userId, string categoryName, string transactionType, int? categoryId = null)
        {
            string sql = @"SELECT COUNT(*)
                           FROM TransactionCategories
                           WHERE UserId = @UserId
                             AND CategoryName = @CategoryName
                             AND TransactionType = @TransactionType
                             AND (@CategoryId IS NULL OR CategoryId <> @CategoryId)";

            using (SqlConnection conn = new SqlConnection(this.GetDBConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@CategoryName", categoryName);
                    cmd.Parameters.AddWithValue("@TransactionType", transactionType);
                    cmd.Parameters.AddWithValue("@CategoryId", (object?)categoryId ?? DBNull.Value);

                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        /// <summary>
        /// 新增交易類別
        /// </summary>
        /// <param name="category">交易類別資料</param>
        /// <returns>是否新增成功</returns>
        public bool CreateCategory(TransactionCategory category)
        {
            string sql = @"INSERT INTO TransactionCategories
                           (
                               UserId, CategoryName, TransactionType, IsActive, SortOrder
                           )
                           VALUES
                           (
                               @UserId, @CategoryName, @TransactionType, 1,
                               ISNULL(
                                   (
                                       SELECT MAX(SortOrder) + 1
                                       FROM TransactionCategories
                                       WHERE UserId = @UserId
                                         AND TransactionType = @TransactionType
                                   ), 0
                               )
                           )";

            using (SqlConnection conn = new SqlConnection(this.GetDBConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", category.UserId);
                    cmd.Parameters.AddWithValue("@CategoryName", category.CategoryName);
                    cmd.Parameters.AddWithValue("@TransactionType", category.TransactionType);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// 更新交易類別名稱
        /// </summary>
        /// <param name="categoryId">類別 ID</param>
        /// <param name="userId">使用者 ID</param>
        /// <param name="categoryName">類別名稱</param>
        /// <returns>是否更新成功</returns>
        public bool UpdateCategoryName(int categoryId, int userId, string categoryName)
        {
            string sql = @"UPDATE TransactionCategories
                           SET CategoryName = @CategoryName,
                               UpdatedAt = GETDATE()
                           WHERE CategoryId = @CategoryId
                             AND UserId = @UserId
                             AND IsActive = 1";

            using (SqlConnection conn = new SqlConnection(this.GetDBConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@CategoryName", categoryName);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// 更新交易類別啟用狀態
        /// </summary>
        /// <param name="categoryId">類別 ID</param>
        /// <param name="userId">使用者 ID</param>
        /// <param name="isActive">是否啟用</param>
        /// <returns>是否更新成功</returns>
        public bool SetCategoryStatus(int categoryId, int userId, bool isActive)
        {
            string sql = @"UPDATE TransactionCategories
                           SET IsActive = @IsActive,
                               UpdatedAt = GETDATE()
                           WHERE CategoryId = @CategoryId
                             AND UserId = @UserId";

            using (SqlConnection conn = new SqlConnection(this.GetDBConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@IsActive", isActive);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// 新增交易
        /// </summary>
        /// <param name="transaction">交易資料</param>
        /// <returns>是否新增成功</returns>
        public bool CreateTransaction(Transaction transaction)
        {
            string sql = @"INSERT INTO Transactions
                           (
                               UserId, WalletId, CategoryId, TransactionType, Title, Amount, TransactionDate, Note
                           )
                           SELECT
                               @UserId, @WalletId, @CategoryId, @TransactionType, @Title, @Amount, @TransactionDate, @Note
                           WHERE EXISTS
                           (
                               SELECT 1 FROM Wallets
                               WHERE WalletId = @WalletId AND UserId = @UserId AND IsActive = 1
                           )
                           AND EXISTS
                           (
                               SELECT 1 FROM TransactionCategories
                               WHERE CategoryId = @CategoryId
                                 AND UserId = @UserId
                                 AND TransactionType = @TransactionType
                                 AND IsActive = 1
                           )";

            using (SqlConnection conn = new SqlConnection(this.GetDBConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", transaction.UserId);
                    cmd.Parameters.AddWithValue("@WalletId", transaction.WalletId);
                    cmd.Parameters.AddWithValue("@CategoryId", transaction.CategoryId);
                    cmd.Parameters.AddWithValue("@TransactionType", transaction.TransactionType);
                    cmd.Parameters.AddWithValue("@Title", transaction.Title);
                    cmd.Parameters.AddWithValue("@Amount", transaction.Amount);
                    cmd.Parameters.AddWithValue("@TransactionDate", transaction.TransactionDate.Date);
                    cmd.Parameters.AddWithValue("@Note", (object?)transaction.Note ?? DBNull.Value);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// 更新交易
        /// </summary>
        /// <param name="transaction">交易資料</param>
        /// <returns>是否更新成功</returns>
        public bool UpdateTransaction(Transaction transaction)
        {
            string sql = @"UPDATE Transactions
                           SET WalletId = @WalletId, CategoryId = @CategoryId,
                               TransactionType = @TransactionType, Title = @Title,
                               Amount = @Amount, TransactionDate = @TransactionDate,
                               Note = @Note, UpdatedAt = GETDATE()
                           WHERE TransactionId = @TransactionId AND UserId = @UserId AND IsDeleted = 0
                             AND EXISTS
                             (
                                 SELECT 1 FROM Wallets
                                 WHERE WalletId = @WalletId AND UserId = @UserId AND IsActive = 1
                             )
                             AND EXISTS
                             (
                                 SELECT 1 FROM TransactionCategories
                                 WHERE CategoryId = @CategoryId
                                   AND UserId = @UserId
                                   AND TransactionType = @TransactionType
                                   AND IsActive = 1
                             )";

            using (SqlConnection conn = new SqlConnection(this.GetDBConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TransactionId", transaction.TransactionId);
                    cmd.Parameters.AddWithValue("@UserId", transaction.UserId);
                    cmd.Parameters.AddWithValue("@WalletId", transaction.WalletId);
                    cmd.Parameters.AddWithValue("@CategoryId", transaction.CategoryId);
                    cmd.Parameters.AddWithValue("@TransactionType", transaction.TransactionType);
                    cmd.Parameters.AddWithValue("@Title", transaction.Title);
                    cmd.Parameters.AddWithValue("@Amount", transaction.Amount);
                    cmd.Parameters.AddWithValue("@TransactionDate", transaction.TransactionDate.Date);
                    cmd.Parameters.AddWithValue("@Note", (object?)transaction.Note ?? DBNull.Value);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// 刪除交易
        /// </summary>
        /// <param name="transactionId">交易 ID</param>
        /// <param name="userId">使用者 ID</param>
        /// <returns>是否刪除成功</returns>
        public bool DeleteTransaction(int transactionId, int userId)
        {
            string sql = @"UPDATE Transactions
                           SET IsDeleted = 1, UpdatedAt = GETDATE()
                           WHERE TransactionId = @TransactionId AND UserId = @UserId AND IsDeleted = 0";

            using (SqlConnection conn = new SqlConnection(this.GetDBConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TransactionId", transactionId);
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}