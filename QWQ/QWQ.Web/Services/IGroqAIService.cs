namespace QWQ.Web.Services
{
    public interface IGroqAIService
    {
        Task<string> AskAsync(string question, string context, CancellationToken cancellationToken = default);
    }
}