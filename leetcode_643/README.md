# 643. Maximum Average Subarray I｜子陣列最大平均數 I

## 題目連結

- English: [LeetCode 643. Maximum Average Subarray I](https://leetcode.com/problems/maximum-average-subarray-i/)
- 中文：[LeetCode 643. 子陣列最大平均數 I](https://leetcode.cn/problems/maximum-average-subarray-i/)

## 題意與限制

給定長度為 `n` 的整數陣列 `nums` 與整數 `k`，找出所有長度恰為 `k` 的連續子陣列，並回傳其中最大的平均值。

- `1 <= k <= n <= 100000`
- 每個 `nums[i]` 的值域為 `-10000..10000`

題目保證輸入有效；本實作不為題目契約以外的無效輸入新增行為。

## 解題思路

最直接的做法是列出每個長度為 `k` 的連續子陣列，逐一加總。以 `nums = [1, 12, -5, -6, 50, 3]`、`k = 4` 為例，前兩個視窗有三個元素重疊。

```text
第一個視窗  [1, 12, -5, -6]
第二個視窗     [12, -5, -6, 50]
```

既然第一個視窗的總和是 `2`，就能保留中間三個元素的貢獻，只移除左端的 `1`、加入右端的 `50`。第二個視窗的總和就是 `2 - 1 + 50 = 51`。

| 做法 | 每次右移的工作 | 總時間 |
| --- | --- | --- |
| 暴力枚舉 | 重新累加 `k` 個元素 | `O((n - k + 1) × k)` |
| 固定長度滑動視窗 | 加入一個元素、移除一個元素 | `O(n)` |

## FindMaxAverage 完整程式碼

以下對照 [Program.cs](leetcode_643/Program.cs) 的實作，依執行順序加上註解。

```csharp
public static double FindMaxAverage(int[] nums, int k)
{
    // 1. 累加前 k 個元素，建立第一個完整視窗。
    int currentSum = 0;

    for (int index = 0; index < k; index++)
    {
        currentSum += nums[index];
    }

    // 2. 第一個視窗也可能是答案，先記下它的總和。
    int maxSum = currentSum;

    // 3. 從第一個尚未加入的元素開始，每次右移一格。
    for (int right = k; right < nums.Length; right++)
    {
        currentSum += nums[right] - nums[right - k];
        maxSum = Math.Max(maxSum, currentSum);
    }

    // 4. 先轉成 double，再做除法以保留小數。
    return (double)maxSum / k;
}
```

## 程式碼逐步解析

### 步驟 1：建立第一個視窗

`nums` 是輸入陣列，`k` 是每個視窗必須包含的元素個數。用 `index` 從 `0` 走到 `k - 1`，剛好取出前 `k` 個元素。若寫成 `index <= k`，就會多取一個元素，當 `k == nums.Length` 時還會越界。

以官方範例的 `k = 4` 為例，`currentSum` 從 `0` 開始累加。

| `index` | 加入的值 | `currentSum` |
| ---: | ---: | ---: |
| 0 | 1 | 1 |
| 1 | 12 | 13 |
| 2 | -5 | 8 |
| 3 | -6 | 2 |

### 步驟 2：為什麼是 `int maxSum = currentSum;`，不能直接設為 0？

這兩個變數都用來記錄總和，但它們的初始值回答了不同的問題。

| 變數 | 初始化時要回答的問題 | 初始值 |
| --- | --- | --- |
| `currentSum` | 還沒加任何元素，累加結果是多少？ | `0`，加上 0 不影響總和 |
| `maxSum` | 已經看過的完整視窗中，哪個總和最大？ | `currentSum`，目前只看過第一個完整視窗 |

**第一個迴圈算完第一個視窗，第二個迴圈一進去就先右移。** 因此，第一次執行 `Math.Max` 時，`currentSum` 已經是第二個視窗的總和。

這就是 `int maxSum = currentSum;` 要放在兩個迴圈之間的原因。C# 的 `int` 賦值會複製當下的數值。以官方範例來說，這行會把 `2` 存進 `maxSum`。右移後 `currentSum` 變成 `51`，`maxSum` 仍是 `2`，直到執行 `Math.Max(2, 51)` 才更新為 `51`。

如果把這行移到第一個迴圈之前，複製到的就會是 `0`，效果和直接寫 `int maxSum = 0;` 一樣。以下兩個例子分別說明這樣寫會出什麼問題。

#### 問題一：所有視窗的總和都小於 0，卻回傳了 0

以專案中的 `nums = [-8, -6, -7]`、`k = 2` 為例。兩個合法視窗的總和只有 `-14` 和 `-13`，沒有任何一個是 `0`。

| 執行位置 | `currentSum` | 錯誤寫法：用 `0` 初始化 | 正確寫法：用 `currentSum` 初始化 |
| --- | ---: | --- | --- |
| 建立第一個視窗 `[-8, -6]` | -14 | `maxSum = 0` | `maxSum = -14` |
| 右移到 `[-6, -7]` | -13 | `Math.Max(0, -13) = 0` | `Math.Max(-14, -13) = -13` |
| 回傳平均值 | — | `0.0 / 2 = 0` | `-13.0 / 2 = -6.5` |

`Math.Max` 只會保留較大的值。一旦把 `0` 當成已經看過的最大總和，後續任何負數都無法取代它。題目要求必須選滿 `k` 個元素，不能靠少選或不選得到 `0`。

#### 問題二：即使全部是正數，也可能漏掉第一個視窗

假設 `nums = [9, 5, 1]`、`k = 2`。第一個視窗 `[9, 5]` 的總和是 `14`，第二個視窗 `[5, 1]` 的總和是 `6`。

- 若用 `0` 初始化，第一次執行 `Math.Max` 時，`currentSum` 已經變成 `6`。程式只比較了 `0` 和 `6`，最後回傳 `3`。
- 若用 `currentSum` 初始化，右移前就記住了 `14`。右移後 `Math.Max(14, 6)` 仍是 `14`，正確回傳 `7`。

只把 `0` 改成 `int.MinValue` 也會漏掉第一個視窗，因為第一次比較仍然只看得到第二個視窗的 `6`。

#### 為什麼設成 0 仍然能通過官方範例？

官方範例的三個視窗總和依序為 `2、51、42`。兩種寫法只在起點不同，第二個視窗的 `51` 比兩個起點都大，剛好掩蓋了錯誤。

| 初始化方式 | 第一個視窗算完後的 `maxSum` | 第一次右移後 | 第二次右移後 | 回傳值 |
| --- | ---: | ---: | ---: | ---: |
| `maxSum = 0` | 0 | 51 | 51 | 12.75 |
| `maxSum = currentSum` | 2 | 51 | 51 | 12.75 |

要單獨檢查初始化，可以用專案裡最短的案例 `nums = [5]`、`k = 1`。此時 `k == nums.Length`，第二個迴圈執行零次。用 `0` 初始化就回傳 `0`，用第一個視窗的總和初始化才會回傳 `5`。

### 步驟 3：先右移，再更新最大總和

第一個視窗已涵蓋索引 `0` 到 `k - 1`，所以下一個要加入的索引是 `right = k`。迴圈持續到 `right = nums.Length - 1`，讓最後一個元素也能進入視窗。

```csharp
currentSum += nums[right] - nums[right - k];
maxSum = Math.Max(maxSum, currentSum);
```

第一行算出新視窗的總和，第二行將它和過去的最佳結果比較。`currentSum` 可以變大或變小，`maxSum` 只會維持原值或變大。

### 步驟 4：最後才計算平均值

所有視窗都除以同一個正整數 `k`，大小順序不變。例如 `51 > 42 > 2`，除以 4 後仍有 `12.75 > 10.5 > 0.5`。因此只需要在最後做一次除法。

C# 會先根據運算元的型別執行除法，再把結果轉成方法的回傳型別。以 `maxSum = 51`、`k = 4` 為例：

| 回傳運算式 | 計算順序 | 回傳值 |
| --- | --- | ---: |
| `maxSum / k` | 兩個整數相除，小數部分被截去 | 12.0 |
| `(double)(maxSum / k)` | 先做整數除法，再轉型，已失去小數 | 12.0 |
| `(double)maxSum / k` | 先將 51 轉成 51.0，再做浮點數除法 | 12.75 |

## 索引推導：為什麼是 `nums[right - k]`？

核心更新式如下：

```csharp
currentSum += nums[right] - nums[right - k];
```

它等同於：

```csharp
currentSum = currentSum + nums[right] - nums[right - k];
```

也可以拆成兩個動作理解：

```csharp
currentSum -= nums[right - k]; // 移除離開視窗的左端元素
currentSum += nums[right];     // 加入新進入視窗的右端元素
```

### 舊視窗與新視窗

陣列索引從 `0` 開始。當目前要加入的新右端索引是 `right`，長度為 `k` 的新視窗範圍是：

```text
[right - k + 1, ..., right]
```

在加入 `right` 之前，舊視窗範圍是：

```text
[right - k, ..., right - 1]
```

兩個視窗的差異如下：

```text
舊視窗：[right-k,     right-k+1, ..., right-1]
新視窗：[             right-k+1, ..., right-1, right]
         ↑                                      ↑
       移除                                    加入
```

因此，應該移除舊視窗最左邊的 `nums[right - k]`，並加入新右端的 `nums[right]`。注意 `right - k` 不是固定的第 `k` 個元素，而是目前 `right` 往左數 `k` 個索引的位置。

### 為什麼不需要另外維護 `left`？

舊視窗的右端是 `right - 1`。若左端為 `left`，包含兩端的區間長度為 `(right - 1) - left + 1 = k`。整理後得到 `left = right - k`，因此只要知道 `right` 和固定的 `k`，就能直接找出離開的元素。

## 完整範例追蹤

```text
nums = [1, 12, -5, -6, 50, 3]
k = 4
```

第一次移動時，`right = 4`：

```text
索引：    0    1    2    3    4
移動前：[ 1,  12,  -5,  -6]  50
移動後：  1 [ 12,  -5,  -6,  50]
          ↑                    ↑
        移除                  加入
```

此時：

```text
right - k = 4 - 4 = 0
nums[right] = nums[4] = 50
nums[right - k] = nums[0] = 1
```

所以總和從 `2` 更新為：

```text
2 + 50 - 1 = 51
```

第二次移動時，`right = 5`，移除 `nums[1] = 12`、加入 `nums[5] = 3`。下表對照每次更新完成後的兩個變數。

| `right` | 目前視窗 | 移除 | 加入 | `currentSum` | `maxSum` |
| ---: | --- | ---: | ---: | --- | ---: |
| 初始 | `[1, 12, -5, -6]` | — | — | `2` | 2 |
| 4 | `[12, -5, -6, 50]` | 1 | 50 | `2 + 50 - 1 = 51` | 51 |
| 5 | `[-5, -6, 50, 3]` | 12 | 3 | `51 + 3 - 12 = 42` | 51 |

最後一個視窗的總和降到 `42`，但最大總和仍是 `51`。答案為 `51.0 / 4 = 12.75`。

## 容易出錯的地方與核心不變量

如果誤寫成 `nums[right - k + 1]`，第一次移動時會減去 `nums[1] = 12`。但 `12` 仍然留在新視窗中，真正應該離開的是索引 `0` 的 `1`，因此視窗內容與總和都會錯誤。

### 每次右移後，兩個總和分別代表什麼？

- 更新 `currentSum` 後，它只計算目前視窗（索引 `right - k + 1` 到 `right`）的總和。
- 更新 `maxSum` 後，它記錄從第一個視窗到目前視窗的最大總和。因此即使最後一個視窗的總和較小，也要用 `maxSum` 計算答案。

## 特殊情況

| 情況 | 範例 | 執行結果 |
| --- | --- | --- |
| `k = 1` | `[-1, -2]` | 每個元素自成一個視窗，最大值為 `-1` |
| `k = n` | `[7, -3, 10]`，`k = 3` | 只有第一個視窗，跳過第二個迴圈，回傳 `14.0 / 3` |
| 全部為負數 | `[-8, -6, -7]`，`k = 2` | 最大總和為 `-13`，回傳 `-6.5` |
| 最後一個視窗最大 | `[0, 4, 0, 3, 2]`，`k = 2` | 最後加入 `2` 後，`[3, 2]` 的總和為 `5`，回傳 `2.5` |

## 複雜度與數值範圍

- **時間為 O(n)**。第一個迴圈累加 `k` 次，第二個迴圈右移 `n - k` 次，合計 `k + (n - k) = n` 次迭代，涵蓋 `n - k + 1` 個視窗。
- **額外空間為 O(1)**。只使用固定數量的索引與總和變數，無須複製子陣列，也不會修改 `nums`。
- **總和可用 `int` 儲存**。依題目限制，視窗總和的絕對值最多為 `100000 × 10000 = 1,000,000,000`，進出元素的差值絕對值最多為 `20,000`，都在 C# 的 `int` 範圍內。

## 解題技巧與總結

遇到固定長度的連續區間問題，可以先觀察相鄰視窗有哪些計算能重用。本題每次只要更新兩端的差值。**累加從 0 開始，找最大值從第一個完整視窗開始。** 每次右移後再比較總和，最後用浮點數除法算出平均值。

## Acceptance harness

本題沒有正式測試專案；`Program.Main` 是確定性的 acceptance harness，會列印每個案例的輸入、預期值、實際值與 PASS/FAIL，並在任一案例失敗時設定非零結束碼。

| 案例名稱 | 輸入 | 預期結果 |
| --- | --- | --- |
| Official example | `nums = [1, 12, -5, -6, 50, 3], k = 4` | `12.75` |
| Minimum valid input | `nums = [5], k = 1` | `5` |
| k = 1 regression | `nums = [-1, -2], k = 1` | `-1` |
| All negative values | `nums = [-8, -6, -7], k = 2` | `-6.5` |
| k equals n | `nums = [7, -3, 10], k = 3` | `4.666667` |
| Last window wins | `nums = [0, 4, 0, 3, 2], k = 2` | `2.5` |
| Upper-bound spot check | `nums = [10000 x 100000], k = 100000` | `10000` |
| Input remains unchanged | `nums = [1, 12, -5, -6, 50, 3], k = 4` | `average = 12.75; nums = [1, 12, -5, -6, 50, 3]` |

## 建置與執行

在 `leetcode_643` 題目根目錄執行：

```bash
dotnet build leetcode_643/leetcode_643.csproj --nologo
dotnet run --no-build --project leetcode_643/leetcode_643.csproj
```

## 實際執行輸出

以下為本 README 撰寫前，以目前專案執行所取得的完整輸出：

```text
Case: Official example
Input: nums = [1, 12, -5, -6, 50, 3], k = 4
Expected: 12.75
Actual: 12.75
PASS
Case: Minimum valid input
Input: nums = [5], k = 1
Expected: 5
Actual: 5
PASS
Case: k = 1 regression
Input: nums = [-1, -2], k = 1
Expected: -1
Actual: -1
PASS
Case: All negative values
Input: nums = [-8, -6, -7], k = 2
Expected: -6.5
Actual: -6.5
PASS
Case: k equals n
Input: nums = [7, -3, 10], k = 3
Expected: 4.666667
Actual: 4.666667
PASS
Case: Last window wins
Input: nums = [0, 4, 0, 3, 2], k = 2
Expected: 2.5
Actual: 2.5
PASS
Case: Upper-bound spot check
Input: nums = [10000 x 100000], k = 100000
Expected: 10000
Actual: 10000
PASS
Case: Input remains unchanged
Input: nums = [1, 12, -5, -6, 50, 3], k = 4
Expected: average = 12.75; nums = [1, 12, -5, -6, 50, 3]
Actual: average = 12.75; nums = [1, 12, -5, -6, 50, 3]
PASS
Summary: 8/8 checks passed.
```

## 最終專案結構

```plaintext
leetcode_643/
├── .editorconfig
├── .gitattributes
├── .gitignore
├── .vscode/
│   ├── launch.json
│   └── tasks.json
├── AGENTS.md
├── README.md
├── docs/
│   ├── readme-template.md
│   └── superpowers/
│       ├── plans/
│       │   └── 2026-07-13-leetcode-643-net10-migration-implementation-plan.md
│       └── specs/
│           └── 2026-07-13-leetcode-643-net10-migration-design.md
└── leetcode_643/
    ├── Program.cs
    └── leetcode_643.csproj
```
