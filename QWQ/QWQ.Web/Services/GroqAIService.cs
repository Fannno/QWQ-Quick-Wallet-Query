using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace QWQ.Web.Services
{
    public class GroqAIService : IGroqAIService
    {
        private readonly HttpClient httpClient;
        private readonly IConfiguration configuration;

        public GroqAIService(HttpClient httpClient, IConfiguration configuration)
        {
            this.httpClient = httpClient;
            this.configuration = configuration;
        }

        /// <summary>
        /// 呼叫 Groq API 取得 AI 回答
        /// </summary>
        /// <param name="question">使用者問題</param>
        /// <param name="context">提供給 AI 的資料背景</param>
        /// <param name="cancellationToken">取消作業的 Token</param>
        /// <returns>AI 回答內容</returns>
        public async Task<string> AskAsync(string question, string context, CancellationToken cancellationToken = default)
        {
            string? apiKey = configuration["Groq:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException("尚未設定 Groq API Key");
            }

            using var request = new HttpRequestMessage(HttpMethod.Post, "chat/completions");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

            var requestBody = new
            {
                model = "openai/gpt-oss-120b",
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = "你是 QWQ 記帳小幫手。請使用繁體中文回答，根據提供的帳務資料協助使用者理解收支情況。不可捏造資料或自行推測金額；資料不足時請明確說明。帳務金額以新台幣計算。"
                    },
                    new
                    {
                        role = "user",
                        content = $"以下是目前使用者的帳務資料：\n{context}\n\n使用者問題：{question}"
                    }
                },
                temperature = 0.7
            };

            request.Content = JsonContent.Create(requestBody);

            using HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken);
            string responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Groq API 呼叫失敗，HTTP {(int)response.StatusCode}：{responseContent}");
            }

            using JsonDocument document = JsonDocument.Parse(responseContent);

            string? answer = document.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            if (string.IsNullOrWhiteSpace(answer))
            {
                throw new InvalidOperationException("AI 沒有回傳有效回答");
            }

            return answer;
        }
    }
}