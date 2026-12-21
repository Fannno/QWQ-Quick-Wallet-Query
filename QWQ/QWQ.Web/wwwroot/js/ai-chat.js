$(function () {
    const aiWindow = $("#qwqAiWindow");
    const aiToggle = $("#qwqAiToggle");
    const aiClose = $("#qwqAiClose");
    const aiForm = $("#qwqAiForm");
    const aiQuestion = $("#qwqAiQuestion");
    const aiMessages = $("#qwqAiMessages");
    const aiSend = $("#qwqAiSend");

    if (!aiWindow.length || !aiToggle.length || !aiClose.length ||
        !aiForm.length || !aiQuestion.length || !aiMessages.length ||
        !aiSend.length) {
        return;
    }

    // 設定 Markdown 格式
    if (window.marked) {
        marked.setOptions({
            gfm: true,
            breaks: true
        });
    }

    // 新增聊天訊息
    function addAiMessage(message, type) {
        const element = $("<div>")
            .addClass("qwq-ai-message " + type);

        // 只有 AI 回覆使用 Markdown 解析
        if (type === "bot" && window.marked && window.DOMPurify) {
            const html = marked.parse(String(message));
            const safeHtml = DOMPurify.sanitize(html);

            element.html(safeHtml);
        } else {
            // 使用者訊息維持純文字，避免 HTML 注入
            element.text(message);
        }

        aiMessages.append(element);
        aiMessages.scrollTop(aiMessages[0].scrollHeight);

        return element;
    }

    aiToggle.click(function () {
        aiWindow.toggleClass("open");

        if (aiWindow.hasClass("open")) {
            aiQuestion.trigger("focus");
        }
    });

    aiClose.click(function () {
        aiWindow.removeClass("open");
    });

    aiForm.submit(async function (event) {
        event.preventDefault();

        const question = aiQuestion.val().trim();

        if (!question || aiSend.prop("disabled")) {
            return;
        }

        addAiMessage(question, "user");
        aiQuestion.val("");
        aiSend.prop("disabled", true).text("回答中");

        const loadingMessage = addAiMessage("AI 正在思考中...", "bot");

        try {
            const token = aiForm.find(
                'input[name="__RequestVerificationToken"]'
            ).val();

            const response = await fetch(aiForm.attr("data-ask-url"), {
                method: "POST",
                headers: {
                    "Content-Type": "application/x-www-form-urlencoded"
                },
                body: new URLSearchParams({
                    Question: question,
                    __RequestVerificationToken: token
                })
            });

            const result = await response.json();
            loadingMessage.remove();

            if (!response.ok || !result.success) {
                addAiMessage(
                    result.error || "目前無法取得 AI 回答，請稍後再試。",
                    "bot"
                );
                return;
            }

            addAiMessage(result.answer, "bot");
        } catch (error) {
            loadingMessage.remove();
            addAiMessage("連線發生問題，請稍後再試。", "bot");
        } finally {
            aiSend.prop("disabled", false).text("送出");
            aiQuestion.trigger("focus");
        }
    });
});