# LeetCode 1768：交替合併字串

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)](https://dotnet.microsoft.com/)
[![Language](https://img.shields.io/badge/Language-C%23-239120)](https://learn.microsoft.com/dotnet/csharp/)
[![Difficulty](https://img.shields.io/badge/Difficulty-Easy-00AF9B)](https://leetcode.com/problems/merge-strings-alternately/)

這是一個以 .NET 10 Console App 實作的教學專案，示範如何從第一個字串開始，依序交替取出兩個字串的字元，並在其中一個字串先用完時，將另一個字串剩餘的字元接到結果尾端。

## 快速連結

- [題目說明](#題目說明)
- [限制條件](#限制條件)
- [解題概念與出發點](#解題概念與出發點)
- [解法一：共同長度後追加尾端](#解法一共同長度後追加尾端)
- [解法二：共用索引與單一迴圈](#解法二共用索引與單一迴圈)
- [兩種解法比較](#兩種解法比較)
- [建置與執行](#建置與執行)
- [實際執行結果](#實際執行結果)

## 題目說明

給定兩個字串 `word1` 與 `word2`，從 `word1` 開始輪流取出一個字元，組成新的字串。

若其中一個字串較長，在另一個字串的字元全部使用完畢後，必須將較長字串尚未使用的字元依原順序附加到結果尾端。

### 官方範例

| 範例 | `word1` | `word2` | 輸出 | 說明 |
| --- | --- | --- | --- | --- |
| 1 | `"abc"` | `"pqr"` | `"apbqcr"` | 兩字串等長，全程成對交替加入 |
| 2 | `"ab"` | `"pqrs"` | `"apbqrs"` | 交替加入 `a、p、b、q` 後，補上 `word2` 的 `rs` |
| 3 | `"abcd"` | `"pq"` | `"apbqcd"` | 交替加入 `a、p、b、q` 後，補上 `word1` 的 `cd` |

題目連結：[LeetCode 1768. Merge Strings Alternately](https://leetcode.com/problems/merge-strings-alternately/description/)

## 限制條件

官方題目限制如下：

- `1 <= word1.length, word2.length <= 100`
- `word1` 與 `word2` 僅由小寫英文字母組成。

本專案的兩個方法遵循 C# nullable contract，預期輸入為非 `null` 字串，不另外處理 `null`。Console acceptance harness 額外加入其中一個字串為空字串的案例；這是用來驗證方法在官方範圍外仍能自然處理邊界輸入，不代表題目本身允許長度為 0。

## 解題概念與出發點

設 `m = word1.Length`、`n = word2.Length`。無論兩個字串長度是否相同，合併過程都必須維持以下規則：

1. 只要兩個字串在目前位置都還有字元，就先加入 `word1` 的字元，再加入 `word2` 的字元。
2. 每個輸入字元恰好被加入一次，原本在各自字串中的順序不能改變。
3. 當其中一個字串先用完時，另一個字串的剩餘部分直接依序接到尾端。
4. 最終結果長度必定為 `m + n`。

### 為什麼使用 `StringBuilder`

C# 的 `string` 是不可變物件。若在迴圈中反覆使用 `result += character`，每次串接都可能建立新的字串並複製既有內容。兩種解法都先以 `m + n` 作為 `StringBuilder` 容量，再逐字加入結果，能清楚表達演算法並避免不必要的中間字串。

## 解法一：共同長度後追加尾端

### 1. 解題思路與出發點

以 `word1 = "ab"`、`word2 = "pqrs"` 為例，先把兩個字串按索引對齊。每一欄都能取出一對字元嗎？

```text
索引       0   1  │  2   3
word1      a   b  │
word2      p   q  │  r   s
                  │
合併順序   ap  bq  │  rs
```

前兩欄都有一對字元，可以先取上方、再取下方，得到 `"apbq"`。從索引 `2` 開始，只剩下方的 `"rs"`，直接接到尾端就得到 `"apbqrs"`。

這條分界線把合併分成兩個階段。**先算出能交替幾輪，再從同一個位置接上剩餘字元。** 程式用 `commonLength` 記錄這個分界。

### 2. 完整程式碼

以下是 [Program.cs](leetcode_1768/Program.cs) 中的解法一，使用 `System.Text` 的 `StringBuilder`。

```csharp
public static string MergeAlternately(string word1, string word2)
{
    int n1 = word1.Length;
    int n2 = word2.Length;
    int commonLength = Math.Min(n1, n2);
    StringBuilder result = new StringBuilder(n1 + n2);

    // 在共同長度內，每一輪固定先放 word1，再放 word2，維持題目要求的交替順序。
    for (int i = 0; i < commonLength; i++)
    {
        result.Append(word1[i]);
        result.Append(word2[i]);
    }

    // 共同區段結束後，只會有其中一個字串仍有字元，直接附加其完整尾端。
    if (n1 > commonLength)
    {
        result.Append(word1, commonLength, n1 - commonLength);
    }

    if (n2 > commonLength)
    {
        result.Append(word2, commonLength, n2 - commonLength);
    }

    return result.ToString();
}
```

### 3. 取得兩個字串的長度

程式中的 `n1`、`n2` 分別對應前文的 `m`、`n`。C# 字串索引從 `0` 開始，因此最後一個合法索引比長度小 1。

| 字串 | 長度 | 合法索引 | 最後一個字元 |
| --- | --- | --- | --- |
| `word1 = "ab"` | `n1 = 2` | `0, 1` | `word1[1] = 'b'` |
| `word2 = "pqrs"` | `n2 = 4` | `0, 1, 2, 3` | `word2[3] = 's'` |

### 4. 為什麼使用 Math.Min？

每一輪都會讀取 `word1[i]` 和 `word2[i]`，所以 `i` 必須同時滿足 `i < n1` 和 `i < n2`。只要取兩個長度的較小值，就能把這兩個條件合併成一個。

```csharp
int commonLength = Math.Min(n1, n2);
```

範例中 `Math.Min(2, 4) = 2`，可成對讀取的索引是 `0` 和 `1`。「共同」指兩邊都能讀取的索引範圍，即使 `'a'` 和 `'p'` 不同，也能配成一對。

如果只把上限改成 `Math.Max(2, 4) = 4`，原迴圈就會在 `i = 2` 時讀取不存在的 `word1[2]`，拋出 `IndexOutOfRangeException`。這也解釋了解法二為何需要在每次讀取前分別檢查索引。

### 5. 建立 StringBuilder

```csharp
StringBuilder result = new StringBuilder(n1 + n2);
```

每個輸入字元都會保留一次，所以可以預先配置 `2 + 4 = 6` 個字元的容量。**`Capacity` 表示目前可容納的字元數，`Length` 表示已經寫入的字元數。** 預留容量不會在結果中插入空白。

| 時機 | `Capacity` | `Length` | 內容 |
| --- | ---: | ---: | --- |
| 剛建立 | 6 | 0 | `""` |
| 加入第一對 | 6 | 2 | `"ap"` |
| 加入第二對 | 6 | 4 | `"apbq"` |
| 補完尾端 | 6 | 6 | `"apbqrs"` |

### 6. 第一階段：交替合併共同區段

```csharp
for (int i = 0; i < commonLength; i++)
{
    result.Append(word1[i]);
    result.Append(word2[i]);
}
```

每輪開始時，兩個字串都剛好用掉 `i` 個字元，所以下一個要讀取的位置都是 `i`。先執行第一行 `Append` 再執行第二行，就能保證每一對都從 `word1` 開始。

| `i` | 條件 | 加入 `word1[i]` 後 | 加入 `word2[i]` 後 |
| ---: | --- | --- | --- |
| 0 | `0 < 2` 成立 | `"a"` | `"ap"` |
| 1 | `1 < 2` 成立 | `"apb"` | `"apbq"` |
| 2 | `2 < 2` 不成立 | 離開迴圈 | 保留 `"apbq"` |

最後一對的索引是 `commonLength - 1`。若寫成 `i <= commonLength`，就會多跑一輪，嘗試讀取 `word1[2]`。

迴圈結束後，每個字串都已用掉 `commonLength` 個字元，結果長度是 `2 * commonLength`。此時結果已寫入 **4** 個字元，但讀取 `word2` 要從索引 **2** 繼續，因為前面只有兩個字元來自 `word2`。

### 7. 第二階段：補上較長字串的剩餘字元

用各字串的總長度減去已使用的數量，就能知道還剩多少。當 `n1 > commonLength` 時，第一個字串還有剩餘字元。第二個字串也用相同方式判斷。

| 情況 | `commonLength` | 第一個 `if` | 第二個 `if` | 動作 |
| --- | ---: | --- | --- | --- |
| 等長 | 3 | `3 > 3` 為假 | `3 > 3` 為假 | 都跳過 |
| `word1` 較長 | 2 | `4 > 2` 為真 | `2 > 2` 為假 | 補上 `word1` 的尾端 |
| `word2` 較長 | 2 | `2 > 2` 為假 | `4 > 2` 為真 | 補上 `word2` 的尾端 |

因為 `commonLength` 取兩者的最小值，至少有一個長度等於它，所以**兩個 `if` 最多只會有一個成立**。第二個條件也可以寫成 `else if`。

若其中一個字串為空，`commonLength = 0`，迴圈會直接跳過，另一個字串從索引 `0` 起整段加入。這也解釋了專案額外的空字串測試。

### 8. 深入理解 Append 的三個參數

```csharp
result.Append(word2, commonLength, n2 - commonLength);
```

這裡使用 `Append(value, startIndex, count)`。把範例的數值代入，就能看出每個參數的用途。

| 參數 | 程式中的值 | 代入後 | 意義 |
| --- | --- | --- | --- |
| `value` | `word2` | `"pqrs"` | 從哪個字串讀取 |
| `startIndex` | `commonLength` | `2` | 第一個尚未使用的索引 |
| `count` | `n2 - commonLength` | `4 - 2 = 2` | 還要讀取幾個字元 |

`Append("pqrs", 2, 2)` 會讀取索引 `2` 和 `3`，把 `"rs"` 加到 `"apbq"` 後面。這裡兩個數字剛好相同，換個更長的字串就能看出差別。

```text
word1 = "ab"     word2 = "pqrstuv"

索引       0   1  │  2   3   4   5   6
word2      p   q  │  r   s   t   u   v
                     ↑               ↑
                  起點 2          最後索引 6
```

此時 `Append("pqrstuv", 2, 5)` 從索引 `2` 開始，讀取 `7 - 2 = 5` 個字元。**第三個參數是數量**，最後讀到的索引是 `2 + 5 - 1 = 6`。結果為 `"apbq" + "rstuv" = "apbqrstuv"`。

以下三種寫法都能追加同一段尾端，實作採用第一種。

| 寫法 | 如何取得尾端 |
| --- | --- |
| `result.Append(word2, commonLength, n2 - commonLength)` | 直接從來源字串複製指定區段，無須建立中間子字串 |
| `result.Append(word2.Substring(commonLength))` | 先取得從起點到結尾的子字串，再追加 |
| `result.Append(word2[commonLength..])` | 用範圍語法取得子字串，再追加 |

### 9. 回傳合併結果

`result` 是可修改的 `StringBuilder`，方法宣告的回傳型別則是 `string`。`return result.ToString();` 會將累積的內容複製到結果字串中，兩個輸入字串都維持原樣。

### 10. 完整追蹤三個官方範例


#### 範例 1：`word1 = "abc"`、`word2 = "pqr"`

| 步驟 | 條件與動作 | 累積結果 |
| --- | --- | --- |
| 初始化 | `n1 = 3`、`n2 = 3`、`commonLength = 3` | `""` |
| `i = 0` | `0 < 3` 成立，加入 `a`、`p` | `"ap"` |
| `i = 1` | `1 < 3` 成立，加入 `b`、`q` | `"apbq"` |
| `i = 2` | `2 < 3` 成立，加入 `c`、`r` | `"apbqcr"` |
| `i = 3` | `3 < 3` 不成立，離開迴圈 | `"apbqcr"` |
| 檢查 `word1` | `3 > 3` 不成立，跳過 | `"apbqcr"` |
| 檢查 `word2` | `3 > 3` 不成立，跳過 | `"apbqcr"` |
| 回傳 | `result.ToString()` | `"apbqcr"` |

#### 範例 2：`word1 = "ab"`、`word2 = "pqrs"`

| 步驟 | 條件與動作 | 累積結果 |
| --- | --- | --- |
| 初始化 | `n1 = 2`、`n2 = 4`、`commonLength = 2` | `""` |
| `i = 0` | `0 < 2` 成立，加入 `a`、`p` | `"ap"` |
| `i = 1` | `1 < 2` 成立，加入 `b`、`q` | `"apbq"` |
| `i = 2` | `2 < 2` 不成立，離開迴圈 | `"apbq"` |
| 檢查 `word1` | `2 > 2` 不成立，跳過 | `"apbq"` |
| 檢查 `word2` | `4 > 2` 成立，執行 `Append("pqrs", 2, 2)` 補上 `"rs"` | `"apbqrs"` |
| 回傳 | `result.ToString()` | `"apbqrs"` |

#### 範例 3：`word1 = "abcd"`、`word2 = "pq"`

| 步驟 | 條件與動作 | 累積結果 |
| --- | --- | --- |
| 初始化 | `n1 = 4`、`n2 = 2`、`commonLength = 2` | `""` |
| `i = 0` | `0 < 2` 成立，加入 `a`、`p` | `"ap"` |
| `i = 1` | `1 < 2` 成立，加入 `b`、`q` | `"apbq"` |
| `i = 2` | `2 < 2` 不成立，離開迴圈 | `"apbq"` |
| 檢查 `word1` | `4 > 2` 成立，執行 `Append("abcd", 2, 2)` 補上 `"cd"` | `"apbqcd"` |
| 檢查 `word2` | `2 > 2` 不成立，跳過 | `"apbqcd"` |
| 回傳 | `result.ToString()` | `"apbqcd"` |

### 11. 時間與空間複雜度

設 `m = n1`、`n = n2`、`k = min(m, n)`。前面交替加入 `k` 對字元，後面要補的數量等於兩個字串的長度差。

```text
加入的字元總數 = 2 × k + |m - n|
               = 2 × min(m, n) + |m - n|
               = m + n
```

即使只呼叫一次 `Append` 來補尾端，複製時間仍隨尾端長度增加。最後 `ToString()` 再複製 `m + n` 個字元，總時間仍為 **O(m + n)**。

| 空間用途 | 複雜度 |
| --- | --- |
| 長度與索引變數 | `O(1)` |
| `StringBuilder` 緩衝區 | `O(m + n)` |
| 回傳的字串 | `O(m + n)` |

整體空間為 **O(m + n)**。即使排除回傳字串，仍需計入 `StringBuilder` 的緩衝區，因此輔助空間也是 **O(m + n)**。

### 12. 解法流程圖與核心觀念總結

```mermaid
flowchart TD
    A["取得 n1、n2，建立容量為 n1 + n2 的 StringBuilder"] --> B["k = min(n1, n2)，i = 0"]
    B --> C{"i < k？"}
    C -->|是| D["先加入 word1[i]，再加入 word2[i]，i 加 1"]
    D --> C
    C -->|否| E{"n1 > k？"}
    E -->|是| F["從 word1 的索引 k 追加 n1 - k 個字元"]
    E -->|否| G{"n2 > k？"}
    F --> G
    G -->|是| H["從 word2 的索引 k 追加 n2 - k 個字元"]
    G -->|否| I["回傳 result.ToString()"]
    H --> I
```

圖中的 `k` 就是 `commonLength`。同一個數值在合併過程中有三個用途。

| 要回答的問題 | 答案 |
| --- | --- |
| 可以交替幾輪？ | `k = Math.Min(n1, n2)` 輪 |
| 交替完成後，每個字串用掉幾個字元？ | 各用掉 `k` 個，合計 `2 * k` 個 |
| 較長字串的尾端從哪裡開始、要取幾個？ | 從索引 `k` 開始，取 `該字串長度 - k` 個 |

## 解法二：共用索引與單一迴圈

### 1. 解題思路與出發點

把 `word1 = "ab"` 和 `word2 = "pqrs"` 按索引對齊。解法一在索引 `2` 處把問題分成兩段。解法二可以從頭到尾都用同一條規則：**每輪讀一欄，先看上方，再看下方，有字元就加入。**

```text
索引 i      0    1    2    3
word1       a    b    ·    ·
word2       p    q    r    s
每輪加入    ap   bq   r    s
```

圖中的 `·` 表示該位置沒有字元，程式會跳過它。把四輪的結果接起來，就是 `"ap" + "bq" + "r" + "s" = "apbqrs"`。

### 2. 完整程式碼

以下是 [Program.cs](leetcode_1768/Program.cs) 中的 `MergeAlternately2`，使用 `System.Text` 的 `StringBuilder`。

```csharp
public static string MergeAlternately2(string word1, string word2)
{
    StringBuilder result = new StringBuilder(word1.Length + word2.Length);
    int maxLength = Math.Max(word1.Length, word2.Length);

    // 以相同索引檢查兩個字串；較短字串用盡後，另一個字串會在後續輪次繼續追加。
    for (int i = 0; i < maxLength; i++)
    {
        if (i < word1.Length)
        {
            result.Append(word1[i]);
        }

        if (i < word2.Length)
        {
            result.Append(word2[i]);
        }
    }

    return result.ToString();
}
```

### 3. 建立 StringBuilder

```csharp
StringBuilder result = new StringBuilder(word1.Length + word2.Length);
```

設 `m = word1.Length`、`n = word2.Length`。每個字元都會保留一次，所以預留 `m + n` 個字元的容量。範例中 `Capacity` 為 `2 + 4 = 6`，剛建立時 `Length` 仍為 `0`。每次加入一個字元，`Length` 才增加 `1`。使用緩衝區的原因見[為什麼使用 StringBuilder](#為什麼使用-stringbuilder)。

### 4. 為什麼使用 Math.Max？

```csharp
int maxLength = Math.Max(word1.Length, word2.Length);
```

**結果有幾個字元，和迴圈要走幾輪，是兩個不同的問題。** 一輪可以加入一個或兩個字元。只要走完較長字串的每一欄，就能讀完兩個字串。

| 迴圈上限 | 走訪的索引 | 只執行這個迴圈的結果 |
| --- | --- | --- |
| `Math.Min(2, 4) = 2` | `0, 1` | `"apbq"`，還需另外補上 `"rs"` |
| `Math.Max(2, 4) = 4` | `0, 1, 2, 3` | `"apbqrs"`，已包含所有字元 |

### 5. 為什麼只需要一個索引 i？

```csharp
for (int i = 0; i < maxLength; i++)
```

兩個字串都有字元時，每輪各取一個，下一輪要讀的位置也就相同。當其中一個字串用完，另一個字串仍按原來的索引繼續往後讀。

```text
i = 0    [a] b  ·  ·      [p] q  r  s      → "ap"
i = 1     a [b] ·  ·       p [q] r  s      → "apbq"
i = 2     a  b [·] ·       p  q [r] s      → "apbqr"
i = 3     a  b  · [·]      p  q  r [s]     → "apbqrs"
```

注意 `i` 表示**目前要檢查的輸入欄位**。第三輪開始時，`result.Length` 已經是 `4`，但其中只有 `p` 和 `q` 來自 `word2`，所以下一個要讀的是 `word2[2]`。

### 6. 分別檢查兩個字串的索引

`i < maxLength` 只能保證至少還有一個字串可讀。要安全地讀取某個字串，還得先檢查它自己的長度。

```csharp
if (i < word1.Length)
{
    result.Append(word1[i]);
}

if (i < word2.Length)
{
    result.Append(word2[i]);
}
```

`"ab"` 的長度是 `2`，合法索引只有 `0` 和 `1`。當 `i = 2`，第一個條件 `2 < 2` 為假，程式會跳過整個區塊，根本不會讀取 `word1[2]`。第二個條件 `2 < 4` 仍為真，所以可以讀取 `word2[2]`，加入 `r`。

若把第一個條件改成 `i <= word1.Length`，`2 <= 2` 就會成立。此時存取 `word1[2]` 會拋出 `IndexOutOfRangeException`。第二個條件也要遵守相同的索引規則。

### 7. 為什麼使用兩個獨立的 if？

第一個 `if` 決定要不要加入 `word1[i]`。無論判斷結果如何，接下來都要檢查 `word2[i]`。兩段程式的先後順序保證每一對都從 `word1` 開始。

| `i < m` | `i < n` | 這一輪的動作 |
| --- | --- | --- |
| 真 | 真 | 先加入 `word1[i]`，再加入 `word2[i]` |
| 真 | 假 | 只加入 `word1[i]` |
| 假 | 真 | 只加入 `word2[i]` |
| 假 | 假 | 外層迴圈已結束，不會進入這一輪 |

如果把第二個 `if` 改成 `else if`，會發生什麼事？

```csharp
// 錯誤示範：第一個條件成立時，第二個條件就不會被檢查。
if (i < word1.Length)
{
    result.Append(word1[i]);
}
else if (i < word2.Length)
{
    result.Append(word2[i]);
}
```

| `i` | 第一個 `if` | `else if` | 錯誤寫法的累積結果 |
| ---: | --- | --- | --- |
| 0 | 加入 `a` | 未檢查，漏掉 `p` | `"a"` |
| 1 | 加入 `b` | 未檢查，漏掉 `q` | `"ab"` |
| 2 | 跳過 | 加入 `r` | `"abr"` |
| 3 | 跳過 | 加入 `s` | `"abrs"` |

前兩輪結束後，`i` 已經前進到 `2`，再也沒有機會回頭讀取 `p` 和 `q`。解法一第 7 節可以使用 `else if`，因為共同區段已經處理完，最多只剩一邊有尾端。解法二處理共同區段時，兩個條件會同時成立。

### 8. 如何自然處理剩餘字元？

回到兩個獨立 `if` 的正確寫法。前兩輪得到 `"apbq"`，接下來仍沿用相同的判斷。

- `i = 2` 時，`2 < 2` 為假，`2 < 4` 為真，只加入 `r`，得到 `"apbqr"`。
- `i = 3` 時，`3 < 2` 為假，`3 < 4` 為真，只加入 `s`，得到 `"apbqrs"`。
- `i = 4` 時，外層條件 `4 < 4` 為假，直接離開迴圈。

為什麼不會有一輪兩邊都跳過？以下兩個條件等價。

```csharp
i < Math.Max(m, n)
i < m || i < n
```

只要 `i` 小於其中一個長度，就一定小於較大的長度。反過來，若 `i` 已經大於或等於兩個長度，迴圈就會停止。因此每輪至少加入一個字元，最後一輪結束時兩邊都已讀完。

專案也額外測試空字串。例如 `word1 = ""`、`word2 = "xyz"` 時，第一個條件從一開始就為假，第二個條件讓程式依序加入 `x`、`y`、`z`。若換成 `word2` 為空，則只有第一個條件會成立。

### 9. 回傳合併結果

```csharp
return result.ToString();
```

`result` 是可修改的 `StringBuilder`。`ToString()` 將累積的內容轉成方法宣告要回傳的 `string`，兩個輸入字串都維持原樣。

### 10. 完整追蹤三個官方範例

每張表都從空的 `result` 開始。「第一個判斷後」顯示同一輪中尚未檢查 `word2` 時的內容，方便觀察兩次 `Append` 的順序。

#### 範例 1：`word1 = "abc"`、`word2 = "pqr"`

初始化時，容量為 `6`，`maxLength = 3`。

| `i` | 第一個 `if` | 第一個判斷後 | 第二個 `if` | 累積結果 |
| ---: | --- | --- | --- | --- |
| 0 | `0 < 3`，加入 `a` | `"a"` | `0 < 3`，加入 `p` | `"ap"` |
| 1 | `1 < 3`，加入 `b` | `"apb"` | `1 < 3`，加入 `q` | `"apbq"` |
| 2 | `2 < 3`，加入 `c` | `"apbqc"` | `2 < 3`，加入 `r` | `"apbqcr"` |
| 3 | `3 < 3` 為假，離開迴圈 | — | — | `"apbqcr"` |

回傳 `"apbqcr"`。

#### 範例 2：`word1 = "ab"`、`word2 = "pqrs"`

初始化時，容量為 `6`，`maxLength = 4`。

| `i` | 第一個 `if` | 第一個判斷後 | 第二個 `if` | 累積結果 |
| ---: | --- | --- | --- | --- |
| 0 | `0 < 2`，加入 `a` | `"a"` | `0 < 4`，加入 `p` | `"ap"` |
| 1 | `1 < 2`，加入 `b` | `"apb"` | `1 < 4`，加入 `q` | `"apbq"` |
| 2 | `2 < 2`，跳過 | `"apbq"` | `2 < 4`，加入 `r` | `"apbqr"` |
| 3 | `3 < 2`，跳過 | `"apbqr"` | `3 < 4`，加入 `s` | `"apbqrs"` |
| 4 | `4 < 4` 為假，離開迴圈 | — | — | `"apbqrs"` |

回傳 `"apbqrs"`。

#### 範例 3：`word1 = "abcd"`、`word2 = "pq"`

初始化時，容量為 `6`，`maxLength = 4`。

| `i` | 第一個 `if` | 第一個判斷後 | 第二個 `if` | 累積結果 |
| ---: | --- | --- | --- | --- |
| 0 | `0 < 4`，加入 `a` | `"a"` | `0 < 2`，加入 `p` | `"ap"` |
| 1 | `1 < 4`，加入 `b` | `"apb"` | `1 < 2`，加入 `q` | `"apbq"` |
| 2 | `2 < 4`，加入 `c` | `"apbqc"` | `2 < 2`，跳過 | `"apbqc"` |
| 3 | `3 < 4`，加入 `d` | `"apbqcd"` | `3 < 2`，跳過 | `"apbqcd"` |
| 4 | `4 < 4` 為假，離開迴圈 | — | — | `"apbqcd"` |

回傳 `"apbqcd"`。

### 11. 時間與空間複雜度

迴圈走訪 `max(m, n)` 欄，每欄做兩次範圍判斷。`word1` 的每個合法索引恰好被讀取一次，`word2` 也一樣，所以總共呼叫 `m + n` 次 `Append(char)`。以範例 2 為例，四輪各加入 `2、2、1、1` 個字元，合計六個。

```text
max(m, n) ≤ m + n ≤ 2 × max(m, n)
```

兩個長度的總和介於較大長度的一倍與兩倍之間，因此 `O(max(m, n))` 和 `O(m + n)` 在這裡等價。計入最後 `ToString()` 複製的 `m + n` 個字元，總時間仍為 **O(m + n)**。

`i` 和 `maxLength` 只占 `O(1)` 空間。`StringBuilder` 緩衝區和回傳字串各占 `O(m + n)` 空間，因此即使排除回傳字串，輔助空間仍為 **O(m + n)**。

### 12. 解法流程圖與核心觀念總結

```mermaid
flowchart TD
    A["建立容量為 m + n 的 StringBuilder"] --> B["maxLength = max(m, n)，i = 0"]
    B --> C{"i < maxLength？"}
    C -->|是| D{"i < m？"}
    D -->|是| E["加入 word1[i]"]
    D -->|否| F{"i < n？"}
    E --> F
    F -->|是| G["加入 word2[i]"]
    F -->|否| H["i 加 1"]
    G --> H
    H --> C
    C -->|否| I["回傳 result.ToString()"]
```

| 要回答的問題 | 答案 |
| --- | --- |
| 要預留多少容量？ | `m + n`，每個輸入字元都會保留一次 |
| 要走幾輪？ | `max(m, n)`，走完較長字串的每一欄 |
| 每輪要讀哪裡？ | 用同一個 `i` 分別檢查兩個字串 |
| 如何維持交替順序？ | 先檢查 `word1`，接著一定檢查 `word2` |
| 尾端何時加入？ | 較短字串用完後，每輪只加入較長字串的一個字元 |

## 兩種解法比較

| 比較項目 | `MergeAlternately` | `MergeAlternately2` |
| --- | --- | --- |
| 核心概念 | 共同長度區段加上剩餘尾端 | 單一迴圈搭配範圍判斷 |
| 迴圈上限與執行輪數 | `Math.Min(m, n)` 輪 | `Math.Max(m, n)` 輪 |
| 索引安全性 | 共同長度保證兩邊都可讀 | 讀取前分別檢查各字串長度 |
| 每輪加入字元數 | 固定兩個 | 一個或兩個 |
| 兩個 `if` 能否同時成立 | 尾端判斷不會同時成立 | 共同區段內會同時成立 |
| 第二個 `if` 能否改為 `else if` | 可以 | 不可以，會漏掉配對的第二個字元 |
| 尾端處理 | 共同區段結束後一次追加 | 在後續迴圈中逐字追加 |
| 主要教學重點 | 問題分段、共同範圍、尾端切片 | 共用索引、索引邊界、統一流程 |
| 時間複雜度 | `O(m + n)` | `O(m + n)` |
| 空間複雜度 | `O(m + n)` | `O(m + n)` |
| 是否修改輸入 | 否 | 否 |

兩種方法的漸進複雜度相同，差異主要在流程表達。第一種把題目拆成容易觀察的兩個階段；第二種以邊界條件消除獨立的尾端處理階段。

## 測試設計

`Main` 以 6 組固定案例驗證兩種解法，共執行 12 次檢查：

| 案例 | `word1` | `word2` | 預期結果 | 驗證目的 |
| --- | --- | --- | --- | --- |
| Equal lengths | `"abc"` | `"pqr"` | `"apbqcr"` | 一般等長輸入 |
| Second word is longer | `"ab"` | `"pqrs"` | `"apbqrs"` | 第二個字串有剩餘字元 |
| First word is longer | `"abcd"` | `"pq"` | `"apbqcd"` | 第一個字串有剩餘字元 |
| Single-character words | `"a"` | `"z"` | `"az"` | 官方限制下的最小長度 |
| Empty first word | `""` | `"xyz"` | `"xyz"` | 延伸驗證第一個字串為空 |
| Empty second word | `"xyz"` | `""` | `"xyz"` | 延伸驗證第二個字串為空 |

每次檢查都輸出案例名稱、解法名稱、輸入、`Expected`、`Actual` 與 `PASS/FAIL`。只要任一檢查失敗，程式便將結束碼設為非 0，方便在終端或自動化環境中辨識失敗。

## 建置與執行

請從 repository 根目錄執行：

```bash
dotnet restore leetcode_1768/leetcode_1768.csproj
dotnet build leetcode_1768/leetcode_1768.csproj --nologo
dotnet run --no-build --project leetcode_1768/leetcode_1768.csproj
```

可使用以下命令確認格式與差異品質：

```bash
dotnet format leetcode_1768/leetcode_1768.csproj --verify-no-changes --no-restore
git diff --check
```

## 實際執行結果

以下內容來自完成建置後實際執行 `dotnet run --no-build --project leetcode_1768/leetcode_1768.csproj` 的輸出：

```text
Case: Equal lengths | Solution: MergeAlternately
Input: word1="abc", word2="pqr"
Expected: apbqcr
Actual: apbqcr
Result: PASS

Case: Equal lengths | Solution: MergeAlternately2
Input: word1="abc", word2="pqr"
Expected: apbqcr
Actual: apbqcr
Result: PASS

Case: Second word is longer | Solution: MergeAlternately
Input: word1="ab", word2="pqrs"
Expected: apbqrs
Actual: apbqrs
Result: PASS

Case: Second word is longer | Solution: MergeAlternately2
Input: word1="ab", word2="pqrs"
Expected: apbqrs
Actual: apbqrs
Result: PASS

Case: First word is longer | Solution: MergeAlternately
Input: word1="abcd", word2="pq"
Expected: apbqcd
Actual: apbqcd
Result: PASS

Case: First word is longer | Solution: MergeAlternately2
Input: word1="abcd", word2="pq"
Expected: apbqcd
Actual: apbqcd
Result: PASS

Case: Single-character words | Solution: MergeAlternately
Input: word1="a", word2="z"
Expected: az
Actual: az
Result: PASS

Case: Single-character words | Solution: MergeAlternately2
Input: word1="a", word2="z"
Expected: az
Actual: az
Result: PASS

Case: Empty first word | Solution: MergeAlternately
Input: word1="", word2="xyz"
Expected: xyz
Actual: xyz
Result: PASS

Case: Empty first word | Solution: MergeAlternately2
Input: word1="", word2="xyz"
Expected: xyz
Actual: xyz
Result: PASS

Case: Empty second word | Solution: MergeAlternately
Input: word1="xyz", word2=""
Expected: xyz
Actual: xyz
Result: PASS

Case: Empty second word | Solution: MergeAlternately2
Input: word1="xyz", word2=""
Expected: xyz
Actual: xyz
Result: PASS

Summary: 12/12 checks passed.
```

## 專案結構

```text
.
├── README.md
├── docs/
│   └── readme-template.md
├── leetcode_1768.sln
└── leetcode_1768/
    ├── leetcode_1768.csproj
    └── Program.cs
```