using QWQ.Web.ViewModels.Transaction;
using QWQ.Web.Models;

namespace QWQ.Web.BLL
{
    public interface ITransactionBLL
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
        /// 取得指定交易編輯資料
        /// </summary>
        /// <param name="transactionId">交易 ID</param>
        /// <param name="userId">使用者 ID</param>
        /// <returns>交易編輯資料</returns>
        TransactionEditorViewModel? GetTransactionById(int transactionId, int userId);

        /// <summary>
        /// 取得使用者的所有交易類別（包含停用）
        /// </summary>
        /// <param name="userId">使用者 ID</param>
        /// <returns>交易類別清單</returns>
        List<TransactionCategory> GetAllCategoriesByUserId(int userId);

        /// <summary>
        /// 取得指定交易類別的編輯資料
        /// </summary>
        /// <param name="categoryId">類別 ID</param>
        /// <param name="userId">使用者 ID</param>
        /// <returns>交易類別編輯資料</returns>
        TransactionCategoryEditorViewModel? GetCategoryById(int categoryId, int userId);

        /// <summary>
        /// 新增交易類別
        /// </summary>
        /// <param name="categoryVM">交易類別資料</param>
        /// <param name="userId">使用者 ID</param>
        /// <returns>新增結果訊息，成功則回傳空字串</returns>
        string CreateCategory(TransactionCategoryEditorViewModel categoryVM, int userId);

        /// <summary>
        /// 更新交易類別
        /// </summary>
        /// <param name="categoryVM">交易類別資料</param>
        /// <param name="userId">使用者 ID</param>
        /// <returns>更新結果訊息，成功則回傳空字串</returns>
        string UpdateCategory(TransactionCategoryEditorViewModel categoryVM, int userId);

        /// <summary>
        /// 更新交易類別啟用狀態
        /// </summary>
        /// <param name="categoryId">類別 ID</param>
        /// <param name="userId">使用者 ID</param>
        /// <param name="isActive">是否啟用</param>
        /// <returns>更新結果訊息，成功則回傳空字串</returns>
        string SetCategoryStatus(int categoryId, int userId, bool isActive);

        /// <summary>
        /// 新增交易
        /// </summary>
        /// <param name="transactionVM">新增交易資料</param>
        /// <param name="userId">使用者 ID</param>
        /// <returns>新增結果訊息，成功則回傳空字串</returns>
        string CreateTransaction(TransactionEditorViewModel transactionVM, int userId);

        /// <summary>
        /// 更新交易
        /// </summary>
        /// <param name="transactionVM">交易編輯資料</param>
        /// <param name="userId">使用者 ID</param>
        /// <returns>更新結果訊息，成功則回傳空字串</returns>
        string UpdateTransaction(TransactionEditorViewModel transactionVM, int userId);

        /// <summary>
        /// 刪除交易
        /// </summary>
        /// <param name="transactionId">交易 ID</param>
        /// <param name="userId">使用者 ID</param>
        /// <returns>刪除結果訊息，成功則回傳空字串</returns>
        string DeleteTransaction(int transactionId, int userId);
    }
}