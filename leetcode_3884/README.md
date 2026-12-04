# LeetCode 3884. First Matching Character From Both Ends

## 題目說明

給定字串 `s`，長度為 `n`。索引從 `0` 開始。對每個索引 `i`，比較 `s[i]` 和距離右端同樣遠的 `s[n - 1 - i]`。回傳字元相同的最小索引 `i`，沒有符合條件時回傳 `-1`。

奇數長度的字串有一個中央位置。它的對稱索引就是自己，所以奇數長度一定有答案。偶數長度的字串只有兩個不同位置組成的對稱配對，全部比較失敗時才會回傳 `-1`。

[LeetCode 題目](https://leetcode.com/problems/first-matching-character-from-both-ends/) · [題目與官方範例筆記](./PROBLEM_DESCRIPTION.md)

### 限制條件

- `1 <= s.Length <= 100`。
- `s` 只含小寫英文字母 `a` 到 `z`。

## 解法一：單索引

### 推導對稱索引

左端索引是 `0`，右端索引是 `n - 1`。左邊往右走 `i` 格得到 `i`，右邊往左走 `i` 格得到 `n - 1 - i`。因此只要讓 `i` 從 `0` 開始遞增，就能依序比較首尾、次外層，再逐步往中央靠近。

兩個索引的和固定是 `n - 1`。假設 `n = 6`，`i = 2` 時會比較 `(2, 3)`，`i = 3` 時則會比較 `(3, 2)`。這兩次是同一組字元，且左側索引 `2` 較小。因此每組只需要比較左側索引一次。

### 決定迴圈上界

`FirstMatchingIndex` 使用 `i < (n + 1) / 2`。C# 的整數除法會捨去小數部分，這個上界等於將 `n / 2` 向上取整。

| 長度 | 對稱位置 | `(n + 1) / 2` | 檢查的 `i` |
| --- | --- | --- | --- |
| `6` | `(0, 5)`、`(1, 4)`、`(2, 3)` | `3` | `0`、`1`、`2` |
| `7` | `(0, 6)`、`(1, 5)`、`(2, 4)`、`(3, 3)` | `4` | `0`、`1`、`2`、`3` |
| `1` | `(0, 0)` | `1` | `0` |

偶數長度會在兩個索引交錯前停止。奇數長度會比較到兩個索引相遇的位置。以 `n = 7` 為例，若用 `i < n / 2`，上界是 `3`，迴圈只會檢查 `0` 到 `2`，因此漏掉 `(3, 3)`。

#### 和官方寫法 `i <= n / 2` 的差異

官方寫法 `i <= n / 2` 也能得到正確答案。下表列出沒有提前回傳時，各自會檢查的索引。

| 字串與長度 | 官方 `i <= n / 2` | 本專案 `i < (n + 1) / 2` |
| --- | --- | --- |
| `abc`，`n = 3` | `0`、`1` | `0`、`1` |
| `abcdab`，`n = 6` | `0`、`1`、`2`、`3` | `0`、`1`、`2` |

- **奇數長度**。兩種寫法都會檢查中央位置。以 `abc` 為例，C# 的 `3 / 2` 等於 `1`，所以官方的 `i <= 1` 和本專案的 `i < 2` 都會比較 `(1, 1)`，得到答案 `1`。原先的 `i < n / 2` 在這裡只會檢查 `i = 0`，因而漏掉中央字元。
- **偶數長度**。以 `abcdab` 為例，官方寫法在 `i = 2` 比較 `(2, 3)`，接著在 `i = 3` 比較 `(3, 2)`。如果前一輪相同，程式早已回傳 `2`。如果前一輪不同，交換比較順序後依然不同。本專案在 `i = 2` 比較完就能結束，因此每組對稱位置最多比較一次。

兩種寫法的最壞時間複雜度都是 `O(n)`，額外空間複雜度都是 `O(1)`。偶數長度且一路沒有配對成功時，本專案的寫法少比較一輪。

[力扣官方題解](https://leetcode.cn/problems/first-matching-character-from-both-ends/solutions/4060275/shuang-duan-zi-fu-pi-pei-by-leetcode-sol-uc3k/)

### 找到答案並提早結束

每次迴圈開始時，比目前 `i` 小的索引都已檢查過，而且都沒有命中。一旦 `s[i] == s[n - 1 - i]`，即可直接回傳 `i`。如果迴圈走完，每組對稱位置都已檢查，這時回傳 `-1`。

```text
i = 0
  |
  v
i < (n + 1) / 2? -- no --> return -1
  |
 yes
  v
right = n - 1 - i
  |
  v
s[i] == s[right]? -- yes --> return i
  |
  no
  v
i = i + 1 --> check the loop bound again
```

- 時間複雜度為 `O(n)`，最多比較 `(n + 1) / 2` 次。若首尾相同，只比較一次。
- 額外空間複雜度為 `O(1)`，直接以索引讀取原字串。

## 單索引的官方範例演示

### 範例一 `abcacbd` 回傳 `1`

首尾字元 `a` 和 `d` 不同。往內一格後，索引 `1` 和 `5` 都是 `b`，所以回傳 `1`。內側的 `(2, 4)` 也都是 `c`，但其左側索引較大，迴圈在第一次命中時就已結束。

```text
index : 0 1 2 3 4 5 6
s     : a b c a c b d
i = 0 : L           R   s[0] != s[6]  -> next
i = 1 :   L       R     s[1] == s[5]  -> return 1
```

### 範例二 `abc` 回傳 `1`

首尾的 `a` 和 `c` 不同。第二輪的右側索引是 `3 - 1 - 1 = 1`，左右都指向中央的 `b`，所以回傳 `1`。

```text
index : 0 1 2
s     : a b c
i = 0 : L   R   s[0] != s[2]  -> next
i = 1 :   *     s[1] == s[1]  -> return 1

* = both indices
```

### 範例三 `abcdab` 回傳 `-1`

三組對稱字元依序為 `a` 和 `b`、`b` 和 `a`、`c` 和 `d`，每組都不同。第三輪結束後 `i` 變成 `3`，迴圈條件 `3 < (6 + 1) / 2` 不成立，因此回傳 `-1`。

```text
index : 0 1 2 3 4 5
s     : a b c d a b
i = 0 : L         R   s[0] != s[5]  -> next
i = 1 :   L     R     s[1] != s[4]  -> next
i = 2 :     L R       s[2] != s[3]  -> next
i = 3 :               loop ends    -> return -1
```

## 解法二：雙指標

### 指標如何移動

`FirstMatchingIndexTwoPointers` 將 `left` 放在索引 `0`，`right` 放在索引 `s.Length - 1`。每輪先比較 `s[left]` 和 `s[right]`。相同就回傳 `left`，不同就讓 `left++` 和 `right--`。左側索引每輪增加一格，因此第一個命中的索引就是最小索引。

初始時 `left + right == n - 1`。每輪左側加 `1`，右側減 `1`，總和維持不變，所以右側位置一直等於 `n - 1 - left`。

迴圈條件 `left <= right` 包含兩種情形。`left < right` 時比較兩個不同位置，`left == right` 時比較中央字元和自己。偶數長度若一直沒有匹配，指標會交錯成 `left > right`，此時每組對稱位置都已比較，回傳 `-1`。

### 官方範例的指標移動

`abcacbd` 的首尾不同。左右各移一格後，兩個指標都指向 `b`，所以回傳 `1`。

```text
index : 0 1 2 3 4 5 6
s     : a b c a c b d
(0,6) : L           R   a != d  -> move inward
(1,5) :   L       R     b == b  -> return 1
```

`abc` 的首尾不同。兩個指標在索引 `1` 相遇，`left <= right` 仍成立，因此會比較中央字元和自己。

```text
index : 0 1 2
s     : a b c
(0,2) : L   R   a != c  -> move inward
(1,1) :   *     b == b  -> return 1

* = both pointers
```

`abcdab` 的三組對稱字元都不同。比較完 `(2, 3)` 後，指標移到 `(3, 2)`，迴圈條件失敗，所以回傳 `-1`。

```text
index : 0 1 2 3 4 5
s     : a b c d a b
(0,5) : L         R   a != b  -> move inward
(1,4) :   L     R     b != a  -> move inward
(2,3) :     L R       c != d  -> move inward
(3,2) :     R L       left > right  -> return -1
```

## 解法比較

| 解法 | 如何取得對稱位置 | 最壞時間 | 額外空間 |
| --- | --- | --- | --- |
| 單索引 `FirstMatchingIndex` | 從 `i` 計算 `n - 1 - i`，用 `(n + 1) / 2` 控制比較次數。 | `O(n)` | `O(1)` |
| 雙指標 `FirstMatchingIndexTwoPointers` | 同步移動 `left` 和 `right`，用 `left <= right` 控制是否繼續。 | `O(n)` | `O(1)` |

單索引寫法能直接對照題目公式。雙指標寫法則把中央相遇和指標交錯直接表達在迴圈條件中。

## 建置與執行

使用 .NET 11 SDK，在放置本 README 的目錄執行以下指令。`Main` 會以相同六筆內建案例驗證兩種解法，無需傳入參數。每筆案例的 `singleIndex` 和 `twoPointers` 都與 `expected` 一致時才算通過。全部通過時程序結束碼為 `0`，有任一筆失敗時為 `1`。

```powershell
dotnet build leetcode_3884/leetcode_3884.csproj
dotnet run --project leetcode_3884/leetcode_3884.csproj
```

| 測試情境 | 輸入 | 預期值 |
| --- | --- | --- |
| 多組匹配，取最小索引 | `abcacbd` | `1` |
| 只有奇數長度的中央字元匹配 | `abc` | `1` |
| 偶數長度且所有對稱位置都不同 | `abcdab` | `-1` |
| 首尾字元相同 | `abba` | `0` |
| 單一字元和自己配對 | `a` | `0` |
| 長度上限，最後一組才匹配 | `51` 個 `a` 後接 `49` 個 `b` | `49` |

長度上限案例的索引 `0` 到 `48` 都會比較到右半部的 `b`。到了 `(49, 50)`，兩個位置都是 `a`，因此第一次命中是索引 `49`。

實際執行輸出如下。

```text
[PASS] First of multiple matches | s="abcacbd" | expected=1 | singleIndex=1 | twoPointers=1
[PASS] Odd-length center match | s="abc" | expected=1 | singleIndex=1 | twoPointers=1
[PASS] Even-length no match | s="abcdab" | expected=-1 | singleIndex=-1 | twoPointers=-1
[PASS] Match at index zero | s="abba" | expected=0 | singleIndex=0 | twoPointers=0
[PASS] Single character | s="a" | expected=0 | singleIndex=0 | twoPointers=0
[PASS] Maximum length, innermost match | s="aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaabbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb" | expected=49 | singleIndex=49 | twoPointers=49
6/6 tests passed.
```
