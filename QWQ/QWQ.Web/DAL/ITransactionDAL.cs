using QWQ.Web.Models;
using QWQ.Web.ViewModels.Transaction;

namespace QWQ.Web.DAL
{
    public interface ITransactionDAL
    {
        /// <summary>
        /// 取得使用者的交易紀錄
        /// </summary>
        /// <param name="userId">使用者 ID</param>
        /// <returns>交易紀錄清單</returns>
        List<TransactionListItemViewModel> GetTransactionsByUserId(int userId);

        /// <summary>
        /// 取得使用者啟用中的交易類別
        /// </summary>
        /// <param name="userId">使用者 ID</param>
        /// <returns>交易類別清單</returns>
        List<TransactionCategory> GetCategoriesByUserId(int userId);

        /// <summary>
        /// 取得指定交易類別
        /// </summary>
        /// <param name="categoryId">類別 ID</param>
        /// <param name="userId">使用者 ID</param>
        /// <returns>交易類別資料</returns>
        TransactionCategory? GetCategoryById(int categoryId, int userId);

        /// <summary>
        /// 取得指定交易
        /// </summary>
        /// <param name="transactionId">交易 ID</param>
        /// <param name="userId">使用者 ID</param>
        /// <returns>交易資料</returns>
        Transaction? GetTransactionById(int transactionId, int userId);

        /// <summary>
        /// 新增交易
        /// </summary>
        /// <param name="transaction">交易資料</param>
        /// <returns>是否新增成功</returns>
        bool CreateTransaction(Transaction transaction);

        /// <summary>
        /// 更新交易
        /// </summary>
        /// <param name="transaction">交易資料</param>
        /// <returns>是否更新成功</returns>
        bool UpdateTransaction(Transaction transaction);

        /// <summary>
        /// 取得使用者的所有交易類別（包含停用）
        /// </summary>
        /// <param name="userId">使用者 ID</param>
        /// <returns>交易類別清單</returns>
        List<TransactionCategory> GetAllCategoriesByUserId(int userId);

        /// <summary>
        /// 檢查交易類別名稱是否重複
        /// </summary>
        /// <param name="userId">使用者 ID</param>
        /// <param name="categoryName">類別名稱</param>
        /// <param name="transactionType">交易類型</param>
        /// <param name="categoryId">排除的類別 ID</param>
        /// <returns>是否重複</returns>
        bool IsCategoryNameExists(int userId, string categoryName, string transactionType, int? categoryId = null);

        /// <summary>
        /// 新增交易類別
        /// </summary>
        /// <param name="category">交易類別資料</param>
        /// <returns>是否新增成功</returns>
        bool CreateCategory(TransactionCategory category);

        /// <summary>
        /// 更新交易類別名稱
        /// </summary>
        /// <param name="categoryId">類別 ID</param>
        /// <param name="userId">使用者 ID</param>
        /// <param name="categoryName">類別名稱</param>
        /// <returns>是否更新成功</returns>
        bool UpdateCategoryName(int categoryId, int userId, string categoryName);

        /// <summary>
        /// 更新交易類別啟用狀態
        /// </summary>
        /// <param name="categoryId">類別 ID</param>
        /// <param name="userId">使用者 ID</param>
        /// <param name="isActive">是否啟用</param>
        /// <returns>是否更新成功</returns>
        bool SetCategoryStatus(int categoryId, int userId, bool isActive);

        /// <summary>
        /// 刪除交易
        /// </summary>
        /// <param name="transactionId">交易 ID</param>
        /// <param name="userId">使用者 ID</param>
        /// <returns>是否刪除成功</returns>
        bool DeleteTransaction(int transactionId, int userId);
    }
}