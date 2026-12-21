$(function () {
    const aiWindow = $("#qwqAiWindow");
    const createTransactionUrl = aiWindow.attr("data-create-url");
    const aiToggle = $("#qwqAiToggle");
    const aiClose = $("#qwqAiClose");
    const aiForm = $("#qwqAiForm");
    const aiQuestion = $("#qwqAiQuestion");
    const aiMessages = $("#qwqAiMessages");
    const aiSend = $("#qwqAiSend");
    const aiScrollBottom = $("#qwqAiScrollBottom");

    const searchToggle = $("#qwqAiSearchToggle");
    const searchHeader = $("#qwqAiSearchHeader");
    const searchKeyword = $("#qwqAiSearchKeyword");
    const searchClearKeyword = $("#qwqAiSearchClearKeyword");
    const searchExit = $("#qwqAiSearchExit");
    const searchToolbar = $("#qwqAiSearchToolbar");
    const searchPrevious = $("#qwqAiSearchPrevious");
    const searchNext = $("#qwqAiSearchNext");
    const searchCount = $("#qwqAiSearchCount");
    const searchDate = $("#qwqAiSearchDate");
    const searchDateButton = $("#qwqAiSearchDateButton");
    const searchClearDate = $("#qwqAiSearchClearDate");

    if (!aiWindow.length || !aiToggle.length || !aiClose.length ||
        !aiForm.length || !aiQuestion.length || !aiMessages.length ||
        !aiSend.length) {
        return;
    }

    let historyLoaded = false;
    let historyLoading = false;
    let lastMessageDate = null;

    let isSearching = false;
    let matchedMessages = [];
    let currentSearchIndex = -1;
    let searchTimer = null;
    let searchRequestId = 0;

    let dateMessageIds = null;

    // 設定 Markdown 格式
    if (window.marked) {
        marked.setOptions({
            gfm: true,
            breaks: true
        });
    }

    // 取得訊息欄位，兼容不同 JSON 命名方式
    function getMessageValue(message, lowerName, upperName) {
        return message[lowerName] !== undefined
            ? message[lowerName]
            : message[upperName];
    }

    // 判斷聊天訊息是否已接近底部
    function isAiMessagesNearBottom() {
        const element = aiMessages[0];

        return element.scrollHeight - element.scrollTop - element.clientHeight < 100;
    }

    // 捲動至最新訊息
    function scrollAiMessagesToBottom() {
        aiMessages.stop().animate({
            scrollTop: aiMessages[0].scrollHeight
        }, 250, function () {
            aiScrollBottom.hide();
        });
    }

    // 監聽聊天訊息捲動
    aiMessages.on("scroll", function () {
        if (isSearching) {
            aiScrollBottom.hide();
            return;
        }

        const isNearBottom = isAiMessagesNearBottom();
        aiScrollBottom.toggle(!isNearBottom);
    });

    // 點擊箭頭回到最底部
    aiScrollBottom.on("click", function () {
        scrollAiMessagesToBottom();
    });

    // 新增聊天訊息
    function addAiMessage(message, type, createdAt, messageId) {
        const wasNearBottom = isAiMessagesNearBottom();

        const row = $("<div>")
            .addClass("qwq-ai-message-row " + type);

        if (messageId !== undefined && messageId !== null) {
            row.attr("id", "ai-message-" + messageId);
            row.attr("data-message-id", messageId);
        }

        const element = $("<div>")
            .addClass("qwq-ai-message " + type);

        if (type === "bot" && window.marked && window.DOMPurify) {
            const html = marked.parse(String(message));
            const safeHtml = DOMPurify.sanitize(html);
            element.html(safeHtml);
        } else {
            element.text(message);
        }

        if (createdAt) {
            const date = new Date(createdAt);

            if (!isNaN(date.getTime())) {
                const dateKey = date.getFullYear() + "-" +
                    String(date.getMonth() + 1).padStart(2, "0") + "-" +
                    String(date.getDate()).padStart(2, "0");

                row.attr("data-date", dateKey);

                if (dateKey !== lastMessageDate) {
                    const today = new Date();
                    const todayKey = today.getFullYear() + "-" +
                        String(today.getMonth() + 1).padStart(2, "0") + "-" +
                        String(today.getDate()).padStart(2, "0");

                    const dateLabel = dateKey === todayKey
                        ? "今天"
                        : date.getFullYear() + "/" +
                        String(date.getMonth() + 1).padStart(2, "0") + "/" +
                        String(date.getDate()).padStart(2, "0");

                    aiMessages.append(
                        $("<div>")
                            .addClass("qwq-ai-date-divider")
                            .attr("data-date-divider", dateKey)
                            .text(dateLabel)
                    );

                    lastMessageDate = dateKey;
                }

                const time = $("<small>")
                    .addClass("qwq-ai-message-time")
                    .text(date.toLocaleTimeString("zh-TW", {
                        hour: "2-digit",
                        minute: "2-digit",
                        hour12: false
                    }));

                if (type === "user") {
                    row.append(time, element);
                } else {
                    row.append(element, time);
                }
            } else {
                row.append(element);
            }
        } else {
            row.append(element);
        }

        aiMessages.append(row);

        // 新增訊息時自動捲到底部，載入歷史紀錄時除外
        if (!historyLoading && !isSearching) {
            scrollAiMessagesToBottom();
        }

        return row;
    }

    // 顯示 AI 解析出的待確認交易
    function addPendingTransaction(transaction) {
        const wasNearBottom = isAiMessagesNearBottom();

        const card = $("<div>").addClass("qwq-ai-transaction-card");
        const form = $("<div>").addClass("qwq-ai-transaction-form");

        function addField(labelText, element) {
            const group = $("<div>").addClass("qwq-ai-transaction-field");
            group.append($("<label>").text(labelText), element);
            form.append(group);
        }

        const type = $("<input>").attr({
            type: "hidden",
            name: "TransactionType"
        }).val(transaction.transactionType);

        const title = $("<input>").attr({
            type: "text",
            name: "Title",
            maxlength: 100
        }).val(transaction.title);

        const amount = $("<input>").attr({
            type: "number",
            name: "Amount",
            min: "0.01",
            step: "0.01"
        }).val(transaction.amount);

        const date = $("<input>").attr({
            type: "date",
            name: "TransactionDate"
        }).val(transaction.transactionDate);

        const note = $("<input>").attr({
            type: "text",
            name: "Note",
            maxlength: 500
        }).val(transaction.note || "");

        const wallet = $("<select>").attr("name", "WalletId");

        transaction.wallets.forEach(function (item) {
            wallet.append(
                $("<option>")
                    .val(item.walletId)
                    .text(item.walletName + "（" + item.walletType + "）")
            );
        });

        const category = $("<select>").attr("name", "CategoryId");

        transaction.categories.forEach(function (item) {
            category.append(
                $("<option>")
                    .val(item.categoryId)
                    .text(item.categoryName)
            );
        });

        addField("交易名稱", title);
        addField("交易金額", amount);
        addField("交易日期", date);
        addField("所屬資產", wallet);
        addField("交易類別", category);
        addField("備註", note);

        const confirmButton = $("<button>")
            .attr("type", "button")
            .addClass("qwq-ai-confirm-transaction")
            .text("確認記帳");

        confirmButton.click(async function () {
            if (!title.val().trim() || Number(amount.val()) <= 0 ||
                !date.val() || !wallet.val() || !category.val()) {
                alert("請確認交易資料完整且正確。");
                return;
            }

            confirmButton.prop("disabled", true).text("記帳中...");

            try {
                const token = aiForm.find(
                    'input[name="__RequestVerificationToken"]'
                ).val();

                const response = await fetch(createTransactionUrl, {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/x-www-form-urlencoded"
                    },
                    body: new URLSearchParams({
                        TransactionType: type.val(),
                        Title: title.val(),
                        Amount: amount.val(),
                        TransactionDate: date.val(),
                        Note: note.val(),
                        WalletId: wallet.val(),
                        CategoryId: category.val(),
                        __RequestVerificationToken: token
                    })
                });

                const result = await response.json();

                if (!response.ok || !result.success) {
                    throw new Error(result.error || "新增交易失敗。");
                }

                const savedTitle = title.val();
                const savedAmount = Number(amount.val());
                const savedDate = date.val();
                const savedType = type.val();

                // 移除表單，改為顯示新增成功訊息
                form.remove();
                confirmButton.remove();

                card.append(
                    $("<p>").text(result.message)
                );

                // 記帳成功後更新首頁或收支頁面
                setTimeout(function () {
                    const currentPath = window.location.pathname.toLowerCase();

                    if (currentPath === "/" ||
                        currentPath.startsWith("/home") ||
                        currentPath.startsWith("/transaction")) {
                        window.location.reload();
                    }
                }, 1200);

                // 更新聊天歷史紀錄狀態
                historyLoaded = false;

                // 保持使用者在最新訊息附近
                if (isAiMessagesNearBottom()) {
                    scrollAiMessagesToBottom();
                }
            } catch (error) {
                alert(error.message || "新增交易失敗，請稍後再試。");
                confirmButton.prop("disabled", false).text("確認記帳");
            }
        });

        card.append(form, confirmButton);
        aiMessages.append(card);

        if (!isSearching) {
            scrollAiMessagesToBottom();
        }
    }

    // 載入歷史聊天紀錄
    async function loadAiHistory() {
        if (historyLoaded) {
            return true;
        }

        if (historyLoading) {
            while (historyLoading) {
                await new Promise(function (resolve) {
                    setTimeout(resolve, 100);
                });
            }

            return historyLoaded;
        }

        historyLoading = true;

        try {
            const response = await fetch(aiWindow.attr("data-history-url"));
            const result = await response.json();

            if (!response.ok || !result.success) {
                throw new Error(result.error || "無法載入聊天紀錄。");
            }

            const messages = result.messages || result.Messages || [];

            aiMessages.empty();
            lastMessageDate = null;

            if (messages.length === 0) {
                addAiMessage(
                    "嗨！我是 QWQ AI 記帳小幫手，有任何收支問題都可以問我。",
                    "bot"
                );
            } else {
                messages.forEach(function (message) {
                    const role = getMessageValue(message, "role", "Role");
                    const content = getMessageValue(message, "content", "Content");
                    const createdAt = getMessageValue(message, "createdAt", "CreatedAt");
                    const messageId = getMessageValue(message, "messageId", "MessageId");

                    addAiMessage(
                        content,
                        role === "User" ? "user" : "bot",
                        createdAt,
                        messageId
                    );
                });
            }

            historyLoaded = true;
            return true;
        } catch (error) {
            addAiMessage("聊天紀錄載入失敗，請稍後重新開啟頁面。", "bot");
            return false;
        } finally {
            historyLoading = false;
            scrollAiMessagesToBottom();
        }
    }

    // 取得搜尋 API 結果
    async function fetchSearchMessages(keyword, date) {
        const params = new URLSearchParams();

        if (keyword) {
            params.append("keyword", keyword);
        }

        if (date) {
            params.append("startDate", date);
            params.append("endDate", date);
        }

        const response = await fetch(
            aiWindow.attr("data-search-url") + "?" + params.toString()
        );

        const result = await response.json();

        if (!response.ok || !result.success) {
            throw new Error(result.error || "搜尋聊天紀錄失敗。");
        }

        return result.messages || result.Messages || [];
    }

    // 進入搜尋模式
    async function enterSearchMode() {
        const loaded = await loadAiHistory();

        if (!loaded) {
            return;
        }

        isSearching = true;
        aiScrollBottom.hide();

        searchHeader.prop("hidden", false);
        searchToolbar.prop("hidden", false);
        aiForm.prop("hidden", true);

        searchKeyword.trigger("focus");

        await searchAiHistory();
    }

    // 離開搜尋模式
    function exitSearchMode() {
        isSearching = false;

        searchHeader.prop("hidden", true);
        searchToolbar.prop("hidden", true);
        aiForm.prop("hidden", false);

        searchKeyword.val("");
        searchDate.val("");

        matchedMessages = [];
        currentSearchIndex = -1;
        dateMessageIds = null;

        searchCount.text("0 / 0");
        searchPrevious.prop("disabled", true);
        searchNext.prop("disabled", true);
        searchClearDate.prop("hidden", true);

        searchRequestId++;

        clearTimeout(searchTimer);

        clearSearchHighlights();
        applyDateFilter(null);
        aiScrollBottom.toggle(!isAiMessagesNearBottom());
    }

    // 搜尋聊天紀錄
    async function searchAiHistory() {
        const requestId = ++searchRequestId;
        const keyword = searchKeyword.val().trim();
        const date = searchDate.val();

        try {
            let dateMessages = null;

            // 先取得指定日期的所有訊息 ID
            if (date) {
                dateMessages = await fetchSearchMessages("", date);
            }

            if (requestId !== searchRequestId) {
                return;
            }

            dateMessageIds = dateMessages
                ? dateMessages.map(function (message) {
                    return String(getMessageValue(message, "messageId", "MessageId"));
                })
                : null;

            applyDateFilter(dateMessageIds);

            // 再依關鍵字搜尋
            if (keyword) {
                const messages = await fetchSearchMessages(keyword, date);

                if (requestId !== searchRequestId) {
                    return;
                }

                matchedMessages = messages;
            } else if (dateMessages) {
                matchedMessages = dateMessages;
            } else {
                matchedMessages = [];
            }

            clearSearchHighlights();

            currentSearchIndex = matchedMessages.length > 0 ? 0 : -1;

            updateSearchNavigation();

            if (currentSearchIndex >= 0) {
                scrollToCurrentMatch();
            }
        } catch (error) {
            if (requestId === searchRequestId) {
                searchCount.text("搜尋失敗");
                matchedMessages = [];
                currentSearchIndex = -1;
                updateSearchNavigation();
            }
        }
    }

    // 依日期篩選聊天訊息
    function applyDateFilter(messageIds) {
        const rows = aiMessages.find(".qwq-ai-message-row");

        rows.each(function () {
            const row = $(this);
            const messageId = String(row.attr("data-message-id"));

            const visible = !messageIds || messageIds.includes(messageId);

            row.toggle(visible);
        });

        // 日期分隔線只在該日期仍有訊息時顯示
        aiMessages.find(".qwq-ai-date-divider").each(function () {
            const divider = $(this);
            const dateKey = divider.attr("data-date-divider");

            const hasVisibleMessage = aiMessages.find(
                '.qwq-ai-message-row[data-date="' + dateKey + '"]:visible'
            ).length > 0;

            divider.toggle(hasVisibleMessage);
        });
    }

    // 清除所有搜尋高亮
    function clearSearchHighlights() {
        aiMessages.find(".qwq-ai-message-highlight").removeClass(
            "qwq-ai-message-highlight"
        );

        aiMessages.find("mark.qwq-ai-keyword-highlight").each(function () {
            const mark = $(this);
            mark.replaceWith(document.createTextNode(mark.text()));
        });

        aiMessages.find(".qwq-ai-message").each(function () {
            this.normalize();
        });
    }

    // 將符合的關鍵字標示在原訊息中
    function highlightKeyword(element, keyword) {
        if (!keyword) {
            return;
        }

        const walker = document.createTreeWalker(
            element,
            NodeFilter.SHOW_TEXT,
            null
        );

        const textNodes = [];
        let node;

        while ((node = walker.nextNode())) {
            if (node.nodeValue.trim()) {
                textNodes.push(node);
            }
        }

        textNodes.forEach(function (textNode) {
            const text = textNode.nodeValue;
            const lowerText = text.toLocaleLowerCase();
            const lowerKeyword = keyword.toLocaleLowerCase();

            let startIndex = 0;
            let index = lowerText.indexOf(lowerKeyword);

            if (index === -1) {
                return;
            }

            const fragment = document.createDocumentFragment();

            while (index !== -1) {
                if (index > startIndex) {
                    fragment.appendChild(
                        document.createTextNode(text.substring(startIndex, index))
                    );
                }

                const mark = document.createElement("mark");
                mark.className = "qwq-ai-keyword-highlight";
                mark.textContent = text.substring(index, index + keyword.length);
                fragment.appendChild(mark);

                startIndex = index + keyword.length;
                index = lowerText.indexOf(lowerKeyword, startIndex);
            }

            if (startIndex < text.length) {
                fragment.appendChild(
                    document.createTextNode(text.substring(startIndex))
                );
            }

            textNode.parentNode.replaceChild(fragment, textNode);
        });
    }

    // 更新搜尋導覽狀態
    function updateSearchNavigation() {
        const total = matchedMessages.length;

        if (total === 0) {
            searchCount.text("0 / 0");
            searchPrevious.prop("disabled", true);
            searchNext.prop("disabled", true);
            return;
        }

        searchCount.text((currentSearchIndex + 1) + " / " + total);
        searchPrevious.prop("disabled", false);
        searchNext.prop("disabled", false);
    }

    // 定位目前搜尋結果
    function scrollToCurrentMatch() {
        if (currentSearchIndex < 0 ||
            currentSearchIndex >= matchedMessages.length) {
            return;
        }

        clearSearchHighlights();

        const message = matchedMessages[currentSearchIndex];
        const messageId = getMessageValue(message, "messageId", "MessageId");
        const keyword = searchKeyword.val().trim();

        const target = $("#ai-message-" + messageId);

        if (!target.length) {
            return;
        }

        target.addClass("qwq-ai-message-highlight");

        const content = target.find(".qwq-ai-message")[0];

        if (content && keyword) {
            highlightKeyword(content, keyword);
        }

        const scrollPosition =
            target.position().top + aiMessages.scrollTop();

        aiMessages.stop().animate({
            scrollTop: scrollPosition - aiMessages.innerHeight() / 2
        }, 250);
    }

    // 上一筆搜尋結果
    function previousMatch() {
        if (matchedMessages.length === 0) {
            return;
        }

        currentSearchIndex--;

        if (currentSearchIndex < 0) {
            currentSearchIndex = matchedMessages.length - 1;
        }

        updateSearchNavigation();
        scrollToCurrentMatch();
    }

    // 下一筆搜尋結果
    function nextMatch() {
        if (matchedMessages.length === 0) {
            return;
        }

        currentSearchIndex++;

        if (currentSearchIndex >= matchedMessages.length) {
            currentSearchIndex = 0;
        }

        updateSearchNavigation();
        scrollToCurrentMatch();
    }

    // 開啟聊天視窗
    aiToggle.click(function () {
        aiWindow.toggleClass("open");

        if (aiWindow.hasClass("open")) {
            loadAiHistory().then(function (loaded) {
                if (loaded) {
                    scrollAiMessagesToBottom();
                }
            });

            aiQuestion.trigger("focus");
        }
    });

    // 關閉聊天視窗
    aiClose.click(function () {
        aiWindow.removeClass("open");
        exitSearchMode();
    });

    // 開啟搜尋模式
    searchToggle.click(function () {
        enterSearchMode();
    });

    // 離開搜尋模式
    searchExit.click(function () {
        exitSearchMode();
    });

    // 關鍵字輸入後自動搜尋
    searchKeyword.on("input", function () {
        clearTimeout(searchTimer);

        searchTimer = setTimeout(function () {
            searchAiHistory();
        }, 350);
    });

    // 清除關鍵字
    searchClearKeyword.click(function () {
        searchKeyword.val("");
        searchAiHistory();
        searchKeyword.trigger("focus");
    });

    // 選擇日期
    searchDate.on("change", function () {
        searchClearDate.prop("hidden", !searchDate.val());
        searchAiHistory();
    });

    // 開啟日期選擇器
    searchDateButton.click(function () {
        const input = searchDate[0];

        if (input && input.showPicker) {
            input.showPicker();
        } else {
            input.trigger("focus");
        }
    });

    // 清除日期
    searchClearDate.click(function () {
        searchDate.val("");
        searchClearDate.prop("hidden", true);
        searchAiHistory();
    });

    // 上一筆、下一筆
    searchPrevious.click(function () {
        previousMatch();
    });

    searchNext.click(function () {
        nextMatch();
    });

    // 傳送使用者問題
    aiForm.submit(async function (event) {
        event.preventDefault();

        const question = aiQuestion.val().trim();

        if (!question || aiSend.prop("disabled")) {
            return;
        }

        if (!historyLoaded) {
            const loaded = await loadAiHistory();

            if (!loaded) {
                return;
            }
        }

        addAiMessage(question, "user", new Date().toISOString());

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
                    "bot",
                    new Date().toISOString()
                );
                return;
            }

            addAiMessage(result.answer, "bot", new Date().toISOString());

            if (result.pendingTransaction) {
                addPendingTransaction(result.pendingTransaction);
            }

            // 新訊息加入後，更新歷史紀錄狀態
            historyLoaded = false;
        } catch (error) {
            loadingMessage.remove();

            addAiMessage(
                "連線發生問題，請稍後再試。",
                "bot",
                new Date().toISOString()
            );
        } finally {
            aiSend.prop("disabled", false).text("送出");
            aiQuestion.trigger("focus");
        }
    });
});
