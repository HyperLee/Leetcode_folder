# LeetCode 3545｜使相異字元數最多為 K 所需的最少刪除次數

[英文題目](https://leetcode.com/problems/minimum-deletions-for-at-most-k-distinct-characters/) · [中文題目](https://leetcode.cn/problems/minimum-deletions-for-at-most-k-distinct-characters/) · [官方範例逐步說明](3545_題目說明與官方範例.md) · [C# 原始碼與測試](leetcode_3545/Program.cs)

## 題目與限制

給定字串 `s` 和整數 `k`，每次可以刪除任意位置的一個字元。請回傳讓剩餘字串最多只有 `k` 種不同字元的最少刪除次數。若原本就符合條件，回傳 `0`。

- `1 ≤ s.Length ≤ 16`，且只包含小寫英文字母 `a` 到 `z`。
- `1 ≤ k ≤ 16`。即使 `k` 大於字串長度，輸入仍然合法。
- 只需回傳整數，無須產生刪除後的字串或列出刪除位置。

## 從刪除一個字元想到刪除一整種字元

以三種解法共用的測試 `KeepMostFrequent` 為例，`s = "aaabbc"`，`k = 1`。如果先刪掉一個 `b`，剩下 `"aaabc"`，仍然有三種字元。只有刪掉最後一個 `b`，種類數才會減少。

因此，消除一種字元的成本就是它的出現次數。對於最後要保留的種類，刪掉其中幾個只會增加成本。這讓我們可以略過字元的位置，直接比較頻率。

| 只保留 | 需要刪除 | 刪除次數 |
| --- | --- | ---: |
| `a` | 2 個 `b`、1 個 `c` | **3** |
| `b` | 3 個 `a`、1 個 `c` | 4 |
| `c` | 3 個 `a`、2 個 `b` | 5 |

### 為什麼先刪低頻字元一定最省？

令 `d` 為實際出現的字元種類數。若 `d ≤ k`，答案就是 0。若 `d > k`，至少要消除 `d - k` 種字元。每種都至少出現一次，多刪一種必定增加成本，所以只需消除恰好 `d - k` 種。

假設某個方案刪除了出現 5 次的字元，卻保留了出現 2 次的字元。交換兩者的去留，剩下的種類數相同，卻能少刪 3 次。只要還有這樣的配對，就能繼續降低成本。最後刪掉的就是頻率最低的 `d - k` 種。若分界處頻率相同，任選其中一種都得到相同答案。

## 解法一｜MinDeletion：固定 26 格陣列

小寫英文字母的範圍固定，使用 `c - 'a'` 就能把字母轉成 0 到 25 的索引。每讀到一個字元，就在對應的格子加 1。統計完成後只需要知道頻率，因此可以直接排序原陣列，即使排序後失去字母與索引的對應也不影響答案。

排序後，最後 `k` 格是要保留的最高頻率。`MinDeletion` 使用 `for` 迴圈從索引 0 開始，正向累加前 `cnt.Length - k` 格的頻率，得到最少刪除次數。

### 演示：`"aaabbc"`，`k = 1`

| 步驟 | 陣列或計算結果 |
| --- | --- |
| 掃描字串 | 前三格依序為 `3, 2, 1`，其餘 23 格為 0 |
| `Array.Sort(cnt)` | 23 個 0 排在前面，最後三格為 `1, 2, 3` |
| `i < cnt.Length - k` | 走訪索引 0 到 24，保留索引 25 的頻率 3 |
| `deletions += cnt[i]` | 正向累加得到 `23 × 0 + 1 + 2 = 3` |

**為什麼可以直接取 26 − k 格？** 陣列中有 `26 - d` 個零。當 `d > k` 時，取出的正頻率恰好有 `(26 - k) - (26 - d) = d - k` 個。當 `d ≤ k` 時，前 `26 - k` 格都是零，所以這個版本無須另外判斷是否已經符合上限。

### 其他等價寫法

保留前面的計數與 `Array.Sort(cnt)`，排序後的程式碼也可以換成以下任一種寫法。

**LINQ 加總**　使用 `Take(26 - k)` 取出前 25 格，再用 `Sum()` 加總，結果同樣是 3。

```csharp
return cnt.Take(26 - k).Sum();
```

**反向扣除**　從字串總長度開始，由陣列尾端往前扣掉要保留的 `k` 個頻率。上例只需扣掉最高頻率 3，因此需要刪除 `6 - 3 = 3` 個字元。

```csharp
int deletions = s.Length;
for (int i = cnt.Length - 1; i >= cnt.Length - k; i--)
{
    deletions -= cnt[i];
}

return deletions;
```

## 解法二｜MinDeletion2：字典搭配 LINQ

共用方法 `CountFrequencies` 用字元作為字典的鍵。第一次看到字元時，`GetValueOrDefault` 取得初始值 0，之後每次遇到相同字元就繼續累加。字典只記錄出現過的字元，因此 `frequencies.Count` 就是 `d`。

如果 `d ≤ k`，直接回傳 0，省去排序。否則使用 LINQ 的 `OrderBy`、`Take`、`Sum`，依序表達排序、選取與加總。這裡要保留重複的頻率，例如 `"abc"` 的三個 1 各代表一種字元。

### 演示：`"aaabbc"`，`k = 1`

| 步驟 | 結果 |
| --- | --- |
| `CountFrequencies(s)` | `a → 3`、`b → 2`、`c → 1` |
| 檢查種類數 | `3 > 1`，需要消除 2 種 |
| `Values.OrderBy(count => count)` | 頻率依序為 `[1, 2, 3]` |
| `Take(frequencies.Count - k)` | 取前 `3 - 1 = 2` 項，得到 `[1, 2]` |
| `Sum()` | `1 + 2 = 3` |

## 解法三｜MinDeletion3：字典搭配排序與迴圈

沿用解法二的字典和提前回傳條件。需要刪除時，將 `frequencies.Values` 複製到可排序的 `List<int>`，呼叫 `Sort()` 後就能用索引逐項取值。用 `deletions` 記錄累計成本，方便在偵錯時查看每一步。

### 演示：`"aaabbc"`，`k = 1`

字典共有 3 個鍵，超過上限 1。排序後 `counts = [1, 2, 3]`，迴圈條件為 `i < counts.Count - k`，也就是 `i < 2`。

| 索引 i | 本輪操作 | 累計刪除次數 | 對應的剩餘字串 |
| ---: | --- | ---: | --- |
| 0 | 加入 `counts[0] = 1`，相當於刪光 `c` | 1 | `"aaabb"` |
| 1 | 加入 `counts[1] = 2`，相當於刪光 `b` | 3 | `"aaa"` |
| 2 | 條件不成立，保留頻率 3 | 3 | `"aaa"` |

表中的剩餘字串只用來演示。程式僅累加次數，最後回傳 `3`。

## 複雜度與選擇

令 `n = s.Length`、`A = 26`、`d` 為實際種類數。下表列出需要排序時的成本，字典操作按平均常數時間估算。

| 方法 | 時間 | 額外空間 | 適合情境 |
| --- | --- | --- | --- |
| `MinDeletion` | O(n + A log A) | O(A) | 字母範圍固定，可直接用索引計數 |
| `MinDeletion2` | O(n + d log d) | O(d) | 希望用 LINQ 清楚表達如何挑選低頻項目 |
| `MinDeletion3` | O(n + d log d) | O(d) | 希望逐步檢查排序結果和累計成本 |

兩個字典版本在 `d ≤ k` 時只需掃描字串，時間為 O(n)。本題的字母表固定，`d ≤ 26`，因此三種方法都可簡化為 O(n) 時間和 O(1) 額外空間。

## 執行與驗證

安裝 .NET 11 SDK 後，在本 README 所在的目錄執行以下指令。測試直接寫在 `Main`，執行主控台程式即可逐項比對。

```powershell
dotnet build ./leetcode_3545
dotnet run --project ./leetcode_3545
git diff --check
```

| 測試名稱 | s | k | 預期值 | 驗證重點 |
| --- | --- | ---: | ---: | --- |
| AlreadyWithinLimit | `"aabb"` | 2 | 0 | 種類數剛好等於上限 |
| BelowLimit | `"aabb"` | 3 | 0 | 種類數低於上限 |
| EqualFrequencies | `"abc"` | 2 | 1 | 三種頻率相同，任刪一種即可 |
| KeepMostFrequent | `"aaabbc"` | 1 | 3 | 保留最常出現的字元 |
| LeastFrequentFirst | `"abbbcc"` | 2 | 1 | 刪除唯一的 `a` |
| OfficialExample3 | `"yyyzz"` | 1 | 2 | 必須刪除兩個 `z` 才能減少一種 |
| SingleCharacter | `"z"` | 16 | 0 | 最短字串、最大 k 和陣列最後一格 |
| MaximumLength | `"abcdefghijklmnop"` | 1 | 15 | 最長字串，16 種字元只留 1 種 |

每組測試都會執行三種解法，共 24 次比對。以下是共用範例的預期輸出。

```text
KeepMostFrequent / MinDeletion: expected=3, actual=3 [PASS]
KeepMostFrequent / MinDeletion2: expected=3, actual=3 [PASS]
KeepMostFrequent / MinDeletion3: expected=3, actual=3 [PASS]
```

全部通過時會看到 24 行 `[PASS]`，程式結束碼為 0。任一結果不符時，該行會顯示 `[FAIL]`，程式仍會跑完其他案例，最後以結束碼 1 結束。`git diff --check` 用於檢查 Git 差異中的空白問題，通過時沒有錯誤訊息。
