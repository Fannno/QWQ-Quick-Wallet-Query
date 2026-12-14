using System.ComponentModel.DataAnnotations;

namespace QWQ.Web.ViewModels.Transaction
{
    public class TransactionCategoryEditorViewModel
    {
        /// <summary>
        /// 類別 ID
        /// </summary>
        public int? CategoryId { get; set; }

        /// <summary>
        /// 類別名稱
        /// </summary>
        [Required(ErrorMessage = "請輸入類別名稱")]
        [MaxLength(30, ErrorMessage = "類別名稱不可超過 30 個字")]
        [Display(Name = "類別名稱")]
        public string CategoryName { get; set; } = "";

        /// <summary>
        /// 交易類型（Income / Expense）
        /// </summary>
        [Required(ErrorMessage = "請選擇交易類型")]
        [Display(Name = "交易類型")]
        public string TransactionType { get; set; } = "Expense";
    }
}
