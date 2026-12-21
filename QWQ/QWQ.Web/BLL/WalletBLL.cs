using QWQ.Web.DAL;
using QWQ.Web.Models;
using QWQ.Web.ViewModels.Wallet;

namespace QWQ.Web.BLL
{
    public class WalletBLL : IWalletBLL
    {
        private readonly IWalletDAL walletDAL;
        private readonly ITransactionDAL transactionDAL;
        public WalletBLL(IWalletDAL walletDAL, ITransactionDAL transactionDAL)
        {
            this.walletDAL = walletDAL;
            this.transactionDAL = transactionDAL;
        }

        /// <summary>
        /// 取得使用者啟用中的資產並計算目前餘額
        /// </summary>
        /// <param name="userId">使用者 ID</param>
        /// <returns>資產清單</returns>
        public List<Wallet> GetWalletsByUserId(int userId)
        {
            List<Wallet> walletList = walletDAL.GetWalletsByUserId(userId);
            var transactionList = transactionDAL.GetTransactionsByUserId(userId);

            foreach (Wallet wallet in walletList)
            {
                wallet.CurrentBalance = wallet.InitialBalance;

                foreach (var transaction in transactionList)
                {
                    if (transaction.WalletId != wallet.WalletId)
                    {
                        continue;
                    }

                    if (transaction.TransactionType == "Income")
                    {
                        wallet.CurrentBalance += transaction.Amount;
                    }
                    else if (transaction.TransactionType == "Expense")
                    {
                        wallet.CurrentBalance -= transaction.Amount;
                    }
                }
            }

            return walletList;
        }

        /// <summary>
        /// 新增資產
        /// </summary>
        /// <param name="createVM">新增資產資料</param>
        /// <param name="userId">使用者 ID</param>
        /// <returns>新增結果訊息，成功則回傳空字串</returns>
        public string CreateWallet(WalletEditorViewModel createVM, int userId)
        {
            string[] walletTypes = { "Cash", "Bank", "EWallet" };
            if (!walletTypes.Contains(createVM.WalletType))
            {
                return "資產類型不正確";
            }

            Wallet wallet = new Wallet
            {
                UserId = userId,
                WalletName = createVM.WalletName,
                WalletType = createVM.WalletType,
                InitialBalance = createVM.InitialBalance
            };

            walletDAL.CreateWallet(wallet);
            return "";
        }

        /// <summary>
        /// 取得指定資產編輯資料
        /// </summary>
        /// <param name="walletId">資產 ID</param>
        /// <param name="userId">使用者 ID</param>
        /// <returns>資產編輯資料</returns>
        public WalletEditorViewModel? GetWalletById(int walletId, int userId)
        {
            Wallet? wallet = walletDAL.GetWalletById(walletId, userId);
            if (wallet == null)
            {
                return null;
            }

            WalletEditorViewModel walletVM = new WalletEditorViewModel
            {
                WalletId = wallet.WalletId,
                WalletName = wallet.WalletName,
                WalletType = wallet.WalletType,
                InitialBalance = wallet.InitialBalance
            };
            return walletVM;
        }

        /// <summary>
        /// 更新資產
        /// </summary>
        /// <param name="walletVM">資產編輯資料</param>
        /// <param name="userId">使用者 ID</param>
        /// <returns>更新結果訊息，成功則回傳空字串</returns>
        public string UpdateWallet(WalletEditorViewModel walletVM, int userId)
        {
            if (!walletVM.WalletId.HasValue)
            {
                return "找不到資產";
            }

            string[] walletTypes = { "Cash", "Bank", "EWallet" };
            if (!walletTypes.Contains(walletVM.WalletType))
            {
                return "資產類型不正確";
            }

            Wallet? wallet = walletDAL.GetWalletById(walletVM.WalletId.Value, userId);

            if (wallet == null)
            {
                return "找不到資產";
            }

            wallet.WalletName = walletVM.WalletName;
            wallet.WalletType = walletVM.WalletType;
            wallet.InitialBalance = walletVM.InitialBalance;

            walletDAL.UpdateWallet(wallet);
            return "";
        }

        /// <summary>
        /// 停用指定資產
        /// </summary>
        /// <param name="walletId">資產 ID</param>
        /// <param name="userId">使用者 ID</param>
        /// <returns>停用結果訊息，成功則回傳空字串</returns>
        public string DeactivateWallet(int walletId, int userId)
        {
            if (walletId <= 0 || userId <= 0)
            {
                return "資產資料不正確";
            }

            bool result = walletDAL.DeactivateWallet(walletId, userId);
            if (!result)
            {
                return "找不到資產或資產已停用";
            }
            return "";
        }
    }
}