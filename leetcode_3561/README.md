# LeetCode 3561. Resulting String After Adjacent Removals

## 題目說明

給定一個只含小寫英文字母的字串 `s`。每一輪從目前的字串找出**起始位置最靠左**的合格字元對並移除。合格的兩個字元必須在字串中緊鄰，也必須在英文字母表中相鄰。字母順序不限，所以 `ab` 和 `ba` 都能移除。字母表視為環狀，因此 `az` 和 `za` 也能移除。

移除一對後，左右兩側的剩餘字元會接在一起，可能產生新的合格字元對。重複操作，直到整個字串沒有合格的字元對，並回傳剩餘字串。若所有字元都被移除，回傳 `""`。

- `1 <= s.length <= 10^5`
- `s` 只包含小寫英文字母 `a` 到 `z`。

[LeetCode 官方題目](https://leetcode.com/problems/resulting-string-after-adjacent-removals/)

## 共同解題思路

直接照題意操作時，每移除一對字元，原本被隔開的左右兩側就可能接出新的一對。例如 `adcb` 移除 `dc` 後，`a` 和 `b` 才首次在字串中相鄰。由左往右掃描時，只要保留已讀字元中尚未移除的部分，就能在讀到 `b` 時立即與最後留下的 `a` 比較。

兩種實作都用 `AreConsecutive` 判斷字母是否相鄰。對兩個小寫字母做減法並取絕對值，差值為 `1` 代表一般相鄰，例如 `ab` 和 `ba`，差值為 `25` 代表環狀字母表首尾相鄰，例如 `az` 和 `za`。取絕對值後，兩個字元的先後順序不影響結果。

### 為什麼符合最左優先

每讀入一個字元前，堆疊內部已經沒有可移除的配對。此時題目中的目前字串，可以看成「堆疊中的剩餘前綴」接上「尚未讀取的後綴」。把未讀後綴的第一個字元拿來和堆疊頂端比較，相當於檢查兩段的交界。

如果交界能配對，堆疊內部沒有更靠左的配對，未讀部分內的任何配對也都起始於交界右側。因此這就是題目要求移除的最左配對。如果交界無法配對，將目前字元推入只會多出這一組相鄰字元，而這組剛剛已確認無法移除，所以堆疊內部仍然沒有可移除的配對。

配對成功時，兩個字元分別是堆疊頂端和目前字元。移除頂端只會縮短堆疊，其餘堆疊字元的相鄰關係不變。新的交界會在下一次讀入時檢查，因此仍能處理連鎖移除。所有字元讀完後，堆疊就是已完成全部移除的字串。

## 解法一：用 `StringBuilder` 模擬堆疊

`ResultingString` 用 `StringBuilder` 儲存尚未移除的字元。字元從左到右的順序就是堆疊底端到頂端的順序。容量預先設為 `s.Length`，足以容納原字串的全部字元。

1. 堆疊有字元時，以 `remaining[remaining.Length - 1]` 取得頂端。若頂端與目前字元可以配對，執行 `remaining.Length--` 移除頂端，並略過目前字元。
2. 堆疊為空或兩個字元無法配對時，用 `Append` 把目前字元加入尾端。
3. 讀完後，直接呼叫 `ToString()` 依原順序回傳剩下的字元。

### ASCII 範例演示

下列圖中，堆疊右端是頂端。`[]` 表示空堆疊，`-` 表示已無未讀字元。

**範例 1　`abc` → `c`**

`ab` 和 `bc` 起初都符合條件。讀到 `b` 就能確認 `ab` 是最左配對，所以 `c` 會留下。

```text
Read   Before   Action             After   Unread
 a       []     push a              [a]      bc
 b      [a]     pop a, discard b     []       c
 c       []     push c              [c]       -

abc -> [ab]c -> c
```

**範例 2　`adcb` → `""`**

`a` 和 `d` 相差 `3`，所以先保留 `d`。讀到 `c` 時，`dc` 相差 `1`，移除後堆疊頂端回到 `a`。接著讀入 `b`，新形成的交界 `ab` 也可以移除。

```text
Read   Before   Action             After   Unread
 a       []     push a              [a]      dcb
 d      [a]     push d              [ad]      cb
 c      [ad]    pop d, discard c    [a]        b
 b      [a]     pop a, discard b     []        -

adcb -> a[dc]b -> ab -> [ab] -> ""
```

**範例 3　`zadb` → `db`**

`z` 和 `a` 相差 `25`，符合環狀相鄰。之後留下的 `d` 和 `b` 相差 `2`，因此兩個字元都保留。

```text
Read   Before   Action             After   Unread
 z       []     push z              [z]      adb
 a      [z]     pop z, discard a     []       db
 d       []     push d              [d]        b
 b      [d]     push b              [db]       -

zadb -> [za]db -> db
```

## 解法二：直接使用 `Stack<char>`

`ResultingStringWithStack` 建立容量為 `s.Length` 的 `Stack<char>`。堆疊底端對應剩餘字串最左邊的字元，頂端對應最右邊的字元。讀到新字元時，只需比較這個最右邊的字元。

1. 呼叫 `TryPeek(out char top)` 查看頂端。若堆疊為空，`TryPeek` 回傳 `false`，直接進到 `Push`。
2. 若頂端與目前字元能配對，呼叫 `Pop()` 移除頂端，再用 `continue` 略過目前字元。這樣就完成一次成對移除。
3. 若堆疊為空或配對失敗，呼叫 `Push(current)` 保留目前字元，供下一個字元比較。
4. 讀完後，`ToArray()` 會從頂端往底端取值。呼叫 `Array.Reverse` 將陣列改為底端到頂端的順序，再用 `new string(result)` 建立結果。堆疊為空時，這一步回傳 `""`。

### ASCII 範例演示

下列圖中，堆疊由左至右依序是底端到頂端，`[]` 表示空堆疊。

**連鎖移除　`adcb` → `""`**

`c` 和頂端的 `d` 配對後，頂端回到 `a`。因此下一次 `TryPeek` 會取得 `a`，讓 `b` 再移除一對。

```text
Read   Before   TryPeek   Action                 After
 a       []     empty     Push(a)                 [a]
 d      [a]     a         Push(d)                 [ad]
 c      [ad]    d         Pop(d), discard c       [a]
 b      [a]     a         Pop(a), discard b        []

ToArray() -> [] -> Array.Reverse -> [] -> ""
```

**環狀相鄰與輸出順序　`zadb` → `db`**

`a` 讀入時會和頂端的 `z` 配對。之後 `d` 先推入、`b` 後推入，因此堆疊頂端為 `b`。直接取出的陣列順序是 `bd`，反轉後才得到 `db`。

```text
Read   Before   TryPeek   Action                 After
 z       []     empty     Push(z)                 [z]
 a      [z]     z         Pop(z), discard a        []
 d       []     empty     Push(d)                 [d]
 b      [d]     d         Push(b)                 [db]

ToArray() -> [b, d] -> Array.Reverse -> [d, b] -> "db"
```

## 複雜度與實作比較

令 `n` 為原字串長度，`k` 為剩餘字元數。兩種實作各掃描 `n` 個字元一次，並且都預配置可容納 `n` 個字元的容量。

| 實作 | 輸出步驟 | 時間 | 額外空間 |
| --- | --- | --- | --- |
| `StringBuilder` | `ToString()` 依原順序複製 `k` 個字元 | `O(n)` | `O(n)` |
| `Stack<char>` | 複製到長度為 `k` 的陣列、原地反轉，再建立結果字串 | `O(n)` | `O(n)`，包含長度為 `k` 的暫存陣列 |

## 建置與執行測試

使用 .NET 11 SDK，在此 README 所在目錄執行下列指令。`Main` 會讓兩種解法各執行同一批 10 筆測資。

```sh
dotnet build leetcode_3561/leetcode_3561.csproj
dotnet run --project leetcode_3561/leetcode_3561.csproj
```

| 測試條件 | 輸入 | 預期輸出 |
| --- | --- | --- |
| 官方範例 1，最左優先 | `abc` | `c` |
| 官方範例 2，連鎖移除 | `adcb` | `""` |
| 官方範例 3，環狀相鄰 | `zadb` | `db` |
| 單一字元 | `q` | `q` |
| 環狀相鄰正向 | `az` | `""` |
| 環狀相鄰反向 | `za` | `""` |
| 中間配對不同的連鎖移除 | `acdb` | `""` |
| 沒有可移除的字元對 | `ace` | `ace` |
| 重複字元 | `aa` | `aa` |
| 長度上限 | `ac` 重複 50,000 次 | 完整保留原字串 |

實測建置成功，0 個警告、0 個錯誤。執行輸出如下，結束碼為 `0`。若任一測資失敗，程式會標示 `[FAIL]` 並以 `1` 結束。

```text
[PASS] StringBuilder | 官方範例 1（最左優先）
[PASS] StringBuilder | 官方範例 2（連鎖移除）
[PASS] StringBuilder | 官方範例 3（環狀相鄰）
[PASS] StringBuilder | 單一字元
[PASS] StringBuilder | 環狀相鄰 az
[PASS] StringBuilder | 環狀相鄰 za
[PASS] StringBuilder | 連鎖移除 acdb
[PASS] StringBuilder | 沒有可移除的字元對
[PASS] StringBuilder | 重複字元
[PASS] StringBuilder | 長度上限 100,000
[PASS] Stack<char> | 官方範例 1（最左優先）
[PASS] Stack<char> | 官方範例 2（連鎖移除）
[PASS] Stack<char> | 官方範例 3（環狀相鄰）
[PASS] Stack<char> | 單一字元
[PASS] Stack<char> | 環狀相鄰 az
[PASS] Stack<char> | 環狀相鄰 za
[PASS] Stack<char> | 連鎖移除 acdb
[PASS] Stack<char> | 沒有可移除的字元對
[PASS] Stack<char> | 重複字元
[PASS] Stack<char> | 長度上限 100,000
20/20
```
