# LeetCode 1791：找出星型圖的中心節點

![LeetCode](https://img.shields.io/badge/LeetCode-1791-FFA116?logo=leetcode&logoColor=black)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)

給你 `[[1,2],[2,3],[4,2]]`，只看前兩組數字，能確定答案是 `2` 嗎？關鍵在於題目保證這是一張**合法星型圖**。外圍節點各自只出現一次，所以第二次看到 `2`，就可以停止搜尋。

本專案用 .NET 10 實作五種解法。以下保留程式的方法編號，依照推導順序介紹。若要直接查看推薦提交的版本，請看[解法二](#解法二前兩條邊判斷法)。

- [題目說明](#題目說明) · [圖論基礎](#圖論基礎) · [五個關鍵性質](#五個關鍵性質)
- [限制條件如何影響解法](#限制條件如何影響解法) · [從統計到只看兩條邊](#從統計到只看兩條邊)
- [一、字典](#解法一字典統計法) · [四、陣列](#解法四陣列統計度數) · [五、集合](#解法五尋找第一個重複節點) · [三、候選排除](#解法三首邊候選驗證法) · [二、共同端點](#解法二前兩條邊判斷法)
- [非星型圖反例](#非星型圖反例) · [五種解法比較](#五種解法比較) · [常見問題](#常見問題)
- [測試案例](#測試案例) · [專案結構](#專案結構) · [建置與執行](#建置與執行) · [實際執行結果](#實際執行結果)

## 題目說明

給定一個由 `n` 個節點組成的無向星型圖，節點編號為 `1` 到 `n`。星型圖只有一個中心節點，中心會透過 `n - 1` 條邊分別連接其他所有節點，而其他節點彼此不相連。

輸入為二維整數陣列 `edges`，其中 `edges[i] = [ui, vi]` 表示節點 `ui` 與 `vi` 之間存在一條無向邊。目標是回傳唯一的中心節點編號。

### 官方範例一

```text
輸入：edges = [[1,2],[2,3],[4,2]]
輸出：2
```

節點 `2` 分別與 `1`、`3`、`4` 相連，因此中心是 `2`。

### 官方範例二

```text
輸入：edges = [[1,2],[5,1],[1,3],[1,4]]
輸出：1
```

節點 `1` 出現在所有邊中，並連接其餘四個節點，因此中心是 `1`。

### 限制條件

- `3 <= n <= 10^5`
- `edges.Length == n - 1`
- `edges[i].Length == 2`
- `1 <= ui, vi <= n`
- `ui != vi`
- 題目保證 `edges` 描述的是合法星型圖。

本專案依照 LeetCode 的合法輸入契約實作，不額外處理空陣列、少於兩條邊、節點編號越界或不是星型圖的輸入。

題目連結：[1791. Find Center of Star Graph](https://leetcode.com/problems/find-center-of-star-graph/)

## 圖論基礎

把官方範例一畫出來，先看看每個節點接了幾條線。

```text
    1
    |
4 ─ 2 ─ 3
```

| 名詞 | 在這張圖中的意思 |
| --- | --- |
| 節點（Vertex / Node） | 圖中的四個點，編號為 1、2、3、4 |
| 邊（Edge） | 連接兩個節點的線，例如 `[1,2]` |
| 無向圖（Undirected Graph） | 邊沒有方向，`[1,2]` 和 `[2,1]` 表示同一條邊 |
| 度數（Degree） | 接到某節點的邊數。每條邊的兩端各計一次，所以節點 2 的度數為 3 |
| 中心（Center） | 連接所有外圍節點的 2 |
| 葉節點（Leaf） | 只接一條邊的 1、3、4 |

## 五個關鍵性質

1. 中心連到其餘所有節點，所以度數為 `n - 1`。
2. 每個外圍節點只連到中心，所以度數為 `1`。
3. 整張圖總共只有 `n - 1` 條邊，中心已經占了全部，因此每條邊都包含中心。
4. 節點的出現次數等於度數。只有中心出現至少兩次。
5. 任取兩條不同的邊，由第 3 點可知它們都包含中心。若還共用另一個端點，該外圍節點的度數就至少為 2，與第 2 點矛盾。因此共同端點恰好只有中心。

## 限制條件如何影響解法

| 題目保證 | 可以省下的工作 |
| --- | --- |
| `n >= 3` 且邊數是 `n - 1` | 至少有兩條邊，可以直接取 `edges[0]` 和 `edges[1]` |
| 編號從 1 到 n，且 `n = edges.Length + 1` | 可以用編號當陣列索引，無須另外建立編號對照表 |
| 輸入是合法星型圖 | 可以利用唯一重複端點提早結束，無須先驗證整張圖 |

## 從統計到只看兩條邊

先問「誰出現了幾次」，再問「為了知道答案，哪些資料其實可以省略」。

```text
解法一  字典統計所有節點
  ├─ 編號連續，能直接當索引嗎？ → 解法四  陣列統計
  ├─ 只想知道誰重複，需要次數嗎？ → 解法五  HashSet
  └─ 第一條邊已有中心，還要記其他節點嗎？
       ↓
     解法三  只追蹤第一個候選
       ↓     錯誤候選最晚何時會被排除？
     解法二  第二條邊就能決定答案
```

## 解法一：字典統計法

最直覺的做法是把每個編號出現的次數記下來。即使還不熟悉圖論，也可以把這題當作字詞頻率統計來做。

### 設計步驟

1. 建立 `Dictionary<int, int>`，鍵是節點編號，值是該節點出現在邊集合中的次數。
2. 走訪每條邊的兩個端點，將對應節點的次數加一。
3. 統計完成後，尋找出現次數等於 `edges.Length` 的節點。
4. 回傳該節點；題目保證合法星型圖，所以一定存在且只有一個符合者。

```csharp
public static int FindCenter(int[][] edges)
{
    Dictionary<int, int> nodeOccurrences = new();

    foreach (int[] edge in edges)
    {
        foreach (int node in edge)
        {
            nodeOccurrences[node] = nodeOccurrences.GetValueOrDefault(node) + 1;
        }
    }

    // 中心節點是唯一出現在每一條邊的節點，因此其累計次數會等於總邊數。
    foreach (KeyValuePair<int, int> occurrence in nodeOccurrences)
    {
        if (occurrence.Value == edges.Length)
        {
            return occurrence.Key;
        }
    }

    // 題目保證輸入是合法星型圖；此回傳值只作為契約遭破壞時的防禦性結果。
    return -1;
}
```

### 為什麼正確

星型圖共有 `n - 1` 條邊，每條邊都由中心連向一個不同的外圍節點。因此中心恰好出現在全部 `n - 1` 條邊中，而每個外圍節點只出現一次。當某個節點的累計次數等於總邊數時，該節點必定是中心；反過來，中心也一定滿足此條件。

### 複雜度與輸入副作用

- 時間複雜度：O(n)。每條邊的兩個端點各統計一次，再掃描字典。
- 額外空間複雜度：O(n)。字典最終保存所有節點的次數。
- 輸入副作用：無，只讀取 `edges`。

### 範例演示：官方範例一

`edges = [[1,2],[2,3],[4,2]]`，總邊數為 `3`。

| 步驟 | 讀取的邊 | 更新後的出現次數 | 判斷 |
| ---: | --- | --- | --- |
| 1 | `[1,2]` | `1:1, 2:1` | 尚無節點出現 3 次 |
| 2 | `[2,3]` | `1:1, 2:2, 3:1` | 節點 2 目前出現 2 次 |
| 3 | `[4,2]` | `1:1, 2:3, 3:1, 4:1` | 節點 2 的次數等於總邊數 |

因此回傳 `2`。

## 解法四：陣列統計度數

既然節點編號連續，能不能直接用 `degree[2]` 記錄節點 2 接了幾條邊？

由邊數算出 `n`，配置長度為 `n + 1` 的陣列並保留索引 0。每讀到一條無向邊，兩端度數各加一，最後依編號尋找度數為 `n - 1` 的節點。

```csharp
public static int FindCenter4(int[][] edges)
{
    int n = edges.Length + 1;
    // 保留索引 0，讓最大節點編號 n 也能直接用來查表。
    int[] degree = new int[n + 1];

    foreach (int[] edge in edges)
    {
        degree[edge[0]]++;
        degree[edge[1]]++;
    }

    for (int node = 1; node <= n; node++)
    {
        if (degree[node] == n - 1)
        {
            return node;
        }
    }

    return -1;
}
```

### 範例演示與正確性

官方範例一有三條邊，所以 `n = 4`，陣列長度為 5。

| 讀取的邊 | degree[1] | degree[2] | degree[3] | degree[4] |
| --- | ---: | ---: | ---: | ---: |
| 初始 | 0 | 0 | 0 | 0 |
| `[1,2]` | 1 | 1 | 0 | 0 |
| `[2,3]` | 1 | 2 | 1 | 0 |
| `[4,2]` | 1 | 3 | 1 | 1 |

每個索引累積的值就是該節點的度數。只有 `degree[2] == 3`，所以回傳 `2`。這與字典法使用相同判準，陣列可直接索引，省去雜湊查找。

掃描邊與陣列共需 O(n) 時間，額外空間為 O(n)。若編號很稀疏，字典通常更合適。

## 解法五：尋找第一個重複節點

只要知道某個節點曾經出現過，就能判斷它是否重複。依序把端點加入 `HashSet<int>`，當 `Add` 回傳 `false`，立即回傳該節點。

```csharp
public static int FindCenter5(int[][] edges)
{
    HashSet<int> visited = new();

    foreach (int[] edge in edges)
    {
        foreach (int node in edge)
        {
            // 第二條邊必定再次遇到中心，因此集合最多只會存入三個不同節點。
            if (!visited.Add(node))
            {
                return node;
            }
        }
    }

    return -1;
}
```

### 範例演示與正確性

用 `[[1,3],[2,3]]` 看看最晚何時找到答案。

| 讀到的端點 | 集合內容 | Add 結果 |
| --- | --- | --- |
| 1 | `{1}` | true |
| 3 | `{1,3}` | true |
| 2 | `{1,3,2}` | true |
| 3 | `{1,3,2}` | false，回傳 3 |

外圍節點只會出現一次，因此重複的必定是中心。前兩條邊都有中心，所以最晚讀到第四個端點就會回傳。集合最多保存三個不同節點，時間與額外空間皆為 O(1)。

## 解法三：首邊候選驗證法

第一條邊已經提供了所有可能的答案。先假設第一個端點是中心，試著找出能推翻這個假設的邊。

### 設計步驟

1. 第一條邊的兩個端點一定包含中心，將第一個端點保存為 `firstCandidate`，另一端點保留為備選答案。
2. 由第一條邊開始逐邊檢查 `firstCandidate` 是否為其中一個端點。
3. 若遇到任何一條邊不包含 `firstCandidate`，第一個候選不可能是中心；依合法星型圖契約，立即回傳第一條邊的另一端點。
4. 若全部邊都包含 `firstCandidate`，回傳第一個候選。

```csharp
public static int FindCenter3(int[][] edges)
{
    int firstCandidate = edges[0][0];

    foreach (int[] edge in edges)
    {
        if (edge[0] != firstCandidate && edge[1] != firstCandidate)
        {
            // 第一個候選遭任一條邊排除後，另一個候選依題目保證必定出現在所有邊中。
            return edges[0][1];
        }
    }

    return firstCandidate;
}
```

### 為什麼正確

中心必定存在於第一條邊，所以答案只能是第一條邊的兩個端點之一。若第一個候選存在於每條邊，它符合中心的定義；若它缺席於任何一條邊，它就不可能是中心。此時第一條邊剩下的另一端點是唯一仍可能的候選，而題目又保證圖合法，因此該端點必定是中心。

這個方法與字典法都使用「中心出現在每條邊」的性質，但只追蹤兩個候選，不統計所有節點；與前兩邊判斷法相比，它保留了逐邊驗證候選的過程。

### 複雜度與輸入副作用

- 時間複雜度：最壞 O(n)。第一個候選若真是中心，必須檢查全部邊；若候選提早被排除則可提前結束。
- 額外空間複雜度：O(1)。只保存一個候選節點。
- 輸入副作用：無，只讀取 `edges`。

### 範例演示：邊順序與中心位置交錯

`edges = [[6,3],[1,3],[3,5],[2,3],[3,4]]`。

第一條邊是 `[6,3]`，因此 `firstCandidate = 6`，另一個候選是 `3`。

| 步驟 | 檢查的邊 | 是否包含候選 6 | 動作 |
| ---: | --- | --- | --- |
| 1 | `[6,3]` | 是 | 繼續檢查 |
| 2 | `[1,3]` | 否 | 排除 6，回傳另一候選 3 |

因為輸入保證是合法星型圖，排除 `6` 後不必再次驗證 `3`，答案就是 `3`。

### 錯誤候選最晚何時會被排除？

| 輸入 | 第一個候選 | 實際檢查範圍 |
| --- | --- | --- |
| `[[1,2],[2,3],[2,4],[2,5]]` | 1 是葉節點 | 第二條邊就排除 1，回傳 2，O(1) |
| `[[2,1],[2,3],[2,4],[2,5]]` | 2 是中心 | 四條邊全部通過，迴圈結束後回傳 2，O(n) |

兩張圖只交換了第一條邊的端點順序。葉節點用完唯一的一條邊後，就不可能再出現。既然錯誤候選一定在第二條邊被排除，**通過第二條邊的候選就已經確定是中心**。這正是下一種解法的由來。

## 解法二：前兩條邊判斷法

### 設計步驟

1. 將前兩條邊視為 `[a,b]` 與 `[c,d]`。
2. 檢查 `a` 是否等於 `c` 或 `d`：
   - 若是，`a` 同時存在於前兩條邊，所以 `a` 是中心。
   - 若否，合法星型圖仍必須有共同端點，因此 `b` 一定是中心。
3. 直接回傳判斷結果，不需要走訪其餘邊。

```csharp
public static int FindCenter2(int[][] edges)
{
    // 第一條邊的第一個端點若也出現在第二條邊，它就是中心；否則另一端點必為中心。
    return edges[0][0] == edges[1][0] || edges[0][0] == edges[1][1] ? edges[0][0] : edges[0][1];
}
```

### 為什麼正確

題目保證輸入是合法星型圖，而中心會存在於任意一條邊。前兩條邊唯一重複的節點就是中心。第一條邊只有 `a`、`b` 兩個可能：若 `a` 也出現在第二條邊，答案就是 `a`；否則共同端點只能是 `b`。後續邊不可能推翻這個結論。

### 複雜度與輸入副作用

- 時間複雜度：O(1)。最多查看四個端點。C# 的 `||` 採短路求值，第一次比較成立就會略過第二次比較。
- 額外空間複雜度：O(1)。不建立與輸入規模相關的資料結構。
- 輸入副作用：無，只讀取前兩條邊。

### 範例演示：官方範例二

前兩條邊是 `[1,2]` 與 `[5,1]`，可令 `a = 1`、`b = 2`、`c = 5`、`d = 1`。

| 比較 | 結果 | 說明 |
| --- | --- | --- |
| `a == c`，即 `1 == 5` | `false` | 第一個位置不相同 |
| `a == d`，即 `1 == 1` | `true` | 節點 1 同時存在於兩條邊 |

條件成立，因此直接回傳 `a`，答案是 `1`。其餘兩條邊不需讀取。

## 非星型圖反例

在以 3 為中心的星型圖中，額外連接葉節點 1 和 2，並把新增的邊放在最前面。

```text
    1
   /|
  2─3─4
    |
    5

edges = [[1,2],[1,3],[2,3],[3,4],[3,5]]
```

節點 3 仍與其餘四個節點相連，但 1 和 2 的度數都變成 2。此時「與所有節點相連」和「出現在每條邊」已經是兩件事。

| 方法 | 依目前程式推演的回傳值 | 原因 |
| --- | ---: | --- |
| 字典 | -1 | 沒有節點出現五次 |
| 陣列 | -1 | 用五條邊推算出六個節點，要求度數為 5，實際最高為 4 |
| HashSet | 1 | 第一個重複端點是 1 |
| 候選排除 | 2 | 第三條邊排除 1，第一條邊的另一端是 2 |
| 前兩條邊 | 1 | 前兩條邊共用 1 |

這是題目範圍外的反例，表中的回傳值只用來解釋推論在哪裡失效。五種方法都沒有承諾能偵測非法輸入。

## 五種解法比較

| 方法 | 時間 | 額外空間 | 讀取範圍與學習重點 |
| --- | --- | --- | --- |
| `FindCenter` | O(n) | O(n) | 讀完所有邊，理解度數與次數的關係 |
| `FindCenter4` | O(n) | O(n) | 讀完所有邊，用連續編號直接索引 |
| `FindCenter5` | O(1) | O(1) | 最多讀四個端點，從輸入保證推導迴圈上限 |
| `FindCenter3` | 最壞 O(n) | O(1) | 讀兩條或全部邊，用反例排除候選 |
| `FindCenter2` | O(1) | O(1) | 只比較前兩條邊，無須配置集合 |

五種方法都只讀取輸入。**推薦提交 `FindCenter2`**，它與集合版同為常數時間，但只需至多兩次相等比較。表中只計算解法本身，測試程式複製和比對輸入的成本另計。

## 常見問題

**為什麼不能只看第一條邊？**
`[[1,2],[1,3]]` 和 `[[1,2],[2,3]]` 的第一條邊完全相同，答案卻分別是 1 和 2。只看第一條邊無法區分兩者。

**有兩層迴圈就一定是 O(n²) 嗎？**
每條邊固定只有兩個端點。字典法共讀取 `2(n - 1)` 個端點，集合版則最晚在第四個端點停止。要看實際執行次數的上限。

**逐邊檢查候選，能驗證圖是否合法嗎？**
不能。候選法可能提前回傳，也沒有檢查葉節點是否重複。若要驗證整張圖，已知 `n` 時還要檢查邊數、端點範圍、每條邊是否恰有一端為中心，以及其餘 `n - 1` 個端點是否各出現一次。

## 測試案例

`Main` 執行七組合法輸入。下表的欄位組合依序表示中心在第一條、第二條邊的位置。

| 案例 | 中心所在欄位 | 預期答案 |
| --- | --- | ---: |
| 官方範例一 | 第二、第一 | 2 |
| 官方範例二 | 第一、第二 | 1 |
| 最小星型圖，中心在第一欄 | 第一、第一 | 2 |
| 最小星型圖，中心在第二欄 | 第二、第二 | 3 |
| 邊順序與中心位置交錯 | 第二、第二 | 3 |
| 中心由第二欄換到第一欄 | 第二、第一 | 3 |
| 最大星型圖，100000 個節點 | 第一、第一 | 100000 |

每個方法都取得獨立的深層副本，分別檢查答案與執行後的輸入內容，共 `7 × 5 × 2 = 70` 項。任一項失敗時結束碼為 1。最大案例只印出邊數，所有方法仍收到完整的 99999 條邊。

## 專案結構

```text
leetcode_1791/
├── README.md
├── docs/
│   └── readme-template.md
└── leetcode_1791/
    ├── leetcode_1791.csproj
    └── Program.cs
```

## 建置與執行

需求：已安裝支援 `net10.0` 的 .NET 10 SDK。

從此 repository 根目錄執行：

```bash
dotnet restore leetcode_1791/leetcode_1791.csproj
dotnet build leetcode_1791/leetcode_1791.csproj --nologo
dotnet format leetcode_1791/leetcode_1791.csproj --verify-no-changes --no-restore
dotnet run --no-build --project leetcode_1791/leetcode_1791.csproj
git diff --check
```

目前沒有獨立的測試專案，直接執行主控台程式即可驗證七組案例。

## 實際執行結果

<details>
<summary>展開七組案例的完整輸出（70/70 通過）</summary>

```text
Case: 官方範例一
Edges: [[1, 2], [2, 3], [4, 2]]
Expected: 2
FindCenter  Actual: 2 | Input preserved: True | PASS
FindCenter2 Actual: 2 | Input preserved: True | PASS
FindCenter3 Actual: 2 | Input preserved: True | PASS
FindCenter4 Actual: 2 | Input preserved: True | PASS
FindCenter5 Actual: 2 | Input preserved: True | PASS

Case: 官方範例二
Edges: [[1, 2], [5, 1], [1, 3], [1, 4]]
Expected: 1
FindCenter  Actual: 1 | Input preserved: True | PASS
FindCenter2 Actual: 1 | Input preserved: True | PASS
FindCenter3 Actual: 1 | Input preserved: True | PASS
FindCenter4 Actual: 1 | Input preserved: True | PASS
FindCenter5 Actual: 1 | Input preserved: True | PASS

Case: 最小星型圖：中心在第一欄
Edges: [[2, 1], [2, 3]]
Expected: 2
FindCenter  Actual: 2 | Input preserved: True | PASS
FindCenter2 Actual: 2 | Input preserved: True | PASS
FindCenter3 Actual: 2 | Input preserved: True | PASS
FindCenter4 Actual: 2 | Input preserved: True | PASS
FindCenter5 Actual: 2 | Input preserved: True | PASS

Case: 最小星型圖：中心在第二欄
Edges: [[1, 3], [2, 3]]
Expected: 3
FindCenter  Actual: 3 | Input preserved: True | PASS
FindCenter2 Actual: 3 | Input preserved: True | PASS
FindCenter3 Actual: 3 | Input preserved: True | PASS
FindCenter4 Actual: 3 | Input preserved: True | PASS
FindCenter5 Actual: 3 | Input preserved: True | PASS

Case: 邊順序與中心位置交錯
Edges: [[6, 3], [1, 3], [3, 5], [2, 3], [3, 4]]
Expected: 3
FindCenter  Actual: 3 | Input preserved: True | PASS
FindCenter2 Actual: 3 | Input preserved: True | PASS
FindCenter3 Actual: 3 | Input preserved: True | PASS
FindCenter4 Actual: 3 | Input preserved: True | PASS
FindCenter5 Actual: 3 | Input preserved: True | PASS

Case: 中心由第二欄換到第一欄
Edges: [[1, 3], [3, 2]]
Expected: 3
FindCenter  Actual: 3 | Input preserved: True | PASS
FindCenter2 Actual: 3 | Input preserved: True | PASS
FindCenter3 Actual: 3 | Input preserved: True | PASS
FindCenter4 Actual: 3 | Input preserved: True | PASS
FindCenter5 Actual: 3 | Input preserved: True | PASS

Case: 最大星型圖
Edge count: 99999
Expected: 100000
FindCenter  Actual: 100000 | Input preserved: True | PASS
FindCenter2 Actual: 100000 | Input preserved: True | PASS
FindCenter3 Actual: 100000 | Input preserved: True | PASS
FindCenter4 Actual: 100000 | Input preserved: True | PASS
FindCenter5 Actual: 100000 | Input preserved: True | PASS

Summary: 70/70 checks passed.
```

</details>
