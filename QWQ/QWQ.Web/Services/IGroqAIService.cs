namespace QWQ.Web.Services
{
    public interface IGroqAIService
    {
        /// <summary>
        /// 呼叫 Groq API 取得 AI 回答
        /// </summary>
        /// <param name="question">使用者問題</param>
        /// <param name="context">提供給 AI 的資料背景</param>
        /// <param name="cancellationToken">取消作業的 Token</param>
        /// <returns>AI 回答內容</returns>
        Task<string> AskAsync(string question, string context, CancellationToken cancellationToken = default);

        /// <summary>
        /// 使用 AI 解析自然語言交易資料
        /// </summary>
        Task<string> ExtractTransactionAsync(string question, CancellationToken cancellationToken = default);
    }
}