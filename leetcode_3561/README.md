# LeetCode 3561. Resulting String After Adjacent Removals

## 題目說明

給定一個只含小寫英文字母的字串 `s`。每一輪從目前的字串找出**起始位置最靠左**的合格字元對並移除。合格的兩個字元必須在字串中緊鄰，也必須在英文字母表中相鄰。字母順序不限，所以 `ab` 和 `ba` 都能移除。字母表視為環狀，因此 `az` 和 `za` 也能移除。

移除一對後，左右兩側的剩餘字元會接在一起，可能產生新的合格字元對。重複操作，直到整個字串沒有合格的字元對，並回傳剩餘字串。若所有字元都被移除，回傳 `""`。

- `1 <= s.length <= 10^5`
- `s` 只包含小寫英文字母 `a` 到 `z`。

[LeetCode 官方題目](https://leetcode.com/problems/resulting-string-after-adjacent-removals/)

## 共同解題思路

直接照題意操作時，每移除一對字元，原本被隔開的左右兩側就可能接出新的一對。例如 `adcb` 移除 `dc` 後，`a` 和 `b` 才首次在字串中相鄰。由左往右掃描時，只要保留已讀字元中尚未移除的部分，就能在讀到 `b` 時立即與最後留下的 `a` 比較。

### `AreConsecutive` 如何算出字母的距離

兩種實作都用這個方法判斷兩個小寫英文字母是否在環狀字母表中相鄰。

```csharp
private static bool AreConsecutive(char first, char second)
{
    int difference = Math.Abs(first - second);
    // 差 1 代表一般相鄰，差 25 則代表環狀字母表首尾的 a 和 z。
    return difference == 1 || difference == 25;
}
```

在 C# 裡，`char` 相減時，兩個運算元會**自動轉成 `int`**。所以 `first - second` 等同於 `(int)first - (int)second`。例如 `'c' - 'd'` 是 `99 - 100`，結果為 `-1`。交換順序會得到 `1`，經過 `Math.Abs` 取絕對值後，兩者的距離都是 `1`。

`char - 'a'` 也用到了同樣的轉換，它把字母換成從 `0` 開始的索引，例如 `'a' - 'a'` 是 `0`，`'c' - 'a'` 是 `2`，`'z' - 'a'` 是 `25`。兩個字元各自減去相同的基準值，再相減，距離會保持相同。

| 算法 | 以 `c` 和 `d` 為例 | 絕對差 |
| --- | --- | ---: |
| 直接用字元值相減 | `99 - 100` | `1` |
| 先減 `'a'` 取得索引，再相減 | `2 - 3` | `1` |

- 差 `1` 是一般相鄰，例如 `ab` 或 `ba`。
- 差 `25` 是環狀首尾相鄰，例如 `az` 或 `za`。兩個字元的值分別是 `97` 和 `122`，不論順序，絕對差都是 `25`。
- 其他差值都不能配對，例如 `ac` 的差是 `2`，`aa` 的差是 `0`。

### 為什麼符合最左優先

每讀入一個字元前，堆疊內部已經沒有可移除的配對。此時題目中的目前字串，可以看成「堆疊中的剩餘前綴」接上「尚未讀取的後綴」。把未讀後綴的第一個字元拿來和堆疊頂端比較，相當於檢查兩段的交界。

如果交界能配對，堆疊內部沒有更靠左的配對，未讀部分內的任何配對也都起始於交界右側。因此這就是題目要求移除的最左配對。如果交界無法配對，將目前字元推入只會多出這一組相鄰字元，而這組剛剛已確認無法移除，所以堆疊內部仍然沒有可移除的配對。

配對成功時，兩個字元分別是堆疊頂端和目前字元。移除頂端只會縮短堆疊，其餘堆疊字元的相鄰關係不變。新的交界會在下一次讀入時檢查，因此仍能處理連鎖移除。所有字元讀完後，堆疊就是已完成全部移除的字串。

## 解法一：用 `StringBuilder` 模擬堆疊

`ResultingString` 用 `StringBuilder` 儲存已讀且尚未移除的字元。字元從左到右的順序就是堆疊底端到頂端的順序。

```csharp
public string ResultingString(string s)
{
    StringBuilder remaining = new StringBuilder(s.Length);
    foreach (char current in s)
    {
        // 已處理的前綴沒有可移除的字元對，新字元只能和堆疊頂端形成新的配對。
        if (remaining.Length > 0 && AreConsecutive(remaining[remaining.Length - 1], current))
        {
            // 彈出堆疊頂端並略過目前字元，下一個字元會和新的頂端比較。
            remaining.Length--;
            continue;
        }

        remaining.Append(current);
    }

    return remaining.ToString();
}
```

1. **建立空的 `remaining`。** `new StringBuilder(s.Length)` 預先配置可容納全部輸入字元的空間。剛建立時，裡面還沒有字元，所以 `remaining.Length` 是 `0`。
2. **從 `s` 讀取下一個字元。** `foreach` 的 `current` 是這一輪剛從原字串讀到的字元，此時還沒有加進 `remaining`。
3. **先確認堆疊有字元，再比對尾端。** `&&` 會短路，如果 `remaining.Length > 0` 為假，右邊就不會存取索引。有字元時，`remaining[remaining.Length - 1]` 會取得最後一個字元，例如 `remaining` 是 `"ad"` 時，長度是 `2`，尾端字元 `'d'` 的索引是 `1`。
4. **能配對時，移除兩個字元。** `remaining.Length--` 截掉已存進去的尾端字元，`continue` 則跳過下方的 `Append(current)` 並進入下一輪。因此尾端字元被移除，`current` 也被略過。
5. **堆疊為空或無法配對時，保留 `current`。** `Append(current)` 把它加到尾端，供下一輪比較。讀完所有字元後，`ToString()` 依原順序回傳剩餘字元，若全部移除就回傳 `""`。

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

**連鎖移除為什麼只需要外層 `foreach`？**

讀到 `c` 並移除 `dc` 的當下，`remaining` 是 `"a"`，未讀部分是 `"b"`。兩段接起來就是題目中的目前字串 `"ab"`。外層 `foreach` 下一輪讀到 `b`，才會用新的尾端 `a` 消除這一對。

如果直接修改整個字串，每次刪除後都可以用 `while` 繼續尋找當前最靠左的配對。在堆疊寫法中，每輪的 `current` 最多只會參與一次移除。例如 `bdc` 會先保留 `b` 和 `d`，接著移除 `dc`，正確結果是 `"b"`。如果在同一輪用內層 `while` 拿已消除的 `c` 跟新的尾端 `b` 比較，就會因為 `bc` 相鄰而誤刪 `b`。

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

兩種寫法共用同一個堆疊演算法。解法一用 `StringBuilder` 的尾端模擬堆疊頂端，這個解法直接使用 `Stack<char>`。堆疊從底端到頂端，就是剩餘字元在原字串中由左到右的順序。

| 操作 | `StringBuilder` | `Stack<char>` |
| --- | --- | --- |
| 確認有字元並查看頂端 | 先確認 `remaining.Length > 0`，再讀取 `remaining[remaining.Length - 1]` | `remaining.TryPeek(out char top)` |
| 移除頂端 | `remaining.Length--` | `remaining.Pop()` |
| 把目前字元放到頂端 | `remaining.Append(current)` | `remaining.Push(current)` |

```csharp
public string ResultingStringWithStack(string s)
{
    Stack<char> remaining = new Stack<char>(s.Length);
    foreach (char current in s)
    {
        if (remaining.TryPeek(out char top) && AreConsecutive(top, current))
        {
            remaining.Pop();
            continue;
        }

        remaining.Push(current);
    }

    // ToArray 由頂端往底端取值，反轉後才是原字串由左到右的順序。
    char[] result = remaining.ToArray();
    Array.Reverse(result);
    return new string(result);
}
```

### `TryPeek(out char top)` 怎麼讀？

`TryPeek` 回傳 `bool`，表示是否成功取得頂端。`out char top` 在呼叫時宣告 `top`，並讓方法把值寫進這個變數。

| 堆疊狀態 | `TryPeek` 回傳值 | `top` 的值 |
| --- | --- | --- |
| 有字元，頂端是 `'d'` | `true` | `'d'` |
| 空堆疊 | `false` | `char` 的預設值 `\0` |

`&&` 會從左往右判斷。空堆疊時，`TryPeek` 回傳 `false`，右邊的 `AreConsecutive(top, current)` 會被跳過，接著執行 `Push(current)`。有頂端時才會比對。查看時頂端仍留在堆疊中，配對成功才用 `Pop()` 移除它，再用 `continue` 略過本輪的 `Push(current)`，讓目前字元也一起被移除。

也可以先確認 `Count`，再用 `Peek()` 取得頂端。同樣靠 `&&` 短路，空堆疊時不會呼叫會拋出例外的 `Peek()`。

```csharp
if (remaining.Count > 0 && AreConsecutive(remaining.Peek(), current))
{
    remaining.Pop();
    continue;
}
```

兩種寫法每次檢查並取值都是 `O(1)`，整題時間都是 `O(n)`。實際耗時的差異需要量測。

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

`a` 讀入時會和頂端的 `z` 配對。之後 `d` 先推入、`b` 後推入，因此堆疊頂端為 `b`。`ToArray()` 從頂端往底端複製，所以先取到 `b`，再取到 `d`。`Array.Reverse(result)` 原地反轉陣列，讓 `new string(result)` 依原順序建立字串。

```text
Read   Before   TryPeek   Action                 After
 z       []     empty     Push(z)                 [z]
 a      [z]     z         Pop(z), discard a        []
 d       []     empty     Push(d)                 [d]
 b      [d]     d         Push(b)                 [db]

ToArray() -> [b, d] -> Array.Reverse -> [d, b] -> "db"
```

漏掉 `Array.Reverse(result)` 時，`zadb` 會回傳 `"bd"`，正確答案是 `"db"`。`abc` 的結果只有一個字元，`adcb` 的結果是空字串，反轉前後都一樣，所以這兩個範例驗不出這個錯誤。`zadb` 同時驗證 `za` 的環狀相鄰和剩餘字元的輸出順序。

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
