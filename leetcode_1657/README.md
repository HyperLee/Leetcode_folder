# LeetCode 1657 — 判定兩個字串是否接近

![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4)
![LeetCode 1657](https://img.shields.io/badge/LeetCode-1657-FFA116)

這個 .NET 10 主控台專案示範如何判斷兩個字串能否透過「任意交換字元位置」與「交換兩種既有字元的所有出現位置」互相轉換。專案保留兩種解法：Dictionary + 排序頻率，以及固定 26 格計數陣列。

- [題目說明](#題目說明)
- [解題概念與出發點](#解題概念與出發點)
- [解法一Dictionary--排序頻率](#解法一dictionary--排序頻率)
- [解法二26-格計數陣列](#解法二26-格計數陣列)
- [兩種解法比較](#兩種解法比較)
- [建置與執行](#建置與執行)

## 題目說明

給定兩個字串 `word1` 與 `word2`，可以不限次數使用以下操作：

1. 交換任意兩個既有字元的位置，例如 `abcde -> aecdb`。
2. 選擇兩個已存在的字元，交換它們在整個字串中的所有出現位置。例如在 `aacabb` 中交換 `a` 與 `b`，會得到 `bbcbaa`。

如果能透過這些操作把一個字串變成另一個字串，兩者就是「接近字串」，回傳 `true`；否則回傳 `false`。

題目連結：[1657. Determine if Two Strings Are Close](https://leetcode.com/problems/determine-if-two-strings-are-close/description/)

### 官方範例

| 範例 | `word1` | `word2` | 輸出 | 原因摘要 |
| --- | --- | --- | --- | --- |
| 1 | `"abc"` | `"bca"` | `true` | 只需重新排列字元位置。 |
| 2 | `"a"` | `"aa"` | `false` | 兩字串長度不同，任何允許的操作都不會改變長度。 |
| 3 | `"cabbba"` | `"abbccc"` | `true` | 兩邊字元集合相同，且頻率 `1`、`2`、`3` 可以重新指派給不同字元。 |

### 限制條件

- `1 <= word1.length, word2.length <= 100000`
- `word1` 與 `word2` 只包含小寫英文字母。

## 解題概念與出發點

題目的兩種操作看似能做很多變化，但它們仍然保留一些無法改變的性質。從這些性質出發，比直接模擬每一步轉換更簡單。

### 操作 1 能改變什麼？

任意交換位置代表同一個字串中的字元可以自由重新排列。因此，原本的字元順序不重要；真正重要的是每種字元出現幾次。

例如 `abbc` 可以透過交換位置排列成 `cbba`，但無論怎麼交換，都仍然是：

- `a` 出現 1 次
- `b` 出現 2 次
- `c` 出現 1 次

### 操作 2 能改變什麼？

操作 2 可以交換兩個既有字元的身分。假設某字串中 `a` 出現 2 次、`b` 出現 3 次，交換 `a` 與 `b` 後，就會變成 `a` 出現 3 次、`b` 出現 2 次。

這表示「某個頻率屬於哪個字元」可以改變，但仍有兩個限制：

1. 不能創造原本不存在的字元，也不能讓既有字元完全消失。
2. 頻率數值只能在既有字元之間重新分配，頻率的整體集合不會改變。

### 充分必要條件

因此，兩個字串接近，必須同時滿足：

1. **出現過的字元集合相同。**
2. **所有字元頻率形成的多重集合相同。**

「多重集合」會保留重複次數。例如 `[1, 1, 3]` 與 `[1, 2, 2]` 即使總和相同，仍是不同的頻率多重集合。實作時將頻率排序，就能逐項比較它們是否完全一致。

以 `word1 = "cabbba"`、`word2 = "abbccc"` 為例：

| 字串 | 各字元頻率 | 字元集合 | 排序後頻率 |
| --- | --- | --- | --- |
| `cabbba` | `c:1, a:2, b:3` | `{a,b,c}` | `[1,2,3]` |
| `abbccc` | `a:1, b:2, c:3` | `{a,b,c}` | `[1,2,3]` |

字元集合和排序後頻率都相同，所以答案是 `true`。

反例 `word1 = "uau"`、`word2 = "ssx"` 的排序後頻率都是 `[1,2]`，但字元集合分別為 `{a,u}` 與 `{s,x}`。操作 2 只能交換已存在的字元，無法把第一組字元變成第二組，因此答案仍是 `false`。

## 解法一：Dictionary + 排序頻率

對應 [Program.cs](leetcode_1657/Program.cs) 的 `public bool CloseStrings(string word1, string word2)`。

### 「有幾種字元、頻率都相同」就夠了嗎？

先問兩個問題。**兩邊出現的是哪些字元？把每個字元的出現次數由小到大排列，兩份清單是否完全相同？** 兩個答案都符合，才代表字串接近。

以 `word1 = "cabbba"` 和 `word2 = "abbccc"` 為例，先固定用 `a、b、c` 的順序觀察頻率。

| 比較項目 | `cabbba` | `abbccc` | 是否相同 |
| --- | --- | --- | --- |
| 字元種類數量 | 3 | 3 | 是 |
| 出現過的字元 | `{a,b,c}` | `{a,b,c}` | 是 |
| 依 `a、b、c` 排列的頻率 | `[2,3,1]` | `[1,2,3]` | 否 |
| 由小到大排列的頻率 | `[1,2,3]` | `[1,2,3]` | 是 |

這時 `word1 == word2` 為 `false`，因為兩個字串的第一個字元就不同。但 `CloseStrings(word1, word2)` 為 `true`，因為可以先用操作 2 讓各字元的次數符合目標，再用操作 1 調整位置。

反過來看，`"aab"` 和 `"ccd"` 都有兩種字元，排序後的頻率也都是 `[1,2]`。然而 `{a,b}` 與 `{c,d}` 完全不同，操作 2 無法引入原本不存在的 `c` 或 `d`。**只比較種類數量會漏掉這個差異。**

### 步驟 1．先排除長度不同的字串

```csharp
if(word1.Trim().Length != word2.Trim().Length)
{
    return false;
}
```

兩種操作都不會增減字元，所以 `"a"` 與 `"aa"` 在這裡就回傳 `false`，不用建立字典。頻率清單的總和等於字串長度，這個性質也會用來解釋最後的比較迴圈。

`Trim()` 會移除頭尾空白。本題只允許小寫英文字母，直接比較 `word1.Length` 與 `word2.Length` 也會得到相同結果。

### 步驟 2、3．分別建立兩份字元頻率表

`Dictionary<char, int>` 讓我們保留兩種資訊。每個 `Key` 代表一個出現過的字元，對應的 `Value` 記錄它出現幾次。以下以第一份字典為例。

```csharp
Dictionary<char, int> dic1 = new Dictionary<char, int>();
foreach(char value in word1.ToCharArray())
{
    if(dic1.ContainsKey(value))
    {
        dic1[value]++;
    }
    else
    {
        dic1.Add(value, 1);
    }
}
```

`ToCharArray()` 將字串複製成字元陣列。`foreach` 每次讀取其中一個字元，這裡的區域變數 `value` 是 `char`，用來當字典的 **Key**。第一次讀到某個字元時，`ContainsKey` 回傳 `false`，用 `Add(value, 1)` 記下這一次。再次讀到時，`dic1[value]++` 將既有次數加一。

| 讀取字元 | 動作 | `dic1` 更新後 |
| --- | --- | --- |
| `c` | 新增 | `{c:1}` |
| `a` | 新增 | `{c:1, a:1}` |
| `b` | 新增 | `{c:1, a:1, b:1}` |
| `b` | 1 → 2 | `{c:1, a:1, b:2}` |
| `b` | 2 → 3 | `{c:1, a:1, b:3}` |
| `a` | 1 → 2 | `{c:1, a:2, b:3}` |

第二個迴圈對 `"abbccc"` 做相同的統計，得到 `dic2 = {a:1, b:2, c:3}`。此時直接比較 `dic1['a']` 與 `dic2['a']` 會得到 `2 != 1`。若在這裡判定失敗，就忽略了操作 2 能交換兩個字元的全部出現次數。

### 步驟 4．用 List 保留重複的頻率

```csharp
List<int> list1 = new List<int>();
List<int> list2 = new List<int>();
```

每個不同字元都要在清單中占一格。假設三個字元各出現兩次，清單就要記成 `[2,2,2]`，才能看出有三個字元擁有這個頻率。

為什麼不能直接用 `HashSet<int>` 儲存頻率？假設兩邊都有相同的五個字元，總長度都是 10。

| 排序後的 List | 出現 1 次的字元數 | 出現 2 次的字元數 | 出現 3 次的字元數 | 轉成 HashSet |
| --- | ---: | ---: | ---: | --- |
| `[1,1,2,3,3]` | 2 | 1 | 2 | `{1,2,3}` |
| `[1,2,2,2,3]` | 1 | 3 | 1 | `{1,2,3}` |

`HashSet` 去重後，兩邊看起來完全相同。操作 2 只能交換整組次數，無法把第一列中唯一一個出現兩次的字元變成三個出現兩次的字元。這就是頻率要用**多重集合**比較的原因。

### 步驟 5．用 Key 檢查字元是否存在

```csharp
foreach(var kvp in dic1)
{
    // 操作 2 只能交換兩個已存在的字元名稱，不能創造另一邊沒有的字元。
    if(!dic2.ContainsKey(kvp.Key))
    {
        return false;
    }
}
```

`kvp` 的型別是 `KeyValuePair<char, int>`。例如走訪到 `c:1` 時，`kvp.Key` 是字元 `'c'`，`kvp.Value` 是整數 `1`。這一步只問 `dic2` 有沒有 `'c'`。即使它在 `dic2` 出現三次，也能通過檢查。

#### 只從 dic1 查到 dic2，能確認兩邊的字元完全相同嗎？

還不能。以 `"aabb"` 和 `"aabc"` 為例，兩邊長度都是 4。

```text
dic1 = {a:2, b:2}       → 排序後 [2,2]
dic2 = {a:2, b:1, c:1}  → 排序後 [1,1,2]
```

`a`、`b` 都查得到，但迴圈沒有問到 `dic2` 多出的 `c`。目前只能確定 `dic1.Keys ⊆ dic2.Keys`。這足以保證稍後建立的 `list2` 至少和 `list1` 一樣長。步驟 8 會說明為什麼多出的字元一定會讓比較失敗。

若希望在這一步就確認集合相等，可以在迴圈前額外檢查 `if (dic1.Count != dic2.Count) return false;`。兩邊種類數量相同，再配合單向包含，就能確認集合相等。這是可選的改寫，現有方法沒有這行。

### 步驟 6、7．取出 Value，分別排序

```csharp
foreach(var kvp in dic1)
{
    list1.Add(kvp.Value);
}

list1.Sort();

foreach(var kvp in dic2)
{
    list2.Add(kvp.Value);
}

list2.Sort();
```

`list1.Add(kvp.Value)` 只取次數。用 `"aaabbc"` 和 `"abbccc"` 觀察排序的效果，以下示意按 `a、b、c` 取值，演算法不依賴字典的走訪順序。

```text
             字典                 取出 Value      Sort() 後
aaabbc       {a:3, b:2, c:1}  →   [3,2,1]    →    [1,2,3]
abbccc       {a:1, b:2, c:3}  →   [1,2,3]    →    [1,2,3]
```

排序前直接比較第一格會遇到 `3 != 1`。其實只要交換所有 `a` 和 `c`，就能把 `"aaabbc"` 變成 `"cccbba"`，再重新排列成 `"abbccc"`。排序後的第一格表示最小的出現次數，兩邊都是 1，至於這個 1 屬於誰，操作 2 可以調整。

### 步驟 8．逐項比較，決定回傳值

```csharp
for(int i = 0; i < list1.Count; i++)
{
    if(list1[i] != list2[i])
    {
        return false;
    }
}
return true;
```

以 `"cabbba"` 和 `"abbccc"` 為例，迴圈依序比較 `1 == 1`、`2 == 2`、`3 == 3`。每次相等都只代表這一格通過，必須等整個迴圈結束才能回傳 `true`。

若換成 `"aaabbc"` 和 `"aabbcc"`，兩邊都有 `a、b、c`，但排序後得到 `[1,2,3]` 和 `[2,2,2]`。在 `i = 0` 就會因為 `1 != 2` 回傳 `false`。操作 2 無法從出現三次的字元拆出一次，補給只出現一次的字元。

#### 只比較到 list1.Count，會漏掉 list2 尾端的項目嗎？

回到 `"aabb"` 和 `"aabc"`，比較 `[2,2]` 和 `[1,1,2]` 時，第一格就會失敗。其他輸入也不會因為多出的項目而誤判，原因如下。

1. 步驟 5 已保證 `list1.Count <= list2.Count`，所以讀取 `list2[i]` 不會越界。
2. 假設迴圈全部通過，`list2` 已比較的部分加總就等於整份 `list1` 的總和，也就是字串長度。
3. 步驟 1 已確認兩個字串等長。若 `list2` 還有剩餘項目，每項至少為 1，總和就會超過字串長度，產生矛盾。

因此能走到 `return true` 時，兩份清單必定等長且逐項相等。再結合步驟 5 的單向包含，就能確定兩邊的字元集合也完全相同。

### 為什麼這兩個條件足以判斷接近？

**必要性**。操作 1 只改位置。操作 2 交換兩個既有字元的全部出現次數，兩者交換後仍各自至少出現一次。無論操作多少次，出現過的字元集合和排序後的頻率都保持不變。

**充分性**。若兩邊字元相同且排序後的頻率相同，就可以逐一處理還沒對齊的字元。假設目標要求 `a` 出現一次，就在尚未對齊的字元中找出頻率為 1 的字元，與 `a` 交換。每對齊一個字元，兩邊剩下的頻率清單都少掉同一筆，因此下一次仍能找到需要的頻率。全部對齊後，用操作 1 就能把每個字元移到目標位置。

以官方範例三驗證這個過程。目標 `"abbccc"` 需要 `a` 出現一次、`b` 兩次、`c` 三次。

| 動作 | 結果 | a | b | c | 排序後頻率 |
| --- | --- | ---: | ---: | ---: | --- |
| 起始 | `cabbba` | 2 | 3 | 1 | `[1,2,3]` |
| 操作 2，交換所有 `a` 與 `c` | `acbbbc` | 1 | 3 | 2 | `[1,2,3]` |
| 操作 2，交換所有 `b` 與 `c` | `abcccb` | 1 | 2 | 3 | `[1,2,3]` |
| 操作 1，交換第 3 與第 6 個位置 | `abbccc` | 1 | 2 | 3 | `[1,2,3]` |

### 判斷流程

```mermaid
flowchart TD
    A["輸入 word1 和 word2"] --> B{"長度相同？"}
    B -->|否| F["return false"]
    B -->|是| C["建立 dic1、dic2 和兩份空清單"]
    C --> D{"dic1 的每個 Key 都存在於 dic2？"}
    D -->|否| F
    D -->|是| E["分別取出 Value 並排序"]
    E --> G{"list1 的每一格都與 list2 同位置相等？"}
    G -->|否| F
    G -->|是| T["return true"]
```

### 複雜度

令 `n` 為兩個字串長度的較大值，`k` 為兩邊不同字元數量的較大值。本題 `k <= 26`。

| 階段 | 時間 | 額外空間 |
| --- | --- | --- |
| 檢查長度（合法輸入無頭尾空白） | `O(1)` | `O(1)` |
| 複製字元陣列並統計頻率 | 平均 `O(n)` | 字元陣列 `O(n)`，字典 `O(k)` |
| 檢查 Key、收集 Value | 平均 `O(k)` | 兩份清單 `O(k)` |
| 排序兩份清單 | `O(k log k)` | 排序堆疊 `O(log k)` |
| 逐項比較 | `O(k)` | `O(1)` |

- **時間**為平均 `O(n + k log k)`，在本題固定字母表下為 `O(n)`。
- **現有實作的額外空間**為 `O(n + k)`，即 `O(n)`。即使只有一種字元，`ToCharArray()` 仍會複製整個字串。若兩個迴圈都改成直接走訪字串，例如 `foreach (char value in word1)`，額外空間可降為 `O(k)`，本題即 `O(1)`。

### 核心觀念回顧

**Key 看有哪些字元，Value 記各自出現幾次，Sort 讓相同大小的頻率排在一起比較。** 兩個字串可以長得不同，只要字元集合和排序後的頻率清單都相同，就能互相轉換。

## 解法二：26 格計數陣列

對應方法：`CloseStrings2(string word1, string word2)`

### 設計說明

因為輸入限定為 `a` 到 `z`，可以用長度固定為 26 的 `int[]` 取代 Dictionary：

1. 建立 `count1` 與 `count2`，索引 `0` 代表 `a`、索引 `1` 代表 `b`，依此類推。
2. 走訪 `word1`，以 `count1[c - 'a']++` 累計頻率；`word2` 也採相同方式。
3. 檢查每個索引是否在兩邊同時為零或同時大於零。只有一邊大於零時，表示字元集合不同，立即回傳 `false`。
4. 排序兩個 26 格陣列，使所有頻率依數值排列；未出現字元的 `0` 也會一起排序到前方。
5. 使用 `Enumerable.SequenceEqual` 比較完整陣列，相同時回傳 `true`，否則回傳 `false`。

雖然陣列中包含未出現字元的 0，但兩份陣列長度固定相同，而且前一步已驗證哪些字元存在，因此保留並比較這些 0 不會改變判斷結果。

### 範例演示：`"cabbba"` 與 `"abbccc"`

只列出 `a`、`b`、`c` 三個有關的索引：

| 陣列 | `a` | `b` | `c` |
| --- | ---: | ---: | ---: |
| `count1`（`cabbba`） | 2 | 3 | 1 |
| `count2`（`abbccc`） | 1 | 2 | 3 |

存在性檢查時，`a`、`b`、`c` 在兩邊都大於 0，其餘 23 個字母在兩邊都等於 0，所以字元集合條件成立。

完整 26 格陣列排序後為：

```text
count1: [0 × 23, 1, 2, 3]
count2: [0 × 23, 1, 2, 3]
```

`SequenceEqual` 比較每一格都相等，因此回傳 `true`。

### 反例演示：`"uau"` 與 `"ssx"`

| 字串 | 非零計數 |
| --- | --- |
| `uau` | `a:1, u:2` |
| `ssx` | `s:2, x:1` |

兩邊排序後的非零頻率雖然都是 `[1,2]`，但檢查索引 `a` 時會發現 `count1['a'] > 0`、`count2['a'] == 0`，方法會在排序前回傳 `false`。這正是字元集合檢查不可省略的原因。

### 為什麼正確

- 每個陣列索引固定代表一個字母，因此「是否為零」可以精確表示該字母有沒有出現。
- 逐索引存在性檢查保證兩邊字元集合一致。
- 排序完整計數陣列後使用 `SequenceEqual`，可以精確驗證頻率多重集合一致。
- 兩個充分必要條件都由固定陣列直接驗證，因此回傳結果正確。

### 複雜度

- 時間複雜度：`O(n + 26 log 26)`，簡化為 `O(n)`。
- 空間複雜度：兩個固定 26 格陣列，即 `O(1)`。

## 兩種解法比較

| 比較項目 | Dictionary + 排序頻率 | 26 格計數陣列 |
| --- | --- | --- |
| 對應方法 | `CloseStrings` | `CloseStrings2` |
| 頻率儲存方式 | `Dictionary<char, int>` | `int[26]` |
| 字元集合檢查 | 檢查 Dictionary key | 比較相同索引是否同時出現 |
| 頻率集合檢查 | 將 value 放入 List、排序後逐項比較 | 排序完整陣列後使用 `SequenceEqual` |
| 時間複雜度 | `O(n + k log k)`，本題為 `O(n)` | `O(n + 26 log 26)`，即 `O(n)` |
| 空間複雜度 | 現有 `ToCharArray()` 需 `O(n)`，直接走訪字串可降為 `O(1)` | `O(1)` |
| 優點 | 語意直接，也容易延伸至較大的字元集合 | 結構固定、配置可預期，特別適合限定小寫字母的題目 |
| 取捨 | 需要 Dictionary 與兩份 List | 依賴輸入只能是 `a` 到 `z` 的題目限制 |

若只考慮本題限制，26 格計數陣列較精簡且常數成本穩定；Dictionary 解法則更直接呈現「字元對應頻率」的概念，對理解充分必要條件很有幫助。

## 建置與執行

需求：安裝 [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)。

在此 README 所在的專案根目錄執行：

```powershell
dotnet build .\leetcode_1657\leetcode_1657.csproj
dotnet run --project .\leetcode_1657\leetcode_1657.csproj
```

目前 runner 會讓兩種解法執行三組官方範例及一組字元集合反例。實際輸出如下：

```text
Example 1: word1 = "abc", word2 = "bca", Expected = True
  CloseStrings:  Actual = True (PASS)
  CloseStrings2: Actual = True (PASS)

Example 2: word1 = "a", word2 = "aa", Expected = False
  CloseStrings:  Actual = False (PASS)
  CloseStrings2: Actual = False (PASS)

Example 3: word1 = "cabbba", word2 = "abbccc", Expected = True
  CloseStrings:  Actual = True (PASS)
  CloseStrings2: Actual = True (PASS)

Character set mismatch: word1 = "uau", word2 = "ssx", Expected = False
  CloseStrings:  Actual = False (PASS)
  CloseStrings2: Actual = False (PASS)
```

## 專案結構

```text
leetcode_1657/
├── .vscode/
│   ├── launch.json
│   └── tasks.json
├── docs/
│   └── readme-template.md
├── leetcode_1657/
│   ├── leetcode_1657.csproj
│   └── Program.cs
├── AGENTS.md
└── README.md
```

- `Program.cs`：原始雙語題目說明、兩種解法與固定 PASS/FAIL 範例。
- `leetcode_1657.csproj`：目標框架為 `net10.0` 的主控台專案設定。
- `docs/readme-template.md`：建立 README 時使用的內容與驗證指引。
- `.vscode/`：從 VS Code 直接建置與偵錯巢狀主控台專案的設定。
