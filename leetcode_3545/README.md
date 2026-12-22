# LeetCode 3545｜使相異字元數最多為 K 所需的最少刪除次數

**先刪除出現次數最少的字元種類。** 例如 `"aaabbc"` 最多只能保留一種字元時，留下三個 `a`，刪除兩個 `b` 和一個 `c`，答案是 **3**。

## 目錄

1. [題目說明](#1-題目說明)
2. [解法總覽](#2-解法總覽)
3. [核心觀念與貪心策略](#3-核心觀念與貪心策略)
4. [解法一｜固定陣列排序](#4-固定陣列排序)
5. [解法二｜計數排序](#5-計數排序)
6. [解法三｜字典與串列排序](#6-字典與串列排序)
7. [複雜度與解法選擇](#7-複雜度與解法選擇)
8. [測試與執行](#8-測試與執行)

## 1. 題目說明

給定字串 `s` 和整數 `k`，每次可以刪除任意位置的一個字元。請回傳讓剩餘字串最多只有 `k` 種不同字元的最少刪除次數。若原本就符合條件，回傳 `0`。

- `1 ≤ s.Length ≤ 16`，且只包含小寫英文字母 `a` 到 `z`。
- `1 ≤ k ≤ 16`。即使 `k` 大於字串長度，輸入仍然合法。
- 只需回傳整數，無須產生刪除後的字串或列出刪除位置。

[英文題目](https://leetcode.com/problems/minimum-deletions-for-at-most-k-distinct-characters/) · [中文題目](https://leetcode.cn/problems/minimum-deletions-for-at-most-k-distinct-characters/) · [官方範例逐步說明](3545_題目說明與官方範例.md) · [C# 原始碼與測試](leetcode_3545/Program.cs)

## 2. 解法總覽

三種方法都先統計字元頻率，差別在於如何找出刪除成本最低的幾種字元。

| 方法 | 如何記錄頻率 | 如何選出要刪除的種類 |
| --- | --- | --- |
| [MinDeletion](#4-固定陣列排序) | 26 格陣列，未出現的字母記為 0 | 排序後累加前 `26 - k` 格 |
| [MinDeletion2](#5-計數排序) | 字典計數，再依頻率分桶 | 從低頻桶開始，按種類數批次累加 |
| [MinDeletion3](#6-字典與串列排序) | 字典計數，再將頻率複製到串列 | 排序後累加前 `d - k` 項 |

### 符號對照

| 符號 | 意義 | 共用範例 `"aaabbc"`、`k = 1` |
| --- | --- | --- |
| `n` | 字串長度 | 6 |
| `k` | 最多可保留的字元種類數 | 1 |
| `d` | 實際出現的字元種類數 | 3 |
| `A` | 字母表大小 | 26 |
| `f` | 某種字元的出現次數 | `a` 為 3，`b` 為 2，`c` 為 1 |

## 3. 核心觀念與貪心策略

### 刪除一種字元要花幾次？

以三種解法共用的測試 `KeepMostFrequent` 為例，`s = "aaabbc"`，`k = 1`。如果先刪掉一個 `b`，剩下 `"aaabc"`，仍然有三種字元。只有刪掉最後一個 `b`，種類數才會減少。

因此，消除一種字元的成本就是它的出現次數。對於最後要保留的種類，刪掉其中幾個只會增加成本。這讓我們可以略過字元的位置，直接比較頻率。

| 只保留 | 需要刪除 | 刪除次數 |
| --- | --- | ---: |
| `a` | 2 個 `b`、1 個 `c` | **3** |
| `b` | 3 個 `a`、1 個 `c` | 4 |
| `c` | 3 個 `a`、2 個 `b` | 5 |

### 貪心策略（Greedy）與正確性證明

令 `d` 為實際出現的字元種類數。若 `d ≤ k`，答案就是 0。若 `d > k`，至少要消除 `d - k` 種字元。每種都至少出現一次，多刪一種必定增加成本，所以只需消除恰好 `d - k` 種。

假設某個方案刪除了出現 5 次的字元，卻保留了出現 2 次的字元。交換兩者的去留，剩下的種類數相同，卻能少刪 3 次。只要還有這樣的配對，就能繼續降低成本。最後刪掉的就是頻率最低的 `d - k` 種。若分界處頻率相同，任選其中一種都得到相同答案。

### 解法二與解法三共用的計數方法

`CountFrequencies` 用字典記錄每個字元出現的次數。鍵是字元 `c`，值是目前累計的次數。

```csharp
private static Dictionary<char, int> CountFrequencies(string s)
{
    var frequencies = new Dictionary<char, int>();
    foreach (char c in s)
    {
        frequencies[c] = frequencies.GetValueOrDefault(c) + 1;
    }

    return frequencies;
}
```

**為什麼第一次讀到字元時，字典會存入 `1`？**

`GetValueOrDefault(c)` 只負責取值，不會修改字典。右側先取得次數並加 `1`，左側的 `frequencies[c] =` 再將結果寫回字典。

- **第一次出現**時，字典裡還沒有這個鍵，方法會回傳 `int` 的預設值 `0`。加上這一次後，字典會新增這個鍵並存入 `1`。
- **再次出現**時，方法會回傳原本的次數。加上這一次後，字典會更新該鍵的值。

迴圈裡的計數語句也可以展開成等價的 `if/else` 寫法。

```csharp
if (frequencies.ContainsKey(c))
{
    frequencies[c]++;
}
else
{
    frequencies[c] = 1;
}
```

以 `s = "aaabbc"` 為例，逐字讀取時，字典的內容會依序變化。

| 讀到的字元 | `GetValueOrDefault(c)` 回傳值 | 加 1 後寫入的值 | 寫入後的字典 |
| --- | ---: | ---: | --- |
| `a` | 0 | 1 | `{a: 1}` |
| `a` | 1 | 2 | `{a: 2}` |
| `a` | 2 | 3 | `{a: 3}` |
| `b` | 0 | 1 | `{a: 3, b: 1}` |
| `b` | 1 | 2 | `{a: 3, b: 2}` |
| `c` | 0 | 1 | `{a: 3, b: 2, c: 1}` |

掃描結束後，`frequencies.Count` 等於字元種類數 `d`。這裡共讀了 6 個字元，字典裡有 3 個鍵，所以 `d = 3`。若 `d ≤ k`，解法二與解法三都能直接回傳 `0`。

## 4. 固定陣列排序

### 解題思路

`MinDeletion` 利用小寫英文字母的固定範圍，將字元映射到 26 格陣列。題目只問刪除次數，統計完就能直接排序，無須保留字母和索引的對應關係。

### 演算法步驟

1. 用 `c - 'a'` 找到字母的索引，將該格加 1。
2. 用 `Array.Sort(cnt)` 將頻率由小到大排列。
3. 保留最後 `k` 格，用 `for` 迴圈正向累加前 `26 - k` 格。

### C# 實作

```csharp
public int MinDeletion(string s, int k)
{
    int[] cnt = new int[26];
    foreach (char c in s)
    {
        cnt[c - 'a']++;
    }
    // 未出現的字母排序後會排在最前面，頻率為 0，納入加總也不增加刪除次數。
    Array.Sort(cnt);

    // 保留出現頻率最高的 k 種字元
    // 累加其餘 26 - k 種字元的出現次數
    int deletions = 0;
    for (int i = 0; i < cnt.Length - k; i++)
    {
        deletions += cnt[i];
    }

    return deletions;
}
```

### 執行過程

| 步驟 | 陣列或計算結果 |
| --- | --- |
| 掃描字串 | 前三格依序為 `3, 2, 1`，其餘 23 格為 0 |
| `Array.Sort(cnt)` | 23 個 0 排在前面，最後三格為 `1, 2, 3` |
| `i < cnt.Length - k` | 走訪索引 0 到 24，保留索引 25 的頻率 3 |
| `deletions += cnt[i]` | 正向累加得到 `23 × 0 + 1 + 2 = 3` |

**為什麼可以直接取 26 − k 格？** 陣列中有 `26 - d` 個零。當 `d > k` 時，取出的正頻率恰好有 `(26 - k) - (26 - d) = d - k` 個。當 `d ≤ k` 時，前 `26 - k` 格都是零，所以這個版本無須另外判斷是否已經符合上限。

### 複雜度

計數需 O(n)，排序需 O(A log A)，加總最多走訪 A 格。總時間為 **O(n + A log A)**，額外空間為 **O(A)**。本題 A 固定為 26。

### 替代寫法

保留計數與 `Array.Sort(cnt)`，以下兩段都可以取代排序後的正向迴圈與回傳敘述。

#### LINQ 加總

`Take(26 - k)` 取出低頻部分，`Sum()` 將它們加總。共用範例中 `k = 1`，因此取前 25 格。

```csharp
return cnt.Take(26 - k).Sum();
```

#### 反向扣除

從字串總長度開始，由陣列尾端往前扣掉要保留的 `k` 個頻率。上例只需扣掉最高頻率 3，因此需要刪除 `6 - 3 = 3` 個字元。

```csharp
int deletions = s.Length;
for (int i = cnt.Length - 1; i >= cnt.Length - k; i--)
{
    deletions -= cnt[i];
}

return deletions;
```

## 5. 計數排序

### 解題思路

`MinDeletion2` 使用計數排序（Counting Sort）的概念。字典回答「每個字元出現幾次」，`buckets[f]` 回答「有幾種字元恰好出現 `f` 次」。依序走訪桶就能從最低頻率開始計算，省去比較排序。

### 演算法步驟

1. 呼叫 `CountFrequencies`。若 `d ≤ k`，回傳 0。
2. 建立長度為 `n + 1` 的陣列。每讀到一個頻率 `f`，就將 `buckets[f]` 加 1。索引 0 留空。
3. 設 `remaining = d - k`。從頻率 1 開始，每桶取 `remove = Math.Min(buckets[f], remaining)` 種。
4. 將 `f × remove` 加到刪除次數，再從 `remaining` 扣掉 `remove`。當 `remaining` 為 0 就停止。

### C# 實作

```csharp
public int MinDeletion2(string s, int k)
{
    var frequencies = CountFrequencies(s);
    if (frequencies.Count <= k)
    {
        return 0;
    }

    // buckets[f] 表示恰好出現 f 次的字元有幾種。
    int[] buckets = new int[s.Length + 1];
    foreach (int frequency in frequencies.Values)
    {
        buckets[frequency]++;
    }

    int remaining = frequencies.Count - k;
    int deletions = 0;
    for (int frequency = 1; frequency < buckets.Length && remaining > 0; frequency++)
    {
        // 同一桶內的刪除成本相同，只需刪除尚未達標的種類數。
        int remove = Math.Min(buckets[frequency], remaining);
        deletions += frequency * remove;
        remaining -= remove;
    }

    return deletions;
}
```

### 執行過程

#### 迴圈裡的「種」和「個」怎麼分？

刪掉 `cc` 和 `dd`，字串會少 **2 種**字元，總共要刪 **4 個**字元。這就是為什麼同一輪裡，`remaining` 減少 2，`deletions` 卻增加 4。

| 變數 | 代表的數量 | 單位 |
| --- | --- | --- |
| `frequencies.Count` | 原本有幾種不同的字元 | 種 |
| `k` | 最多能保留幾種字元 | 種 |
| `remaining` | 還要刪掉幾種字元，初始值為 `frequencies.Count - k` | 種 |
| `frequency` | 這一桶裡每種字元各出現幾次 | 次／種 |
| `buckets[frequency]` | 恰好出現這麼多次的字元有幾種 | 種 |
| `remove` | 這一輪決定刪掉幾種字元 | 種 |
| `deletions` | 到目前為止總共要刪掉幾個字元 | 個 |

每輪依序做三件事。程式只計算刪除次數，原字串保持不變。

```csharp
// 1. 這一輪刪幾種？最多取這一桶的種類數，也不能超過剩餘需求。
int remove = Math.Min(buckets[frequency], remaining);

// 2. 這一輪要刪幾個？每種出現的次數乘以本輪刪除的種類數。
deletions += frequency * remove;

// 3. 接下來還要刪幾種？扣掉這一輪已處理的種類數。
remaining -= remove;
```

#### 每桶只有一種字元

以 `s = "aaabbc"`、`k = 1` 為例，字典記錄 `a → 3`、`b → 2`、`c → 1`，因此頻率 1、2、3 的桶各有一種字元。起初需要刪除 `3 - 1 = 2` 種。

| 頻率 | 本輪刪除次數 | 尚需刪除的種類數 | 累計刪除次數 |
| ---: | --- | ---: | ---: |
| 1 | 刪除 `c`，共 `1 × 1 = 1` 次 | 1 | 1 |
| 2 | 刪除 `b`，共 `2 × 1 = 2` 次 | 0 | 3 |

#### 一輪刪除多種字元

以 `s = "aaaabbbccddef"`、`k = 2` 為例，共有 6 種字元。起初 `remaining = 6 - 2 = 4`，`deletions = 0`。下圖用字元示意分桶結果，陣列實際只儲存右側的種類數。

```text
buckets[1] → [e]    [f]    2 種
buckets[2] → [cc]   [dd]   2 種
buckets[3] → [bbb]         1 種
buckets[4] → [aaaa]        1 種
```

| 頻率 | 本輪刪除的種類數 `remove` | 累計刪除個數 `deletions` | 尚需刪除的種類數 `remaining` |
| ---: | --- | --- | --- |
| 1 | `Math.Min(2, 4) = 2`，刪除 `e`、`f` | `0 + 1 × 2 = 2` | `4 - 2 = 2` |
| 2 | `Math.Min(2, 2) = 2`，刪除 `cc`、`dd` | `2 + 2 × 2 = 6` | `2 - 2 = 0` |

第二輪結束後，剩下的 `aaaabbb` 只有 `a`、`b` 兩種字元。此時 `remaining > 0` 已不成立，迴圈直接結束，無須處理頻率 3 和 4 的桶。最後回傳 **6**。

#### 同一桶只要刪除部分種類時

測試 `PartialBucket` 使用 `"abbbcccddd"`、`k = 1`。四種字元中要刪除三種。

先看 `buckets[frequency]++;` 如何分桶。`frequency` 是字元的出現次數，用來決定要更新哪個**陣列索引**。`++` 會把該位置的值加 1，表示又找到一種出現這麼多次的字元。這行等同於 `buckets[frequency] = buckets[frequency] + 1;`。

| 字元 | 出現次數 `frequency` | 執行的操作 | 該位置的值（字元種類數） |
| --- | ---: | --- | --- |
| `a` | 1 | `buckets[1]++;` | 0 → 1 |
| `b` | 3 | `buckets[3]++;` | 0 → 1 |
| `c` | 3 | `buckets[3]++;` | 1 → 2 |
| `d` | 3 | `buckets[3]++;` | 2 → 3 |

`b`、`c`、`d` 都出現 3 次，所以三次都更新 **索引 3**。`buckets[3]` 從 0 累加到 3，代表有 **3 種字元各出現 3 次**。下圖只列出頻率 1 到 3，其餘桶都是空的。

```text
字元           a   b   c   d
出現次數       1   3   3   3
               │   └───┬───┘
               ▼       ▼
頻率 f         1   2   3
buckets[f]     1   0   3
```

| 頻率 | 本輪刪除的種類數 `remove` | 累計刪除個數 `deletions` | 尚需刪除的種類數 `remaining` |
| ---: | --- | --- | --- |
| 1 | `Math.Min(1, 3) = 1`，刪除 `a` | `0 + 1 × 1 = 1` | `3 - 1 = 2` |
| 2 | `Math.Min(0, 2) = 0`，空桶 | `1 + 2 × 0 = 1` | `2 - 0 = 2` |
| 3 | `Math.Min(3, 2) = 2`，例如刪除 `bbb`、`ccc` | `1 + 3 × 2 = 7` | `2 - 2 = 0` |

**為什麼要用 `Math.Min`？** 最後一桶有 3 種字元，但只需再刪 2 種。任選兩種都只需再刪 6 個字元，加上第一輪的 `a`，共刪 **7 個**。如果整桶刪光，就會連可以保留的 `ddd` 也刪掉，總共刪了 10 個。

### 複雜度

字典計數需 O(n)，分桶需 O(d)，初始化與掃描頻率桶需 O(n)。總時間為 **O(n + d)**。字典有 d 個鍵，桶陣列有 n + 1 格，額外空間為 **O(n + d)**。

### 替代寫法

#### 原本的 LINQ 排序與加總

保留字典計數與提前回傳的判斷後，也可以用以下程式碼取代建桶和掃描的部分。

```csharp
return frequencies.Values
    .OrderBy(count => count)
    .Take(frequencies.Count - k)
    .Sum();
```

以 `"aaabbc"`、`k = 1` 為例，兩種寫法都得到 3。

| 步驟 | 結果 |
| --- | --- |
| `Values.OrderBy(count => count)` | 頻率依序為 `[1, 2, 3]` |
| `Take(frequencies.Count - k)` | 取前 `3 - 1 = 2` 項，得到 `[1, 2]` |
| `Sum()` | `1 + 2 = 3` |

## 6. 字典與串列排序

### 解題思路

`MinDeletion3` 只排序實際出現的 `d` 個頻率。兩個字元即使出現次數相同，也各占一項，因為刪除其中一種只會讓種類數減少 1。

### 演算法步驟

1. 呼叫 `CountFrequencies`。若 `d ≤ k`，回傳 0。
2. 將 `frequencies.Values` 複製到 `List<int>`，呼叫 `counts.Sort()`。
3. 用 `for` 迴圈累加前 `d - k` 項。

### C# 實作

```csharp
public int MinDeletion3(string s, int k)
{
    var frequencies = CountFrequencies(s);
    if (frequencies.Count <= k)
    {
        return 0;
    }

    var counts = new List<int>(frequencies.Values);
    counts.Sort();

    // 最後 k 項是要保留的頻率，迴圈只累加前面的刪除成本。
    int deletions = 0;
    for (int i = 0; i < counts.Count - k; i++)
    {
        deletions += counts[i];
    }

    return deletions;
}
```

### 執行過程

字典共有 3 個鍵，超過上限 1。排序後 `counts = [1, 2, 3]`，迴圈條件為 `i < counts.Count - k`，也就是 `i < 2`。

| 索引 i | 本輪操作 | 累計刪除次數 | 對應的剩餘字串 |
| ---: | --- | ---: | --- |
| 0 | 加入 `counts[0] = 1`，相當於刪光 `c` | 1 | `"aaabb"` |
| 1 | 加入 `counts[1] = 2`，相當於刪光 `b` | 3 | `"aaa"` |
| 2 | 條件不成立，保留頻率 3 | 3 | `"aaa"` |

表中的剩餘字串只用來演示。程式僅累加次數，最後回傳 `3`。

### 複雜度

字典計數需 O(n)，複製與加總需 O(d)，串列排序需 O(d log d)。總時間為 **O(n + d log d)**。字典與串列各存放 d 筆資料，額外空間為 **O(d)**。

## 7. 複雜度與解法選擇

令 `n = s.Length`、`A = 26`、`d` 為實際種類數。下表列出 `d > k` 時的成本，字典操作按平均常數時間估算。

| 方法 | 時間 | 額外空間 | 適合情境 |
| --- | --- | --- | --- |
| `MinDeletion` | O(n + A log A) | O(A) | 字母範圍固定，可直接用索引計數 |
| `MinDeletion2` | O(n + d) | O(n + d) | 頻率範圍小，可直接按頻率分桶 |
| `MinDeletion3` | O(n + d log d) | O(d) | 希望逐步檢查排序結果和累計成本 |

兩個字典版本在 `d ≤ k` 時只需掃描字串，時間為 O(n)。本題字母表固定，`d ≤ 26`，三種方法的時間都可簡化為 O(n)。解法一與解法三的額外空間為 O(1)，解法二在需要刪除時會建立長度為 `n + 1` 的頻率桶，額外空間為 O(n)。

**本題建議先用 `MinDeletion`**，因為字母表固定，直接索引即可完成計數。若想練習省去比較排序，可選 `MinDeletion2`，代價是桶陣列會隨字串長度增加。若字元範圍很大且實際種類少，`MinDeletion3` 只需儲存和排序出現過的種類。

## 8. 測試與執行

### 執行方式

安裝 .NET 11 SDK 後，在本 README 所在的目錄執行以下指令。測試直接寫在 `Main`，執行主控台程式即可逐項比對。

```powershell
dotnet build ./leetcode_3545
dotnet run --project ./leetcode_3545
git diff --check
```

### 測試案例

| 測試名稱 | s | k | 預期值 | 驗證重點 |
| --- | --- | ---: | ---: | --- |
| AlreadyWithinLimit | `"aabb"` | 2 | 0 | 種類數剛好等於上限 |
| BelowLimit | `"aabb"` | 3 | 0 | 種類數低於上限 |
| EqualFrequencies | `"abc"` | 2 | 1 | 三種頻率相同，任刪一種即可 |
| PartialBucket | `"abbbcccddd"` | 1 | 7 | 跳過空桶後，只刪除頻率為 3 的三種字元中的兩種 |
| KeepMostFrequent | `"aaabbc"` | 1 | 3 | 保留最常出現的字元 |
| LeastFrequentFirst | `"abbbcc"` | 2 | 1 | 刪除唯一的 `a` |
| OfficialExample3 | `"yyyzz"` | 1 | 2 | 必須刪除兩個 `z` 才能減少一種 |
| SingleCharacter | `"z"` | 16 | 0 | 最短字串、最大 k 和陣列最後一格 |
| MaximumLength | `"abcdefghijklmnop"` | 1 | 15 | 最長字串，16 種字元只留 1 種 |

### 預期執行結果

每組測試都會執行三種解法，共 27 次比對。以下是共用範例的預期輸出。

```text
KeepMostFrequent / MinDeletion: expected=3, actual=3 [PASS]
KeepMostFrequent / MinDeletion2: expected=3, actual=3 [PASS]
KeepMostFrequent / MinDeletion3: expected=3, actual=3 [PASS]
```

全部通過時會看到 27 行 `[PASS]`，程式結束碼為 0。任一結果不符時，該行會顯示 `[FAIL]`，程式仍會跑完其他案例，最後以結束碼 1 結束。`git diff --check` 用於檢查 Git 差異中的空白問題，通過時沒有錯誤訊息。
