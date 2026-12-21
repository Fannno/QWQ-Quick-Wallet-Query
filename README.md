# QWQ 規餘記（Quick Wallet Query）

QWQ 規餘記是一套以 **ASP.NET Core MVC** 開發的個人記帳與財務管理系統，提供資產管理、收支紀錄、財務統計及 AI 智慧記帳功能。

除了基本的記帳操作，系統也整合 Groq API，讓使用者可以透過自然語言詢問帳務資訊、分析消費習慣、比較不同期間的收支，或描述一筆交易並由 AI 協助建立紀錄。

本專案採用 MVC 架構，將商業邏輯、資料存取與 AI 服務分開處理，並透過介面與相依性注入管理服務，讓系統具備清楚的職責分工及維護性。

---

## 目錄

- [專案特色](#專案特色)
- [系統畫面與架構](#系統畫面與架構)
- [使用技術](#使用技術)
- [系統功能](#系統功能)
- [AI 智慧記帳](#ai-智慧記帳)
- [系統架構與設計](#系統架構與設計)
- [資料庫設計](#資料庫設計)
- [專案目錄](#專案目錄)
- [安裝與執行](#安裝與執行)
- [開發設計重點](#開發設計重點)
- [專案資訊](#專案資訊)

---

## 專案特色

- **個人資產管理**：集中管理現金、銀行存款及電子錢包等不同資金來源。
- **收支紀錄管理**：支援收入與支出的新增、修改、查詢及刪除。
- **自訂交易類別**：提供預設收入與支出類別，也能依照個人需求新增及管理類別。
- **財務統計分析**：依照指定期間整理收入、支出及資產資訊，透過圖表呈現財務狀況。
- **AI 自然語言互動**：不需要記住固定指令，可以直接使用日常語句詢問帳務問題。
- **AI 輔助記帳**：使用自然語言描述交易，由 AI 協助解析交易資訊，確認後再建立紀錄。
- **聊天紀錄管理**：保存使用者與 AI 的對話，支援歷史訊息查看及搜尋。

---

## 系統畫面與架構

### 系統架構圖

```mermaid
flowchart TB
    User["使用者"] --> Browser["Web Browser"]

    subgraph Web["ASP.NET Core MVC"]
        direction TB
        Views["Views / Razor<br/>使用者介面"]
        JS["JavaScript / jQuery<br/>前端互動與 AJAX"]
        Controllers["Controllers<br/>請求處理與流程控制"]
        Auth["Cookie Authentication<br/>登入驗證與權限控管"]
        Views <--> JS
        JS <--> Controllers
        Controllers --> Auth
    end

    subgraph Business["BLL 商業邏輯層"]
        AccountBLL["AccountBLL"]
        WalletBLL["WalletBLL"]
        TransactionBLL["TransactionBLL"]
        StatisticsBLL["StatisticsBLL"]
    end

    subgraph Data["DAL 資料存取層"]
        AccountDAL["AccountDAL"]
        WalletDAL["WalletDAL"]
        TransactionDAL["TransactionDAL"]
        StatisticsDAL["StatisticsDAL"]
        ChatDAL["AIChatDAL"]
    end

    subgraph AI["AI 服務"]
        AIController["AIController"]
        AIService["GroqAIService"]
        Groq["Groq API<br/>openai/gpt-oss-120b"]
    end

    DB[("Microsoft SQL Server")]

    Browser <--> Views
    Controllers --> AccountBLL
    Controllers --> WalletBLL
    Controllers --> TransactionBLL
    Controllers --> StatisticsBLL
    Controllers --> AIController

    AccountBLL --> AccountDAL
    WalletBLL --> WalletDAL
    TransactionBLL --> TransactionDAL
    StatisticsBLL --> StatisticsDAL

    AIController --> TransactionBLL
    AIController --> WalletBLL
    AIController --> StatisticsBLL
    AIController --> AIService
    AIController --> ChatDAL
    AIService <--> Groq

    AccountDAL --> DB
    WalletDAL --> DB
    TransactionDAL --> DB
    StatisticsDAL --> DB
    ChatDAL --> DB
```

系統以 ASP.NET Core MVC 作為主要應用程式架構。使用者透過瀏覽器操作系統，由 Controller 接收 HTTP 請求，再依照功能呼叫對應的 BLL。BLL 負責處理業務規則，並透過 DAL 與 SQL Server 溝通。

AI 功能由 AIController 負責整合帳務邏輯與 AI 服務，GroqAIService 則負責與 Groq API 溝通。AI 聊天紀錄透過 AIChatDAL 儲存至 SQL Server。

### 系統流程圖

```mermaid
flowchart TD
    A["使用者進入 QWQ"] --> B["登入 / 註冊"]
    B --> C{"登入驗證"}
    C -->|"失敗"| B
    C -->|"成功"| D["進入系統首頁"]

    D --> E{"選擇功能"}

    E --> F["資產管理"]
    E --> G["收支紀錄管理"]
    E --> H["財務統計"]
    E --> I["QWQ AI 智慧助理"]

    F --> F1["新增 / 修改 / 停用資產"]
    F1 --> DB[("SQL Server")]

    G --> G1["新增 / 修改 / 查詢 / 刪除交易"]
    G1 --> G2["驗證使用者、資產及交易類別"]
    G2 --> DB

    H --> H1["指定統計期間"]
    H1 --> H2["查詢收入、支出及資產資料"]
    H2 --> H3["計算統計結果並產生圖表"]
    H3 --> DB

    I --> J["輸入自然語言問題"]
    J --> K["AIController"]
    K --> L["呼叫 GroqAIService"]
    L --> M["Groq API<br/>openai/gpt-oss-120b"]
    M --> N{"判斷使用者需求"}

    N -->|"帳務查詢 / 財務分析"| O["後端取得帳務資料"]
    O --> P["BLL / DAL 查詢及計算"]
    P --> DB
    DB --> Q["整理帳務分析結果"]
    Q --> R["AI 產生自然語言回覆"]
    R --> S["顯示 AI 回覆"]

    N -->|"自然語言記帳"| T["解析交易資訊"]
    T --> U["產生待確認交易資料"]
    U --> V["使用者確認 / 修改"]
    V --> W["後端驗證交易資料"]
    W --> X{"資料是否有效"}
    X -->|"否"| U
    X -->|"是"| Y["新增交易紀錄"]
    Y --> DB
    DB --> Z["回傳記帳成功結果"]
    Z --> AA["更新聊天介面及帳務資訊"]

    S --> AB["儲存聊天紀錄"]
    AA --> AB
    AB --> DB
```

---

## 使用技術

| 類別 | 使用技術 | 用途 |
|---|---|---|
| 開發平台 | ASP.NET Core MVC | 建立 Web 應用程式 |
| 執行環境 | .NET 10 | 執行後端應用程式 |
| 程式語言 | C# | 後端功能與商業邏輯 |
| 前端 | HTML、CSS、JavaScript | 網頁結構、樣式與互動 |
| 前端框架 | Bootstrap 5 | 響應式頁面與介面元件 |
| 前端函式庫 | jQuery | DOM 操作與 AJAX 請求 |
| 頁面技術 | Razor View | 動態產生網頁內容 |
| 資料庫 | Microsoft SQL Server | 儲存使用者、資產、交易及聊天紀錄 |
| 資料存取 | ADO.NET、Microsoft.Data.SqlClient | 執行 SQL 查詢及資料異動 |
| 身分驗證 | Cookie Authentication | 使用者登入狀態與權限驗證 |
| AI 服務 | Groq API | 自然語言理解與文字回覆 |
| AI 模型 | openai/gpt-oss-120b | 處理使用者的自然語言需求 |
| 圖表 | Chart.js | 財務統計資料視覺化 |

---

## 系統功能

### 1. 使用者帳號管理

- 使用者註冊與登入。
- 使用 Email 作為登入識別。
- 密碼以雜湊值方式儲存，不保存原始密碼。
- 使用 Cookie Authentication 維持登入狀態。
- 透過登入身份識別使用者，限制個人資料的存取範圍。

### 2. 資產管理

使用者可以建立及管理不同類型的資產，將個人資金分開記錄。

- 新增資產。
- 修改資產資訊。
- 設定資產名稱及類型。
- 設定初始金額。
- 停用不再使用的資產。
- 依照初始金額與交易紀錄計算目前餘額。

資產類型包含現金、銀行存款及電子錢包等，讓使用者能夠掌握不同資金來源的分布。

### 3. 收支紀錄管理

提供收入與支出紀錄管理功能。

- 新增收入及支出紀錄。
- 修改既有交易資訊。
- 查詢交易紀錄。
- 刪除交易紀錄。
- 指定交易日期、金額、資產及類別。
- 使用備註補充交易資訊。
- 依照交易類型及日期整理紀錄。

每筆交易都會關聯所屬使用者、資產及交易類別，並在新增或修改時確認相關資料是否屬於目前登入的使用者。

交易紀錄採用軟刪除方式，保留原始資料。

### 4. 交易類別管理

系統提供預設收入與支出類別，使用者也可以依照個人需求管理自己的類別。

- 提供系統預設類別範本。
- 新使用者註冊時建立個人交易類別。
- 新增及修改自訂類別。
- 區分收入與支出類別。
- 停用不再使用的類別。
- 避免同一使用者建立重複類別。

### 5. 財務統計分析

將日常收支資料整理成統計資訊，協助使用者了解個人財務狀況。

- 收入與支出統計。
- 資產餘額統計。
- 指定期間的收支分析。
- 交易類別分布。
- 收支趨勢及圖表呈現。

### 6. AI 聊天紀錄

- 保存使用者提問及 AI 回覆。
- 依照時間查看歷史訊息。
- 搜尋過去的聊天內容。
- 依照關鍵字及日期條件查找紀錄。
- 支援 Markdown 格式的 AI 回覆。
- 每位使用者使用自己的聊天紀錄，不會讀取其他使用者的對話。

---

## AI 智慧記帳

QWQ AI 是本專案的主要特色之一。使用者可以透過自然語言與系統互動，不需要自行組合複雜的查詢條件。

系統使用 Groq API 搭配 `openai/gpt-oss-120b` 模型處理自然語言，並由 C# 後端負責實際帳務資料的查詢、計算及異動。

### AI 功能

| 功能 | 說明 |
|---|---|
| 自然語言帳務查詢 | 透過日常語句詢問個人收支紀錄及帳務資訊 |
| 即時資產餘額查詢 | 查詢目前各項資產的餘額與資金狀況 |
| 指定期間收支分析 | 分析指定日期區間的收入、支出及相關統計 |
| 消費習慣分析 | 整理消費類別、金額分布及消費習慣 |
| 收支趨勢與期間比較 | 比較不同期間的收入、支出及變化 |
| 預算分析與提醒 | 根據使用者提供的預算金額，計算支出比例及剩餘預算 |

### 自然語言記帳流程

使用者不需要手動填寫所有欄位，可以直接描述一筆交易，例如：

> 今天午餐吃飯花了 150 元，使用現金。

系統處理流程：

1. 使用者輸入自然語言描述。
2. AIController 呼叫 GroqAIService，透過 Groq API 判斷是否為新增交易需求。
3. Groq API 將交易內容解析成 JSON 格式。
4. 後端檢查交易類型、名稱、金額及日期等必要資料。
5. 系統取得使用者可用的資產及交易類別。
6. 將解析結果整理成待確認的交易資料。
7. 使用者確認交易資訊，並選擇資產與交易類別。
8. 後端再次驗證交易資料及使用者權限。
9. 確認無誤後，透過 TransactionBLL 新增交易紀錄。
10. 回傳處理結果並更新聊天介面。

### AI 與後端的工作分工

為了避免 AI 直接產生不可靠的帳務數字，系統將自然語言處理與實際資料計算分開。

| 處理項目 | 負責元件 | 工作內容 |
|---|---|---|
| 自然語言理解 | Groq API | 理解使用者問題及辨識需求 |
| 交易資訊解析 | Groq API | 將自然語言整理成交易欄位 |
| 帳務資料查詢 | C# 後端 | 根據登入使用者及條件查詢資料 |
| 金額與統計計算 | C# 後端 | 計算餘額、收支金額、比例及統計結果 |
| 交易資料驗證 | C# 後端 | 驗證資產、類別、金額及使用者權限 |
| 資料儲存 | SQL Server | 保存交易紀錄及聊天訊息 |
| 回覆內容整理 | Groq API | 將後端提供的結果整理成自然語言 |

**設計原則：AI 負責理解與表達，後端負責資料與計算。** 實際帳務金額以資料庫查詢及後端計算結果為準，不直接採用 AI 自行推測的數字。

### AI 預算分析

使用者可以在提問時提供預算金額，系統會根據指定期間的實際支出計算：

- 已使用預算。
- 預算使用比例。
- 剩餘預算。
- 是否超出預算。

預算金額由使用者在提問時提供，系統依照當下的交易資料進行分析，並非另外建立持久化的預算管理資料表。

---

## 系統架構與設計

本專案採用 ASP.NET Core MVC，並將後端功能依照職責分為 Controller、BLL、DAL 及 AI Service。

### MVC 展示層

負責處理使用者操作及網頁呈現。

- **Controller**：接收 HTTP 請求、處理流程及回傳結果。
- **View**：使用 Razor 顯示動態網頁。
- **JavaScript / jQuery**：處理前端互動、AJAX 請求及畫面更新。

### BLL 商業邏輯層

負責系統的主要業務規則與資料處理流程。

- **AccountBLL**：使用者帳號相關邏輯。
- **WalletBLL**：資產管理及餘額相關邏輯。
- **TransactionBLL**：收入與支出交易處理。
- **StatisticsBLL**：財務統計及分析。

各 BLL 透過對應介面提供功能，並由相依性注入管理。

### DAL 資料存取層

負責與 SQL Server 溝通，將資料庫操作集中管理。

- **AccountDAL**：使用者資料存取。
- **WalletDAL**：資產資料存取。
- **TransactionDAL**：交易紀錄資料存取。
- **StatisticsDAL**：統計資料查詢。
- **AIChatDAL**：AI 聊天紀錄存取。

### AI Service

由 GroqAIService 統一處理 Groq API 的連線及模型請求，透過 HttpClient 傳送請求並取得 AI 回覆。

AIController 負責整合 AI 服務與既有帳務功能，包含交易意圖判斷、帳務資料查詢、交易確認及聊天紀錄處理。

AI 聊天紀錄則透過 AIChatDAL 儲存於 SQL Server。

---

## 資料庫設計

本專案使用 Microsoft SQL Server 儲存使用者資料、資產、交易紀錄、交易類別及 AI 聊天訊息。

### 資料表總覽

| 資料表 | 用途 |
|---|---|
| Users | 儲存使用者帳號與登入資料 |
| Wallets | 儲存使用者的現金、銀行存款及電子錢包等資產 |
| TransactionCategoryTemplates | 儲存系統預設的收入與支出類別範本 |
| TransactionCategories | 儲存各使用者自己的交易類別 |
| Transactions | 儲存收入與支出紀錄 |
| AIChatMessages | 儲存使用者與 AI 的聊天訊息 |

### 資料表關聯

```mermaid
erDiagram
    Users ||--o{ Wallets : owns
    Users ||--o{ TransactionCategories : manages
    Users ||--o{ Transactions : records
    Users ||--o{ AIChatMessages : chats
    Wallets ||--o{ Transactions : contains
    TransactionCategories ||--o{ Transactions : classifies

    Users {
        int UserId PK
        nvarchar UserName
        nvarchar Email
        nvarchar PasswordHash
        datetime CreatedAt
    }

    Wallets {
        int WalletId PK
        int UserId FK
        nvarchar WalletName
        nvarchar WalletType
        decimal InitialBalance
        bit IsActive
    }

    TransactionCategoryTemplates {
        int TemplateId PK
        nvarchar CategoryName
        nvarchar TransactionType
        bit IsActive
        int SortOrder
    }

    TransactionCategories {
        int CategoryId PK
        int UserId FK
        nvarchar CategoryName
        nvarchar TransactionType
        bit IsActive
        int SortOrder
    }

    Transactions {
        int TransactionId PK
        int UserId FK
        int WalletId FK
        int CategoryId FK
        nvarchar TransactionType
        nvarchar Title
        decimal Amount
        date TransactionDate
        nvarchar Note
        bit IsDeleted
        datetime CreatedAt
        datetime UpdatedAt
    }

    AIChatMessages {
        int MessageId PK
        int UserId FK
        nvarchar Role
        nvarchar Content
        datetime2 CreatedAt
    }
```

### 資料庫設計重點

- 使用者與資產為一對多關係，一位使用者可以管理多個資產。
- 使用者與交易類別為一對多關係，每位使用者都有自己的類別。
- 使用者與交易紀錄為一對多關係，所有交易都會記錄所屬使用者。
- 每筆交易都會關聯一個資產及一個交易類別。
- AI 聊天紀錄透過 UserId 關聯使用者。
- TransactionCategoryTemplates 不直接關聯使用者，註冊時會複製範本至個人交易類別。
- 資產及類別採用停用方式保留既有交易關聯。
- 交易紀錄採用軟刪除方式，避免直接刪除造成歷史資料遺失。
- 交易金額一律保存正數，依照交易類型決定餘額加減。
- 資產實際餘額由初始金額及交易紀錄計算。

完整資料庫欄位、型別及關聯設計請參考：[資料庫設計文件](./docs/database/database-design.md)。

資料庫建立腳本位於 [`Database`](./Database/) 資料夾。

---

## 專案目錄

```text
QWQ-Quick-Wallet-Query/
│
├── Database/
│   ├── 20261004_CREATE_Users.sql
│   ├── 20261006_CREATE_Wallets.sql
│   ├── 20261109_CREATE_TransactionCategories.sql
│   ├── 20261109_CREATE_Transactions.sql
│   └── 20261221_CREATE_AIChatMessages.sql
│
├── docs/
│   └── database/
│       └── database-design.md
│
├── QWQ/
│   └── QWQ.Web/
│       ├── BLL/
│       ├── Controllers/
│       ├── DAL/
│       ├── Models/
│       ├── Properties/
│       ├── Services/
│       ├── ViewModels/
│       ├── Views/
│       ├── Program.cs
│       ├── appsettings.json
│       ├── appsettings.Development.json
│       └── QWQ.Web.csproj
│
├── .gitignore
└── README.md
```

各資料夾用途：

| 資料夾 | 說明 |
|---|---|
| BLL | 商業邏輯層，處理系統業務規則 |
| Controllers | MVC 控制器，接收及處理使用者請求 |
| DAL | 資料存取層，負責 SQL Server 操作 |
| Models | 系統資料模型 |
| Properties | 專案執行設定 |
| Services | 外部服務及 AI API 整合 |
| ViewModels | 傳遞 View 所需的資料模型 |
| Views | Razor 網頁畫面 |
| Database | 資料庫建立及相關 SQL 腳本 |
| docs | 系統相關文件 |

---

## 安裝與執行

### 環境需求

開始執行專案前，請先準備以下環境：

- .NET 10 SDK
- Microsoft SQL Server
- SQL Server Management Studio（SSMS）
- Visual Studio 2022 或其他支援 .NET 10 的開發工具
- Groq API Key

### 1. 取得專案

```bash
git clone https://github.com/Fannno/QWQ-Quick-Wallet-Query.git
```

使用 Visual Studio 開啟專案，或進入 Web 專案資料夾：

```bash
cd QWQ-Quick-Wallet-Query/QWQ/QWQ.Web
```

### 2. 建立資料庫

使用 SQL Server Management Studio 連線至 SQL Server，建立名為 `QWQ` 的資料庫。

接著依照 `Database` 資料夾中的 SQL 腳本建立資料表，並確認資料表及相關關聯已正確建立。

### 3. 設定連線資訊及 API Key

本專案已設定 .NET User Secrets，可將資料庫連線字串及 Groq API Key 儲存在本機，不需要將敏感資訊寫入公開的設定檔。

在 `QWQ/QWQ.Web/` 目錄執行：

```bash
dotnet user-secrets set "ConnectionStrings:DBConn" "Server=localhost;Database=QWQ;Trusted_Connection=True;TrustServerCertificate=True;"
```

設定 Groq API Key：

```bash
dotnet user-secrets set "Groq:ApiKey" "YOUR_GROQ_API_KEY"
```

請依照實際 SQL Server 環境調整連線字串。

若使用 SQL Server 帳號密碼登入，可改用：

```text
Server=localhost;Database=QWQ;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;TrustServerCertificate=True;
```

請自行申請 Groq API Key，並將金鑰設定於 User Secrets。

**注意：** User Secrets 僅供開發環境使用，不會隨著 Git Repository 一起提交。請勿將 API Key 或資料庫密碼直接寫入公開設定檔。

### 4. 還原套件

在 `QWQ/QWQ.Web/` 目錄執行：

```bash
dotnet restore
```

### 5. 啟動專案

```bash
dotnet run
```

啟動後依照終端機顯示的網址開啟瀏覽器，即可進入 QWQ 規餘記。

---

## 開發設計重點

### 1. 分層架構與職責分離

將 Controller、BLL、DAL 分開管理，避免將所有商業邏輯及 SQL 操作集中在 Controller 中。

透過介面與相依性注入管理服務，降低不同層級之間的耦合，讓功能更容易維護及擴充。

### 2. 使用者資料隔離

系統以登入使用者的身份作為資料存取依據。

新增、修改及查詢資產、交易及聊天紀錄時，都需要確認資料所屬使用者，避免不同使用者之間互相存取資料。

### 3. Cookie Authentication

使用 ASP.NET Core Cookie Authentication 管理登入狀態，並透過授權機制限制需要登入才能使用的功能。

### 4. AI 與帳務邏輯分離

AI 不直接負責資料庫異動，也不直接決定實際帳務金額。

系統由後端處理資料查詢、金額計算、交易驗證及資料新增，AI 則負責理解使用者需求與整理回覆內容。

### 5. 使用 ADO.NET 存取資料

使用 Microsoft.Data.SqlClient 與 ADO.NET 執行 SQL Server 資料庫操作，透過 DAL 集中管理資料存取，不使用 Entity Framework Core。

### 6. AI 交易確認機制

AI 解析自然語言交易內容後，會先將結果交由使用者確認，使用者可以檢查及選擇交易資訊，再由後端進行驗證與新增，降低錯誤記帳的風險。

### 7. AI 聊天紀錄管理

透過 AIChatDAL 將使用者提問及 AI 回覆保存於 SQL Server，並以 UserId 區分不同使用者的聊天資料，提供歷史紀錄查看及搜尋功能。

---

## 專案資訊

- **專案名稱：** QWQ 規餘記（Quick Wallet Query）
- **開發類型：** 個人財務管理與 AI 智慧記帳系統
- **開發平台：** ASP.NET Core MVC
- **主要技術：** C#、.NET 10、SQL Server、ADO.NET、Groq API
- **AI 模型：** openai/gpt-oss-120b
