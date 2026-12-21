namespace QWQ.Web.ViewModels.Transaction
{
    public class TransactionViewModel
    {
        /// <summary>
        /// 收支紀錄清單
        /// </summary>
        public List<TransactionListItemViewModel> TransactionList { get; set; } = new List<TransactionListItemViewModel>();

        /// <summary>
        /// 顯示的資產清單
        /// </summary>
        public List<Models.Wallet> WalletList { get; set; } = new List<Models.Wallet>();

        /// <summary>
        /// 目前選擇的資產類型
        /// </summary>
        public string SelectedWalletType { get; set; } = "";

        /// <summary>
        /// 目前選擇的資產 ID
        /// </summary>
        public int? SelectedWalletId { get; set; }

        /// <summary>
        /// 顯示餘額
        /// </summary>
        public decimal DisplayBalance { get; set; }

        /// <summary>
        /// 最近五筆收支紀錄
        /// </summary>
        public List<TransactionListItemViewModel> RecentTransactions { get; set; } = new List<TransactionListItemViewModel>();

        /// <summary>
        /// 快速記帳表單
        /// </summary>
        public TransactionEditorViewModel TransactionEditor { get; set; } = new TransactionEditorViewModel();
    }
}