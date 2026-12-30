# LeetCode 2053｜陣列中第 K 個只出現一次的字串

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)](https://dotnet.microsoft.com/)
[![Language](https://img.shields.io/badge/language-C%23-239120)](https://learn.microsoft.com/dotnet/csharp/)

給定 `["d", "b", "c", "b", "c", "a"]`，第 2 個只出現一次的字串是哪一個？讀到第二項 `"b"` 時，還不能決定答案。後面又出現了一次 `"b"`，所以**兩個位置都要排除**。同理，排除兩個 `"c"` 之後，依序只剩下 `"d"` 和 `"a"`，答案是 `"a"`。

[Program.cs](./leetcode_2053/Program.cs) 用五種 C# 寫法解同一題。第一次練習建議先看字典計數，再觀察其他方法如何記住「哪些字串還有資格」。

## 快速導覽

[題目與範例](#題目與範例) · [解題思路](#解題思路) · [正向計數與倒數計數](#補充觀念正向計數與倒數計數) · [五種解法比較](#五種解法比較) · [時間下界](#時間下界) · [常見錯誤](#常見錯誤) · [測試與執行](#測試與執行)

| 解法 | 方法 | 主要觀察 |
| --- | --- | --- |
| [一、字典計數](#解法一-字典計數) | `KthDistinct` | 每個字串總共出現幾次？ |
| [二、暴力逐項比對](#解法二-暴力逐項比對) | `KthDistinctBruteForce` | 檢查某個候選字串時，何時可以提前停止？ |
| [三、雙 HashSet](#解法三-雙-hashset) | `KthDistinctHashSet` | 只記住哪些值重複過，夠不夠？ |
| [四、字典與布林陣列](#解法四-字典與布林陣列) | `KthDistinctIndex` | 如何直接標記符合條件的索引？ |
| [五、字典與雙向鏈結串列](#解法五-字典與雙向鏈結串列) | `KthDistinctLinkedList` | 如何在讀取資料的同時移除重複值，並保留順序？ |

## 題目與範例

[LeetCode 2053. Kth Distinct String in an Array](https://leetcode.com/problems/kth-distinct-string-in-an-array/description/)

給定字串陣列 `arr` 和整數 `k`，找出在整個陣列中**恰好出現一次**的完整字串。依照它們在原陣列中的順序，從 1 開始計算，回傳第 `k` 個。若符合條件的字串少於 `k` 個，回傳空字串 `""`。

| 官方範例 | `arr` | `k` | 只出現一次的字串（依原順序） | 回傳值 |
| --- | --- | ---: | --- | --- |
| 一 | `["d", "b", "c", "b", "c", "a"]` | 2 | `["d", "a"]` | `"a"` |
| 二 | `["aaa", "aa", "a"]` | 1 | `["aaa", "aa", "a"]` | `"aaa"` |
| 三 | `["a", "b", "a"]` | 3 | `["b"]` | `""` |

範例二的三個字串雖然都由字母 `a` 組成，長度卻不同，因此各自出現一次。範例三的 `k` 沒有超過陣列長度，但只有 `"b"` 符合條件，找不到第 3 個。

### 限制條件

- `1 ≤ k ≤ arr.Length ≤ 1000`
- `1 ≤ arr[i].Length ≤ 5`
- 每個字串只包含小寫英文字母。

以下以 `n` 表示陣列長度，`m` 表示不同字串的種類數。字串長度最多為 5，因此計算雜湊值和比較兩個字串的成本都視為常數。涉及字典或集合的時間分析採用平均情況。

## 解題思路

先把「去除重複」和「只出現一次」分開看。以範例一為例，兩種規則得到的第 2 個字串不同。

```text
原陣列                 d   b   c   b   c   a
每種值只保留第一次     d   b   c   ·   ·   a    → 第 2 個是 b
只保留出現一次的值     d   ·   ·   ·   ·   a    → 第 2 個是 a
```

解題時要回答兩個問題。首先，哪些字串只出現一次？其次，這些字串原本排在什麼位置？字典和集合適合判斷資格，原陣列、索引或鏈結串列可以保留順序。

五種解法都用正向計數。`k` 固定代表「要找第幾個」，`distinctCount` 從 0 開始，記錄「已經找到幾個」。每確認一個字串在整個陣列中只出現一次，就先加 1，再檢查 `distinctCount == k`。這樣第一個符合條件的字串就會得到順位 1。

### 出現次數與目標順位的差異

以範例一的 `["d", "b", "c", "b", "c", "a"]` 為例，`k = 2`。雖然 `"b"` 出現了 2 次，但這個 2 代表它重複了。要找第 2 個符合條件的字串，得先知道哪些字串只出現一次。

| 變數 | 回答的問題 | 何時更新 |
| --- | --- | --- |
| `frequency[value]` | 這個字串總共出現幾次？ | 解法一在第一輪逐次累加，第二輪查表 |
| `occurrenceCount` | 目前的候選字串已經比對到幾次？ | 解法二每換一個候選就歸零，找到第 2 次即可停止比對 |
| `distinctCount` | 到目前為止，已找到幾個只出現一次的字串？ | 五種解法都只在確認符合條件後加 1 |
| `k` | 要找第幾個？ | 全程固定為 2 |

跟著解法二逐項比對。每一列都從頭掃描陣列，只有 `occurrenceCount` 會重新從 0 開始，`distinctCount` 則接續上一列的結果。

| 索引 | 候選字串 | `occurrenceCount` | `distinctCount` | `k` | 判斷 |
| ---: | --- | --- | --- | ---: | --- |
| 0 | `"d"` | 0 → 1 | 0 → 1 | 2 | 只出現一次，排第 1 |
| 1 | `"b"` | 0 → 1 → 2 | 1 → 1 | 2 | 重複，跳過 |
| 2 | `"c"` | 0 → 1 → 2 | 1 → 1 | 2 | 重複，跳過 |
| 3 | `"b"` | 0 → 1 → 2 | 1 → 1 | 2 | 重複，跳過 |
| 4 | `"c"` | 0 → 1 → 2 | 1 → 1 | 2 | 重複，跳過 |
| 5 | `"a"` | 0 → 1 | 1 → 2 | 2 | 排第 2，回傳 `"a"` |

讀到 `"a"` 時，`occurrenceCount == 1` 表示它符合條件。把它算進去之後，`distinctCount == k` 才表示找到了目標順位。

## 解法一 字典計數

**`KthDistinct`** 用 `Dictionary<string, int>` 記錄完整次數。第一輪建立頻率表，第二輪依照 `arr` 的順序查表，只有次數等於 1 才計入順位。

### StringComparer.Ordinal 是什麼？可以省略嗎？

**本題可寫可不寫。** `Dictionary<string, int>` 判斷兩個字串是否為同一個 Key 時，預設就會區分大小寫。解法三的 `HashSet<string>` 判斷元素是否重複時也一樣。

`StringComparer.Ordinal` 是字串比較器。它會逐一比較兩個字串的 UTF-16 編碼單元，只有長度相同、每個位置的數值都相同，才視為相等。這種比較不受語言或地區設定影響。

以下兩種宣告擇一即可，判斷 Key 是否相同的結果一致。

```csharp
// 本題採用的寫法，使用預設比較器
Dictionary<string, int> frequency = new Dictionary<string, int>();

// 也可以明確指定比較器
// Dictionary<string, int> frequency = new Dictionary<string, int>(StringComparer.Ordinal);
```

題目限定輸入只有小寫英文字母。為了看出比較器的差異，假設額外加入大寫字母，試著統計 `["a", "A", "a"]`。

| 比較器 | 區分大小寫 | `"a"` 與 `"A"` 是否相同 | 統計結果 |
| --- | :---: | :---: | --- |
| 預設比較器 | 是 | 否 | `"a"` 2 次、`"A"` 1 次 |
| `StringComparer.Ordinal` | 是 | 否 | `"a"` 2 次、`"A"` 1 次 |
| `StringComparer.OrdinalIgnoreCase` | 否 | 是 | 合併計算，共 3 次 |

使用預設比較器或 `StringComparer.Ordinal` 時，只有 `"A"` 出現一次。若改用 `StringComparer.OrdinalIgnoreCase`，三個元素都算在同一個 Key 下，就沒有只出現一次的字串了。

### 虛擬碼

```text
建立空字典 frequency
依序讀取 arr 中的 value
    frequency[value] = 原次數（預設為 0）+ 1

distinctCount = 0
再次依序讀取 arr 中的 value
    若 frequency[value] 等於 1
        distinctCount 加 1
        若 distinctCount 等於 k，回傳 value
回傳 ""
```

### 範例演示

第一輪只更新目前字串的次數。表中的 0 表示該字串尚未加入字典。

| 讀入 | `d` | `b` | `c` | `a` |
| --- | ---: | ---: | ---: | ---: |
| `d` | 1 | 0 | 0 | 0 |
| `b` | 1 | 1 | 0 | 0 |
| `c` | 1 | 1 | 1 | 0 |
| `b` | 1 | 2 | 1 | 0 |
| `c` | 1 | 2 | 2 | 0 |
| `a` | 1 | 2 | 2 | 1 |

第二輪讀到 `d` 時，`distinctCount` 從 0 變成 1。中間四項的出現次數都是 2，全部略過。最後讀到 `a`，計數剛好到 2。

```csharp
if (frequency[value] == 1)
{
    distinctCount++;

    if (distinctCount == k)
    {
        return value;
    }
}
```

兩輪各至多讀取 `n` 項，平均時間為 **O(n)**。字典保存 `m` 筆資料，額外空間為 **O(m)**。這個方法容易驗證，也適合需要保留完整出現次數的情境。

## 解法二 暴力逐項比對

**`KthDistinctBruteForce`** 每次選定一個候選字串，從陣列開頭尋找所有相同的值。找到第二次就能確定候選字串不合格，內層迴圈可以立即停止。

### 虛擬碼

```text
distinctCount = 0
依序選取 arr 中的 candidate
    occurrenceCount = 0
    從頭逐項比對 candidate 與 arr 中的值
        若相同，occurrenceCount 加 1
        若 occurrenceCount 大於 1，結束內層迴圈
    若 occurrenceCount 等於 1
        distinctCount 加 1
        若 distinctCount 等於 k，回傳 candidate
回傳 ""
```

### 範例演示

外層索引決定候選字串，內層索引每次都從 0 開始。下表的索引範圍包含起點和終點。

| 外層索引 | 候選 | 內層掃描索引 | 相符的索引 | 結果 |
| ---: | --- | --- | --- | --- |
| 0 | `d` | 0～5 | 0 | 第 1 個 |
| 1 | `b` | 0～3 | 1、3 | 提前停止 |
| 2 | `c` | 0～4 | 2、4 | 提前停止 |
| 3 | `b` | 0～3 | 1、3 | 提前停止 |
| 4 | `c` | 0～4 | 2、4 | 提前停止 |
| 5 | `a` | 0～5 | 5 | 第 2 個，回傳 `"a"` |

以外層索引 3 的 `b` 為例，若只往右找，就會漏掉索引 1 的 `b`。從頭比對可同時涵蓋前面和後面的重複值。

```csharp
if (string.Equals(arr[candidateIndex], arr[comparisonIndex], StringComparison.Ordinal))
{
    occurrenceCount++;

    // 一旦確認至少重複一次，就不必繼續掃描剩餘元素。
    if (occurrenceCount > 1)
    {
        break;
    }
}
```

當所有字串都不同且 `k = n`，每個候選都要掃描 `n` 項，共進行 `n × n` 次比對，最壞時間為 **O(n²)**。只有索引和計數器，額外空間為 **O(1)**。適合練習從題意直接寫出解法，或在額外空間受限時使用。

## 解法三 雙 HashSet

**`KthDistinctHashSet`** 只需要區分「出現一次」和「至少出現兩次」。`seen` 保存讀過的所有值，`duplicates` 保存至少出現兩次的值。

### 虛擬碼

```text
建立空集合 seen 與 duplicates
依序讀取 arr 中的 value
    若 seen.Add(value) 回傳 false
        將 value 加入 duplicates

distinctCount = 0
再次依序讀取 arr 中的 value
    若 value 在 duplicates 中，略過
    distinctCount 加 1
    若 distinctCount 等於 k，回傳 value
回傳 ""
```

### 範例演示

`HashSet.Add` 成功加入新值時回傳 `true`。若集合中已有相同的值，就回傳 `false`，此時可以確定它已經重複。

```csharp
if (!seen.Add(value))
{
    duplicates.Add(value);
}
```

| 索引 | 讀入 | `seen.Add` | `seen` | `duplicates` |
| ---: | --- | --- | --- | --- |
| 0 | `d` | `true` | `{d}` | `{}` |
| 1 | `b` | `true` | `{d, b}` | `{}` |
| 2 | `c` | `true` | `{d, b, c}` | `{}` |
| 3 | `b` | `false` | `{d, b, c}` | `{b}` |
| 4 | `c` | `false` | `{d, b, c}` | `{b, c}` |
| 5 | `a` | `true` | `{d, b, c, a}` | `{b, c}` |

第二輪依照原陣列的順序走訪。遇到 `duplicates` 裡的字串就執行 `continue`，直接進入下一輪。**這一步要放在 `distinctCount++` 前面**，否則第一個 `"b"` 就會被誤算成第 2 個。

| 索引 | 字串 | 在 `duplicates` 中？ | `distinctCount` | `k` | 動作 |
| ---: | --- | --- | --- | ---: | --- |
| 0 | `"d"` | 否 | 0 → 1 | 2 | 第 1 個，繼續找 |
| 1 | `"b"` | 是 | 1 → 1 | 2 | 跳過 |
| 2 | `"c"` | 是 | 1 → 1 | 2 | 跳過 |
| 3 | `"b"` | 是 | 1 → 1 | 2 | 跳過 |
| 4 | `"c"` | 是 | 1 → 1 | 2 | 跳過 |
| 5 | `"a"` | 否 | 1 → 2 | 2 | 第 2 個，回傳 `"a"` |

兩輪掃描的平均時間為 **O(n)**。兩個集合各自最多保存 `m` 個值，額外空間為 **O(m)**。這種寫法直接表達了判重規則，但要維護兩個集合，也無法從中得知確切的重複次數。

## 解法四 字典與布林陣列

**`KthDistinctIndex`** 用 `firstIndex` 記住每個字串首次出現的位置，並用 `isUnique[i]` 標記索引 `i` 是否符合條件。新位置預設為 `false`，只有第一次遇到某個值才將對應位置設為 `true`。

### 虛擬碼

```text
建立空字典 firstIndex 和長度為 n 的布林陣列 isUnique
逐一讀取索引 i
    若 firstIndex 已記錄 arr[i] 的首次索引 index
        isUnique[index] = false
    否則
        firstIndex[arr[i]] = i
        isUnique[i] = true

distinctCount = 0
依序掃描 isUnique
    若 isUnique[i] 為 false，略過
    distinctCount 加 1
    若 distinctCount 等於 k，回傳 arr[i]
回傳 ""
```

### 範例演示

下圖用 `T` 表示 `true`，`F` 表示 `false`。每一列都是讀入該項之後，整個 `isUnique` 陣列的狀態。

```text
索引          0   1   2   3   4   5
arr           d   b   c   b   c   a
初始          F   F   F   F   F   F
讀入 d        T   F   F   F   F   F
讀入 b        T   T   F   F   F   F
讀入 c        T   T   T   F   F   F
讀入 b        T   F   T   F   F   F    清除索引 1
讀入 c        T   F   F   F   F   F    清除索引 2
讀入 a        T   F   F   F   F   T
```

讀到索引 3 的 `b` 時，`firstIndex["b"]` 是 1。此時要清除的是索引 1 的標記。索引 3 原本就是 `false`，因此兩個 `b` 都被排除。

```csharp
if (firstIndex.TryGetValue(arr[i], out int index))
{
    // 只有首次出現的位置可能為 true，後續位置保留預設的 false。
    isUnique[index] = false;
}
else
{
    firstIndex.Add(arr[i], i);
    isUnique[i] = true;
}
```

第二輪只有索引 0 和 5 的標記為 `true`。`distinctCount` 在索引 0 從 0 加到 1，在索引 5 加到 2，正好等於 `k`，因此回傳 `arr[5]`，也就是 `"a"`。

建表與讀取標記各需一輪，平均時間為 **O(n)**。字典佔用 `O(m)`，布林陣列佔用 `O(n)`，合計為 **O(n)**。這個方法省去第二輪的字串查詢，代價是即使有大量重複值，仍要配置 `n` 個標記。

## 解法五 字典與雙向鏈結串列

**`KthDistinctLinkedList`** 在讀取陣列時，讓 `uniqueList` 隨時保留「到目前為止只出現一次」的字串。新值加到尾端，重複值移除原節點，剩餘節點的相對順序自然保留下來。

字典 `nodes` 的值是可為空的 `LinkedListNode<string>?`，可分辨三種狀態。

| 讀入前的字典狀態 | 這次是第幾次出現 | 如何處理 |
| --- | --- | --- |
| 查無此鍵 | 第一次 | 加到串列尾端，記住節點 |
| 有鍵且指向節點 | 第二次 | 移除該節點，把字典的值改為 `null` |
| 有鍵且值為 `null` | 第三次以上 | 保持原狀 |

### 虛擬碼

```text
建立空字典 nodes 和空串列 uniqueList
依序讀取 arr 中的 value
    若 nodes 中沒有這個鍵
        nodes[value] = 新增到串列尾端的節點
    否則若 nodes[value] 仍指向節點
        從串列移除該節點
        nodes[value] = null

distinctCount = 0
從串列頭部依序讀取 value
    distinctCount 加 1
    若 distinctCount 等於 k，回傳 value
回傳 ""
```

### 範例演示

```text
索引   操作                 uniqueList
 0     尾端加入 d           [d]
 1     尾端加入 b           [d] ⇄ [b]
 2     尾端加入 c           [d] ⇄ [b] ⇄ [c]
 3     移除中間的 b         [d] ⇄ [c]
 4     移除尾端的 c         [d]
 5     尾端加入 a           [d] ⇄ [a]
```

讀完整個陣列後，串列中的每個節點都符合條件。走到 `"d"` 時，`distinctCount` 加到 1，走到 `"a"` 時加到 2，等於 `k`，因此回傳 `"a"`。如果此時又讀到一個 `b`，字典仍然保有 `"b"` 這個鍵，值為 `null`，所以不會把它加回串列。

```csharp
if (!nodes.TryGetValue(value, out LinkedListNode<string>? node))
{
    nodes[value] = uniqueList.AddLast(value);
}
else if (node != null)
{
    uniqueList.Remove(node);
    // 保留鍵並用 null 表示已重複，避免第三次出現時又被當成新字串。
    nodes[value] = null;
}
```

### 為什麼字典要保存節點？

- `uniqueList.Remove(value)` 要從頭尋找相符的值，最壞要走訪 `m` 個節點，時間為 `O(m)`。
- `uniqueList.Remove(node)` 已經取得要移除的節點，只需調整相鄰節點的連結，時間為 `O(1)`。

這也是 **LRU Cache** 常用的組合。字典負責定位節點，雙向鏈結串列負責維持順序。LRU 會在存取後移動節點來更新使用順序，本題則在第二次遇到相同字串時移除節點。

原陣列只需讀一次，之後最多走訪 `k` 個節點，平均時間為 **O(n + k) = O(n)**。字典與串列各自最多保存 `m` 筆資料，額外空間為 **O(m)**。這個方法適合理解如何逐筆維護候選順序，但需要配置節點，且必須讀完輸入才能確定最終答案。

## 補充觀念：正向計數與倒數計數

同樣要找第 2 個只出現一次的字串，讀到 `"a"` 時，可以用兩種方式描述進度。

- **正向計數**問「已經找到幾個？」找到 2 個，正好達到目標。
- **倒數計數**問「還差幾個？」還差 0 個，代表剛好找齊。

### 為什麼倒數到 0 就回傳？

先把範例一中重複的 `"b"` 和 `"c"` 排除，只看會改變計數的兩個字串。

```text
                    "d"       "a"
distinctCount   0 ------> 1 ------> 2
k (倒數)        2 ------> 1 ------> 0
```

| 進度 | 正向的 `distinctCount` | 倒數的 `k` | 剩餘數量的算法 |
| --- | ---: | ---: | --- |
| 開始 | 0 | 2 | 2 − 0 = 2 |
| 找到 `"d"` | 1 | 1 | 2 − 1 = 1 |
| 找到 `"a"` | 2 | 0 | 2 − 2 = 0 |

**剩餘數量 = 原始目標順位 − 已找到的數量**。讀到 `"a"` 前還差 1 個，算入 `"a"` 後剛好剩 0 個，所以要回傳當前的 `"a"`。如果這時才去找下一個，就會多走一個順位。

### C# 寫法對照

以下都接在解法三建立好 `duplicates` 之後。兩種寫法都先跳過重複值，差別在於如何記錄進度。

**正向計數（專案採用）**

```csharp
int distinctCount = 0;

foreach (string value in arr)
{
    if (duplicates.Contains(value))
    {
        continue;
    }

    distinctCount++;
    if (distinctCount == k)
    {
        return value;
    }
}

return string.Empty;
```

**倒數計數（替代寫法）**

```csharp
foreach (string value in arr)
{
    if (duplicates.Contains(value))
    {
        continue;
    }

    k--;
    if (k == 0)
    {
        return value;
    }
}

return string.Empty;
```

### 什麼時候判斷 1，什麼時候判斷 0？

以 `k = 1` 為例，第一個合格字串就是答案。上面的寫法先執行 `k--`，因此判斷時已經從 1 變成 0。如果想在減之前判斷，可以把迴圈中通過判重後的部分改成下面這段。

```csharp
if (k == 1)
{
    return value;
}

k--;
```

兩者都會回傳第一個合格字串。若先減再判斷 `k == 1`，就會錯過這個答案。

### 找不到第 k 個時會怎樣？

沿用範例一，把目標改為第 3 個。讀完 `"d"` 和 `"a"` 後，正向計數只到 2，倒數則剩 1。兩種寫法都會走完整個陣列，最後回傳 `string.Empty`。

| 比較項目 | 正向計數 | 倒數計數 |
| --- | --- | --- |
| 閱讀與除錯 | 可直接比較目前順位與原始目標 | 可直接看出還差幾個 |
| 額外變數 | 多一個 `distinctCount`，保留 `k` | 直接修改方法內的 `k` |
| 適用情境 | 尋找第幾個符合條件的元素 | 追蹤剩餘次數或名額 |

每次更新計數都只需 **O(1)** 時間，計數本身也只需 **O(1)** 空間。兩種寫法不影響各解法的整體複雜度。

## 五種解法比較

| 解法 | 時間 | 額外空間 | 如何保留順序 | 適合的情境 |
| --- | --- | --- | --- | --- |
| 字典計數 | 平均 O(n) | O(m) | 第二輪讀原陣列 | 一般解題，或還要查詢次數 |
| 暴力逐項比對 | 最壞 O(n²) | O(1) | 外層依序選取候選 | 額外空間受限 |
| 雙 HashSet | 平均 O(n) | O(m) | 第二輪讀原陣列 | 練習集合判重 |
| 字典與布林陣列 | 平均 O(n) | O(n) | 依索引讀取標記 | 希望第二輪省去字串查詢 |
| 字典與雙向鏈結串列 | 平均 O(n) | O(m) | 串列保留候選順序 | 希望只讀一次原始輸入 |

**一般解題推薦 `KthDistinct`。** 它只維護一個字典，計數和順位分開處理。若想練習不同的資料結構，可以對照解法三如何辨識重複、解法四如何取消標記，以及解法五如何直接移除節點。

平均時間同為 O(n) 的方法，仍有不同的雜湊查詢次數、陣列配置與節點配置成本。這裡比較的是演算法的成長趨勢，沒有進行執行時間排名。

## 時間下界

即使 `k = 1`，最後一個值也可能改變答案。

| `arr` | 只出現一次的字串 | 第 1 個 |
| --- | --- | --- |
| `["a", "b", "c", "d", "e"]` | `["a", "b", "c", "d", "e"]` | `"a"` |
| `["a", "b", "c", "d", "a"]` | `["b", "c", "d"]` | `"b"` |

更一般地說，假設第一項是 `"a"`，其餘位置都是 `"b"`，且 `n ≥ 3`。若演算法跳過後面任一位置，該位置就可能藏著第二個 `"a"`。兩種輸入在已讀位置上完全相同，但答案會改變。因此最壞情況至少要檢查 `n - 1` 個位置，時間下界為 **Ω(n)**。

這也解釋了為什麼掃描兩輪仍然是線性時間。即使讀滿兩輪，`2n` 的成長速度仍與 `n` 同階。

## 常見錯誤

| 寫法 | 會發生什麼事 | 修正方式 |
| --- | --- | --- |
| 直接使用 LINQ 的 `Distinct()` 再取第 `k` 個 | 範例一會保留一個 `b` 和一個 `c` | 排除所有出現至少兩次的值 |
| 第一次遇到某值就算入最終順位 | `["a", "b", "c", "a"]` 的第一個 `a` 會在最後失去資格 | 確認只出現一次後再計入順位 |
| 排序或依賴雜湊集合的列舉順序 | 範例一若依字母排序，`a` 會排到 `d` 前面 | 依原始索引或候選串列取值 |
| 第二次出現就刪除 `nodes` 的鍵 | `["a", "a", "a", "b"]` 的第三個 `a` 會被重新加入 | 留下鍵並將節點設為 `null` |

## 測試與執行

### 測試案例

`Main` 將 9 組案例交給 `RunCase`。每組都用同一份輸入和預先指定的答案檢查 5 種解法，共 45 項檢查。下表列出前三組官方範例以外的 6 組案例。

| 檢查重點 | `arr` | `k` | 預期回傳值 |
| --- | --- | ---: | --- |
| 只有一個字串 | `["only"]` | 1 | `"only"` |
| 全部重複 | `["x", "x", "y", "y"]` | 1 | `""` |
| 保留原始順序 | `["x", "y", "x", "z", "w", "z"]` | 2 | `"w"` |
| 同一字串出現三次 | `["a", "a", "a", "b"]` | 1 | `"b"` |
| 最後才發現首項重複 | `["a", "b", "c", "a"]` | 1 | `"b"` |
| `k` 等於陣列長度 | `["z", "a", "m"]` | 3 | `"m"` |

### 專案結構與執行方式

```text
leetcode_2053/
├── README.md
├── docs/
│   └── readme-template.md
├── leetcode_2053.sln
└── leetcode_2053/
    ├── leetcode_2053.csproj
    └── Program.cs
```

安裝支援 `net10.0` 的 .NET SDK，從含有 `leetcode_2053.sln` 的目錄執行以下指令。

```powershell
dotnet restore leetcode_2053/leetcode_2053.csproj
dotnet build leetcode_2053/leetcode_2053.csproj --nologo
dotnet run --no-build --project leetcode_2053/leetcode_2053.csproj
```

### 實際執行結果

以下節錄官方範例一的完整輸出。每個方法都會列出預期值、實際值及比對結果。

```text
Case: 官方範例一
Input: arr = ["d", "b", "c", "b", "c", "a"], k = 2
KthDistinct:
  Expected: "a"
  Actual:   "a"
  Result:   PASS
KthDistinctBruteForce:
  Expected: "a"
  Actual:   "a"
  Result:   PASS
KthDistinctHashSet:
  Expected: "a"
  Actual:   "a"
  Result:   PASS
KthDistinctIndex:
  Expected: "a"
  Actual:   "a"
  Result:   PASS
KthDistinctLinkedList:
  Expected: "a"
  Actual:   "a"
  Result:   PASS
```

全部案例跑完後，程式印出總結。若任何一項失敗，程式會以結束碼 `1` 結束。

```text
Summary: 45/45 checks passed.
```
