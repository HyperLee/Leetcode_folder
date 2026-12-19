# LeetCode 1961 · 判斷字串是否為陣列的前綴字串

[原題 Check If String Is a Prefix of Array](https://leetcode.com/problems/check-if-string-is-a-prefix-of-array/) · [完整題目與範例](PROBLEM.md) · [C# 程式碼與測試](leetcode_1961/Program.cs)

給定字串 `s` 和字串陣列 `words`，能否從索引 0 開始，依序串接前 `k` 個**完整單字**，恰好得到 `s`？只要存在一個符合條件的 `k`，就回傳 `true`，否則回傳 `false`。其中 `1 ≤ k ≤ words.Length`，不能跳過單字、調換順序或只取一部分。

## 從單字邊界理解題意

假設 `words = ["ab", "cd", "ef"]`。先看可以停在哪裡，再看內容是否相同。

```text
words     | a b | c d | e f |
length    0     2     4     6
k               1     2     3
prefix         ab    abcd  abcdef
```

- `"abcd"` 到達第二個單字的結尾，且內容相同，回傳 `true`。後面的 `"ef"` 可以不取。
- `"abc"` 的前三個字元都吻合，但長度 3 落在 `"cd"` 中間，回傳 `false`。直接用整串的 `StartsWith(s)` 會誤判這個案例。
- `"abef"` 的長度 4 剛好對應第二個單字的結尾，但前兩個單字只能串成 `"abcd"`，回傳 `false`。

**解題出發點**是每個單字至少有一個字元，所以累積長度嚴格遞增。最多只有一個單字邊界能對應 `s.Length`。一旦超過就無法補救，剛好等長時則必須確認內容。五種解法的差別在於何時比對內容，以及保留多少資料。

### 限制條件

| 項目 | 限制 |
| --- | --- |
| 陣列長度 | `1 ≤ words.Length ≤ 100` |
| 單字長度 | `1 ≤ words[i].Length ≤ 20` |
| 目標長度 | `1 ≤ s.Length ≤ 1000` |
| 字元範圍 | 所有字串只包含小寫英文字母 `a` 到 `z` |

### 題目範例

兩例的目標都是 `s = "iloveleetcode"`。將 `"apples"` 從最後移到最前面，就改變了每一個合法前綴。

| `words` | 結果 | 原因 |
| --- | --- | --- |
| `["i", "love", "leetcode", "apples"]` | `true` | 取前三個單字，依序得到 `"i"`、`"ilove"`、`"iloveleetcode"`。 |
| `["apples", "i", "love", "leetcode"]` | `false` | 所有候選字串都以 `"apples"` 開頭，不能略過它。 |

## 解法一　逐個串接完整單字 `IsPrefixString`

每次多取一個完整單字，就得到下一個合法候選。這個寫法最直接，代價是反覆建立越來越長的字串。

```csharp
public bool IsPrefixString(string s, string[] words)
{
    string prefix = "";
    foreach (var word in words)
    {
        // 加入整個單字後才比對，避免把停在單字中間的字串當成合法前綴。
        prefix += word;
        if (prefix == s)
        {
            return true;
        }

        // 保留逐次串接的示範。若要在等長但內容不同時也停止，此處可改用 >=。
        // 前面的相等檢查已經處理成功的情況。
        if (prefix.Length > s.Length)
        {
            return false;
        }
    }
    return false;
}
```

### 為什麼每次只需要保留一個字串？

`prefix` 從空字串開始。第一輪加入 `words[0]`，第二輪再加入 `words[1]`。第 `k` 輪執行完 `prefix += word` 時，`prefix` 就是前 `k` 個完整單字的串接結果。每多讀一個單字，就依序產生一個更長的候選，已經比較過的候選可以直接捨棄。

1. 先加入整個單字，再檢查 `prefix == s`。C# 的字串相等比較會確認長度和內容，成功就立即回傳 `true`。
2. 若 `prefix.Length > s.Length`，後續候選只會更長，立即回傳 `false`。
3. 其他情況繼續讀下一個單字。走完整個陣列仍未命中，就回傳 `false`。

### 範例推演

除非另有說明，五種解法的推演都使用 `words = ["ab", "cd", "ef"]`。

| 目標 | 加入 `"ab"` | 再加入 `"cd"` | 再加入 `"ef"` |
| --- | --- | --- | --- |
| `"abcd"` | `"ab"` 太短 | `"abcd" == s`，成功 | 不執行 |
| `"abc"` | `"ab"` 太短 | `"abcd"` 長度 4 大於 3，失敗 | 不執行 |
| `"abef"` | `"ab"` 太短 | `"abcd"` 等長但不同，繼續 | `"abcdef"` 長度 6 大於 4，失敗 |

注意最後一列。理論上等長且內容不同時已可判定失敗，但現有程式的長度判斷用的是 `>`。若還有下一個單字，程式會再串接一次才停止。若想省去這次串接，可在 `prefix == s` 判斷之後把 `>` 改成 `>=`。順序很重要，若先用 `>=` 排除等長的候選，連正確答案 `"abcd"` 也會被拒絕。

## 解法二　逐字元比對 `IsPrefixString2`

把「先串接再比較」改成「邊讀邊比較」。外層決定單字邊界，內層只負責核對字元。

```csharp
public bool IsPrefixString2(string s, string[] words)
{
    // index 是已成功匹配的字元數，也是下一個要比對的字元在 s 中的位置。
    // 換到下一個單字時，從上次比對結束的位置繼續，不必重設 index。
    int index = 0;

    foreach (var word in words)
    {
        // 每次都必須取用完整單字。若 s 剩下的字元不足，就無法匹配。
        // 例如 s 為 "abc"，比對完 "ab" 後只剩 "c"，無法容納整個 "cd"。
        // 先檢查剩餘長度，也能確保下方讀取 s[index] 時不會超出範圍。
        if (word.Length > s.Length - index)
        {
            return false;
        }

        foreach (char c in word)
        {
            // 單字不能跳過或重新排序，任何一個字元不同就能確定匹配失敗。
            if (s[index] != c)
            {
                return false;
            }

            index++;
        }

        // 走到這裡，整個 word 的字元都已吻合，且剛好位於單字結尾。
        // 此時若 s 也已比對完，就符合題意，無須繼續讀取後面的單字。
        if (index == s.Length)
        {
            return true;
        }
    }

    // 所有單字都已用完，s 仍有尚未匹配的字元。
    return false;
}
```

### 如何省去串接？

只要記住已經比對成功的字元數 `index`，就知道下一個字元要和 `s[index]` 比較。每次開始處理新單字時，前面所有完整單字已經和 `s` 的前 `index` 個字元完全吻合。換單字時保留 `index`，才能接續上次的位置。

1. **先確認剩餘空間。** `s.Length - index` 是尚未比對的字元數。如果 `word.Length` 更大，就算前幾個字元相同，也無法放下一整個單字。這項檢查同時保證內層迴圈讀取 `s[index]` 時不會越界。
2. **逐字元確認內容。** 每次相同才將 `index` 加一。若不同，任何後續單字都無法改變先前的位置，直接回傳 `false`。
3. **整個單字比完才檢查成功。** 此時若 `index == s.Length`，代表所有內容吻合，而且剛好停在單字邊界。若單字全部用完仍未比完 `s`，就回傳 `false`。

### 範例推演

三例都先比對 `"ab"`。讀完 `'a'` 和 `'b'` 後，`index` 從 0 變成 2。接著要處理長度為 2 的 `"cd"`。

| 目標 | 剩餘字元數 | 處理 `"cd"` 的過程 | 結果 |
| --- | --- | --- | --- |
| `"abcd"` | `4 - 2 = 2` | `s[2]` 是 `'c'`，`index` 變 3。接著 `s[3]` 是 `'d'`，`index` 變 4。 | 單字結束且 `4 == 4`，成功 |
| `"abc"` | `3 - 2 = 1` | `2 > 1`，連 `'c'` 都不用比。 | 剩餘長度不足，失敗 |
| `"abef"` | `4 - 2 = 2` | 長度足夠，但 `s[2]` 是 `'e'`，與 `'c'` 不同。 | `index` 停在 2，失敗 |

## 解法三　用字典記錄完整前綴 `IsPrefixString3`

若想保留每輪產生的候選，可以用字典記錄前綴，再用目標字串查詢。這裡用它示範如何區分「找到鍵」與「讀取值」。

```csharp
public bool IsPrefixString3(string s, string[] words)
{
    // Key 是從 words[0] 累積到目前單字的完整字串，Value 是該字串的長度。
    // 例如依序加入 "ab" 和 "cd" 後，字典會記錄 "ab" → 2 和 "abcd" → 4。
    var prefixLengths = new Dictionary<string, int>();
    string prefix = "";

    foreach (var word in words)
    {
        // 每次加入一整個單字才記錄前綴，因此上例中的 "abc" 不會成為鍵。
        prefix += word;
        prefixLengths[prefix] = prefix.Length;

        // 前綴太短時，下一個單字仍可能補齊 s，必須繼續累積。
        // 一旦長度達到或超過目標，再加入單字只會更長，可以停止。
        // 此處用 break 保留查詢機會，因為長度相同仍須確認內容。
        if (prefix.Length >= s.Length)
        {
            break;
        }
    }

    // TryGetValue 會用完整的 s 查找鍵。即使 "abef" 和 "abcd" 都有 4 個字元，
    // 也不會把兩者視為同一個鍵。查無此鍵時，&& 會直接回傳 false。
    // 找到鍵就已保證長度相同，這裡保留長度檢查，示範如何讀取並使用 Value。
    return prefixLengths.TryGetValue(s, out int length) && length == s.Length;
}
```

### 為什麼用完整字串當鍵？

`Dictionary<string, int>` 的鍵是從第一個單字累積到目前的完整前綴，值是該前綴的長度。若只記錄長度，`"abcd"` 和 `"abef"` 都是 4，無法區分。以字串為鍵，就能在查詢時確認內容。

1. 加入整個單字後執行 `prefixLengths[prefix] = prefix.Length`。先存再判斷，才不會漏掉剛好等長的候選。
2. 當 `prefix.Length >= s.Length` 時用 `break` 跳出迴圈。這一步只決定何時停止建表，等長仍可能成功，所以要保留查詢機會。若一直太短，則在用完單字後查詢。
3. `TryGetValue(s, out int length)` 以完整的 `s` 查找。找不到時，`&&` 會短路，直接得到 `false`。找到時，鍵已等於 `s`，而值就是鍵長，因此 `length == s.Length` 必然成立。這個額外檢查示範如何使用取出的值。

### 範例推演

第一輪記錄 `"ab" → 2`。三個目標都比 2 長，因此第二輪都會再記錄 `"abcd" → 4`。

| 目標 | 停止建表的原因 | 查詢結果 |
| --- | --- | --- |
| `"abcd"` | `4 >= 4` | 有鍵 `"abcd"`，取出 4，長度相同，回傳 `true`。 |
| `"abc"` | `4 >= 3` | 從未在單字中間建立鍵 `"abc"`，回傳 `false`。 |
| `"abef"` | `4 >= 4` | 字典中有長度 4 的鍵，但沒有 `"abef"`，回傳 `false`。 |

單次查詢只要知道有沒有命中，直接比對就足夠。若只想示範集合查詢，`HashSet<string>.Contains` 也能表達相同的判斷，還能省下重複儲存的長度。兩種容器都仍需儲存完整前綴。

這個字典是方法內的區域變數，每次呼叫都會重建。若要對固定陣列反覆查詢不同目標，才值得考慮在方法外預先建立所有完整前綴並重用。現有版本會依目標長度提早停止，不能直接保證涵蓋更長的查詢。

## 解法四　用唯讀切片逐個比對單字 `IsPrefixString4`

### 1. 解題思路：還剩哪一段要比對？

解法二用 `index` 記住下一個要比對的位置。解法四直接用 `remaining` 表示從這個位置到 `s` 結尾的字元範圍。每輪先確認開頭符合**一個完整單字**，成功後才把範圍的起點往右移。

假設 `words = ["ab", "cd", "ef"]`。下圖用 `|` 分隔已匹配的部分與右側的 `remaining`。試著比較兩筆輸入在第二輪的差別。

```text
s         初始       匹配 "ab" 後     嘗試匹配 "cd"
"abcd"    |abcd  →   ab|cd        →   abcd|   ✓ 剛好用完
"abc"     |abc   →   ab|c         →   ab|c    ✗ 放不下完整的 "cd"
```

兩筆輸入都符合第一個單字，但只有 `"abcd"` 剛好在單字結尾用完。**比對一個單字成功，只能讓我們移動分隔線。移動後右側為空，才能判定整題成功。**

### 2. 完整程式碼

```csharp
public bool IsPrefixString4(string s, string[] words)
{
    ReadOnlySpan<char> remaining = s.AsSpan();
    foreach (var word in words)
    {
        // 剩餘長度不足或開頭內容不同時，StartsWith 都會失敗。
        if (!remaining.StartsWith(word.AsSpan(), StringComparison.Ordinal))
        {
            return false;
        }

        // 比對成功才移動切片起點，沿用原字串的記憶體，不複製字元。
        remaining = remaining[word.Length..];
        if (remaining.IsEmpty)
        {
            return true;
        }
    }

    return false;
}
```

### 3. 依照執行順序逐行理解

#### 建立唯讀切片與依序取出單字

`ReadOnlySpan<char> remaining = s.AsSpan();` 讓 `remaining` 一開始涵蓋整個 `s`。可以把它想成一個視窗，記錄從哪裡開始讀、能讀幾個字元。建立視窗不必複製字元。

`ReadOnly` 限制的是透過視窗改寫字元的操作。例如 `remaining[0] = 'z'` 無法編譯，但可以重新指派 `remaining`，讓它指向另一段範圍。

`foreach (var word in words)` 從 `words[0]` 依序取出單字。若這輪失敗，就不能跳過它再試下一個。例如 `"abef"` 匹配 `"ab"` 後，即使後面有 `"ef"`，也必須先通過 `"cd"` 的檢查。

#### `if (!remaining.StartsWith(word.AsSpan(), StringComparison.Ordinal))` 為何能提早結束？

這行問的是：**`s` 尚未匹配的部分，是否以目前這個完整的 `word` 開頭？** 例如 `remaining` 是 `"cdef"`、`word` 是 `"cd"`，只需確認開頭兩個字元相同。後面的 `"ef"` 留給下一輪。

| 程式片段 | 用途 |
| --- | --- |
| `remaining` | 目前要檢查的範圍。每輪都從這個視窗的索引 0 開始比對。 |
| `word.AsSpan()` | 將整個單字當成 `ReadOnlySpan<char>` 來讀，不複製字元，也不建立新字串。 |
| `StartsWith(...)` | 檢查開頭是否符合，回傳布林值。它不會搜尋其他位置，也不會移動視窗。 |
| `StringComparison.Ordinal` | 指定按字元值精確比對，區分大小寫，不受目前的語言文化設定影響。 |

注意 `if` 裡的 **`!` 會反轉結果**。`StartsWith` 回傳 `false` 時，才會進入 `if` 並結束整個方法。回傳 `true` 只代表這個單字符合，接下來還要切片，檢查是否已經用完 `s`。

| `remaining` | `word` | `StartsWith` | 接下來的動作 |
| --- | --- | --- | --- |
| `"cdef"` | `"cd"` | `true` | 切掉 `"cd"`，剩下 `"ef"`，繼續比對。 |
| `"cd"` | `"cd"` | `true` | 切片後為空，整個方法回傳 `true`。 |
| `"cdef"` | `"ef"` | `false` | 雖然末尾有 `"ef"`，但不能跳過開頭的 `"cd"`。 |
| `"c"` | `"cd"` | `false` | 剩餘長度放不下完整單字，直接回傳 `false`。 |

**比對方向也決定了切片是否安全。** 若把方向顛倒，`"cd"` 確實以 `"c"` 開頭，卻無法從 `"c"` 略過兩個字元。原程式以 `remaining` 為檢查對象，只有當 `remaining.Length >= word.Length` 且開頭內容相符時，才會執行切片。

#### `remaining = remaining[word.Length..];` 做了什麼？

**把剛剛比對成功的整個單字跳過，讓下一輪從尚未比對的第一個字元開始。** 假設 `remaining` 目前看到的是 `"abcdef"`，這一輪成功匹配 `word = "ab"`，那麼 `word.Length` 就是 2。

```text
目前的索引      0   1   2   3   4   5
remaining      a   b   c   d   e   f
               └───┘   └───────────┘
               略過     從索引 2 取到結尾
```

1. **先看右邊。** C# 的範圍語法 `[start..end]` 包含起點、不包含終點。省略 `end` 代表取到目前範圍的結尾。因此 `[2..]` 等同於這一輪的 `[2..6]`，會留下 `c d e f`。這裡的 2 是起始索引，不是要取出的字元數。
2. **再看左邊。** 右邊會回傳一個新的 `ReadOnlySpan<char>` 值，左邊的 `remaining =` 將它存回變數。下一輪的 `remaining[0]` 就是原本的 `s[2]`，也就是 `'c'`。若只呼叫 `remaining.Slice(2)` 卻沒有接住回傳值，原本的視窗仍會從 `'a'` 開始。
3. **每次都從目前的視窗算起。** 若下一個單字是 `"cd"`，再做一次 `[2..]` 就會從 `"cdef"` 移到 `"ef"`。此時已經跳過原字串的 4 個字元。

為什麼從 `word.Length` 開始？`"ab"` 已用掉索引 0、1，下一個字元就在索引 2。若用 `word.Length - 1`，就會把已匹配的 `'b'` 留給下一輪。

```text
s 的索引          0 1 2 3 4 5
s                 a b c d e f
匹配 "ab" 後          c d e f    remaining.Length = 4
目前切片的索引        0 1 2 3
再匹配 "cd" 後            e f    remaining.Length = 2
目前切片的索引            0 1
```

#### `if (remaining.IsEmpty)` 為何放在切片之後？

`remaining.IsEmpty` 等同於 `remaining.Length == 0`。當剩下的 `"cd"` 剛好匹配單字 `"cd"`，切片起點 2 等於長度。此時 `remaining[2..]` 合法，會得到空視窗。若寫成 `remaining[2]`，則是在讀取不存在的第三個字元，會越界。

切片後立即檢查，就能在用完 `s` 的那一輪回傳 `true`，即使還有其他單字也不必繼續。若視窗仍有字元，就回到 `foreach` 取下一個單字。

#### 迴圈內外的 `return false` 有何不同？

| 回傳位置 | 這時已經確定的事 |
| --- | --- |
| `StartsWith` 失敗時回傳 `false` | 目前的單字放不下，或開頭內容不同。這一輪沒有切片。 |
| `IsEmpty` 成立時回傳 `true` | 剛匹配完一個完整單字，且已用完 `s`。 |
| `foreach` 結束後回傳 `false` | 所有單字都匹配了，卻還有字元沒有對應的單字。 |

### 4. 執行流程圖

```mermaid
flowchart TD
    A["remaining = s.AsSpan()"] --> B{"還有下一個單字嗎？"}
    B -->|有| C["取出下一個 word"]
    B -->|沒有| D["return false：單字已用完，仍有剩餘字元"]
    C --> E{"remaining 的開頭符合完整的 word 嗎？"}
    E -->|否| F["return false：長度不足或內容不同"]
    E -->|是| G["remaining = remaining[word.Length..]"]
    G --> H{"remaining.IsEmpty？"}
    H -->|是| I["return true：剛好用完 s"]
    H -->|否| B
```

### 5. 執行範例與變數追蹤

固定使用 `words = ["ab", "cd", "ef"]`。表中的引號只標示視窗看到的內容，程式沒有呼叫 `ToString()`。

#### 逐輪追蹤三條回傳路徑

| `s` | 輪次 | `word` | 切片前 | `StartsWith` | 切片後 | 下一步 |
| --- | ---: | --- | --- | --- | --- | --- |
| `"abcd"` | 1 | `"ab"` | `"abcd"` | `true` | `"cd"` | 繼續 |
| `"abcd"` | 2 | `"cd"` | `"cd"` | `true` | `""` | 回傳 `true`，不讀取 `"ef"` |
| `"abc"` | 1 | `"ab"` | `"abc"` | `true` | `"c"` | 繼續 |
| `"abc"` | 2 | `"cd"` | `"c"` | `false` | 未切片 | 迴圈內回傳 `false` |
| `"abcdefg"` | 1 | `"ab"` | `"abcdefg"` | `true` | `"cdefg"` | 繼續 |
| `"abcdefg"` | 2 | `"cd"` | `"cdefg"` | `true` | `"efg"` | 繼續 |
| `"abcdefg"` | 3 | `"ef"` | `"efg"` | `true` | `"g"` | 單字用完，迴圈外回傳 `false` |

最後一筆特別容易誤判。三次 `StartsWith` 都成功，只能證明 `"abcdef"` 是 `"abcdefg"` 的開頭。還剩一個 `"g"`，所以串接結果與目標不相等。

#### 再看三種單字順序與結尾的情況

| `s` | `remaining` 的變化 | 停止原因 | 結果 |
| --- | --- | --- | --- |
| `"cd"` | `"cd"` | 第一輪就不符合 `"ab"`，不能跳過第一個單字。 | `false` |
| `"abef"` | `"abef" → "ef"` | 第二輪長度足夠，但 `"ef"` 與 `"cd"` 內容不同。 | `false` |
| `"abcdef"` | `"abcdef" → "cdef" → "ef" → ""` | 最後一次切片得到空視窗，在迴圈內就回傳。 | `true` |

### 6. 為什麼這個方法正確？

每輪開始時都維持同一個條件（迴圈不變量）：**已取用的完整單字依序串接後，恰好等於 `s` 中位於視窗左側的部分。** 視窗內則是還要匹配的全部字元。

起初沒有取用單字，視窗涵蓋整個 `s`。每次確認開頭吻合後，起點剛好移過這個完整單字，因此條件繼續成立。

若視窗變空，已取用的單字就剛好組成 `s`。若某輪匹配失敗，任何更長的候選都必須包含這個單字，後面的單字無法修正這次失敗。若單字先用完，剩下的字元也無法補齊。

### 7. 時間與空間複雜度

令 `m = s.Length`，`N` 為所有單字的總字元數。

- **時間為 `O(min(m, N))`。** 長度為 `k` 的單字最多比對 `k` 個字元。成功後整段移出視窗，失敗就停止，因此不會在下一輪重複比對同一段。每個單字至少含一個字元，長度不足時也只需一次檢查就結束。
- **額外空間為 `O(1)`。** `AsSpan()` 與切片只需要固定大小的視窗資訊。調整視窗只花 `O(1)` 時間，實際逐字元檢查的成本來自 `StartsWith`。

### 8. 對照解法二的 `index`

在每個成功匹配的單字結尾，解法二記錄已經走了多遠，解法四記錄還剩多少。兩者滿足 `index + remaining.Length == s.Length`。

| `s = "abcdef"` | 解法二的 `index` | 解法四的 `remaining` | `remaining.Length` |
| --- | ---: | --- | ---: |
| 初始 | 0 | `"abcdef"` | 6 |
| 匹配 `"ab"` 後 | 2 | `"cdef"` | 4 |
| 匹配 `"cd"` 後 | 4 | `"ef"` | 2 |
| 匹配 `"ef"` 後 | 6 | `""` | 0 |

解法二在內層迴圈逐字元執行 `index++`，解法四在整個單字匹配後一次移動視窗。兩者都在單字結尾判斷成功，此時 `index == s.Length` 與 `remaining.IsEmpty` 意義相同。

### 9. C# 延伸知識

#### 為什麼沒有建立新的字串？

關鍵在於 **中括號前面的資料型別**。方法一開始用 `s.AsSpan()` 取得原字串的唯讀視窗。可以把這個視窗理解為「從哪個字元開始」和「可以讀幾個字元」。切片只需要調整這兩項資訊，原本的字元仍由同一個字串提供。

以下兩行使用相同的 `[2..]` 語法，結果的型別和記憶體成本卻不同。

```csharp
string s = "abcdef";
ReadOnlySpan<char> original = s.AsSpan();

string copy = s[2..];                    // 建立含有 cdef 的新字串
ReadOnlySpan<char> view = original[2..]; // 沿用 s 的字元，從 c 開始讀

Console.WriteLine(original[0]); // a
Console.WriteLine(view[0]);     // c
Console.WriteLine(view.Length); // 4
Console.WriteLine(s);           // abcdef
```

| 運算 | 結果 | 這個範例中的成本 |
| --- | --- | --- |
| `s[2..]` | `string` | 配置子字串並複製 4 個字元 |
| `original[2..]` | `ReadOnlySpan<char>` | 取得長度為 4 的視窗，不複製字元 |
| `view.ToString()` | `string` | 將視窗中的 4 個字元複製成字串 |

`ReadOnly` 表示不能透過視窗改寫字元，仍然可以把另一個視窗指派給變數。**切片本身只需 O(1) 時間與 O(1) 額外空間**，無論剩下幾個字元都一樣。解法四仍需透過 `StartsWith` 比對內容，這部分的時間會隨比對的字元數增加。

在上例中，`s.Substring(2)` 和 `s[2..]` 都會複製剩下的四個字元。若保留的部分長度為 `k`，建立這種非空的部分子字串需要 `O(k)` 時間與空間。

#### Range 與 Slice 如何對應？

`remaining = remaining[word.Length..];` 也可以寫成 `remaining = remaining.Slice(word.Length);`。兩種寫法擇一即可，連續執行會跳過兩次。

#### 為什麼明寫 `StringComparison.Ordinal`？可以省略嗎？

題目要求串接後和 `s` 完全相同。`Ordinal` 比較的是對應位置的 UTF-16 編碼單元（C# 的 `char`），不套用自然語言的比較規則。可以把它理解成解法二的判斷方式：先確認長度足夠，再要求每一對對應的 `char` 都相等。

**在這個 Span 呼叫中可以省略。** `remaining.StartsWith(word.AsSpan())` 會按元素是否相等來判斷。元素是 `char` 時，結果與明寫 `Ordinal` 相同。這裡保留參數，讓讀者一眼看出要精確比對。若改用 `string` 的 `s.StartsWith(word)`，省略參數時預設會使用目前的文化設定，兩種呼叫的預設規則不同。

題目只含小寫英文字母。下面刻意用大寫的 `C`，讓你看出 `Ordinal` 和 `OrdinalIgnoreCase` 的差別。

```csharp
ReadOnlySpan<char> remaining = "cdef".AsSpan();
string word = "Cd";

Console.WriteLine(remaining.StartsWith(word.AsSpan(), StringComparison.Ordinal));           // False
Console.WriteLine(remaining.StartsWith(word.AsSpan()));                                     // False
Console.WriteLine(remaining.StartsWith(word.AsSpan(), StringComparison.OrdinalIgnoreCase)); // True
Console.WriteLine(remaining.Length);                                                       // 4
```

前三行都只查詢開頭，所以最後一行仍印出 `4`。真正移動視窗的是方法中的切片指派。

延伸閱讀：[Microsoft Learn 的 MemoryExtensions.StartsWith 多載](https://learn.microsoft.com/dotnet/api/system.memoryextensions.startswith)與[字串比較建議](https://learn.microsoft.com/dotnet/standard/base-types/best-practices-strings)。

## 解法五　先找單字邊界，再驗證內容 `IsPrefixString5`

假設目標長度是 3。只看 `"ab"` 和 `"cd"` 的長度，就知道取一個單字太短、取兩個已經太長。後面的單字只會讓總長度增加，因此連第一個字元都不用比對。

```csharp
public bool IsPrefixString5(string s, string[] words)
{
    // 第一階段只讀長度。每個單字都非空，因此最多只有一個可行的結尾。
    int length = 0;
    int wordCount = 0;
    while (wordCount < words.Length && length < s.Length)
    {
        length += words[wordCount].Length;
        wordCount++;
    }

    // 可能已經跨過目標長度，也可能所有單字加起來仍然太短。
    if (length != s.Length)
    {
        return false;
    }

    // 第二階段只讀前 wordCount 個單字，已知總長度剛好等於 s.Length。
    int index = 0;
    for (int i = 0; i < wordCount; i++)
    {
        foreach (char c in words[i])
        {
            if (s[index] != c)
            {
                return false;
            }

            index++;
        }
    }

    return true;
}
```

### 為什麼只需要驗證一個候選前綴？

**第一階段找出要取幾個單字。** 每輪開始時，`length` 是前 `wordCount` 個單字的總長度，`wordCount` 也是下一個單字的索引。每個單字都非空，所以累積長度嚴格遞增，第一次達到或超過目標長度就能停止。

| 迴圈結束時 | 代表的情況 | 下一步 |
| --- | --- | --- |
| `length < s.Length` | 所有單字都用完了，仍然太短 | 回傳 `false` |
| `length > s.Length` | 目標終點落在單字中間 | 回傳 `false` |
| `length == s.Length` | 找到唯一可能的單字邊界 | 進入第二階段 |

**第二階段驗證字元。** 只走訪索引 `0` 到 `wordCount - 1` 的單字。這些單字合計恰好有 `s.Length` 個字元，因此 `index` 從 0 開始，每次成功後加 1，最多讀到 `s.Length - 1`，不會越界。遇到第一個不同的字元就回傳 `false`，因為換成更長的前綴必定超長。

例如 `"abef"` 和 `"abcx"` 的長度都是 4，都要與前兩個單字 `"ab"`、`"cd"` 比較。前者在 `s[2]` 的 `e` 就與 `c` 不同，根本不會讀取 `s[3]`。後者要讀到 `s[3]` 才發現 `x` 與 `d` 不同。

### 範例推演

| 目標 | 第一階段的累積長度 | 第二階段 | 結果 |
| --- | --- | --- | --- |
| `"abcd"` | 2 → 4，取前兩個單字 | 依序比對 `a b c d`，全部符合 | `true` |
| `"abc"` | 2 → 4，超過 3 | 不執行 | `false` |
| `"abef"` | 2 → 4，取前兩個單字 | `s[2]` 是 `'e'`，與 `'c'` 不同 | `false` |
| `"abcdefg"` | 2 → 4 → 6，仍小於 7 | 不執行 | `false` |

## 執行與驗證

使用 .NET 11 SDK，在存放本 README 的目錄執行。修改程式後要先重新建置，因為 `--no-build` 會沿用上一次的執行檔。

```sh
dotnet build leetcode_1961
dotnet run --project leetcode_1961 --no-build
dotnet format whitespace leetcode_1961/leetcode_1961.csproj --verify-no-changes --no-restore
git diff --check
```

`Main` 會將每種解法的回傳值分別與預期值比較。共 9 組自訂案例和 2 組題目範例。任一項不符時，程式結束碼為 1。

| 自訂案例檢查的情況 | 目標字串 | 預期 |
| --- | --- | --- |
| 取第一個、前兩個或全部單字 | `"ab"`、`"abcd"`、`"abcdef"` | `true` |
| 停在單字中間、略過第一個單字或超過總長度 | `"abc"`、`"cd"`、`"abcdefg"` | `false` |
| 長度相同，但在第三或第四個字元不符 | `"abef"`、`"abcx"` | `false` |
| 第一個單字已經太長（此例使用 `words = ["ab"]`） | `"a"` | `false` |

執行輸出節錄如下。

```text
MatchesWholeWords 預期 True，串接 True，逐字元 True，Dictionary True，Span True，兩階段 True
EndsInsideWord 預期 False，串接 False，逐字元 False，Dictionary False，Span False，兩階段 False
SameLengthDifferentContent 預期 False，串接 False，逐字元 False，Dictionary False，Span False，兩階段 False
```

最後一行為 `通過 55/55 項檢查`，共 11 組案例，每組驗證 5 種解法。

## 五種解法的 ASCII 流程圖

以最能看出差異的 `s = "abef"` 為例。五種解法都回傳 `false`，但各自在不同步驟得出答案。

### 解法一　等長但內容不同，繼續串接

```text
prefix = ""
    |
    +-- "ab" --> "ab"       != "abef"   2 > 4 ? no
    |
    +-- "cd" --> "abcd"     != "abef"   4 > 4 ? no
    |
    +-- "ef" --> "abcdef"   != "abef"   6 > 4 ? yes --> false
```

### 解法二　第一個不同的字元就能決定結果

```text
index       0   1   2   3
s           a   b   e   f
            |   |   X
words       a   b   c   d   e   f
           [ ab  ] [ cd  ] [ ef  ]

"ab" --> 2 <= 4 - 0 --> a == a --> b == b --> index = 2
"cd" --> 2 <= 4 - 2 --> c != e --> false
```

### 解法三　等長時停止建表，再查完整字串

```text
{}  + "ab"  --> { "ab": 2 }              2 >= 4 ? no
                     |
    + "cd"  --> { "ab": 2, "abcd": 4 }   4 >= 4 ? yes
                     |
                   break
                     |
             TryGetValue("abef") --> not found --> false
```

### 解法四　每次成功才縮小切片

```text
"abef".StartsWith("ab") --> true  --> remaining = "ef"
 "ef".StartsWith("cd")  --> false --> return false
```

### 解法五　找到唯一的候選邊界後再讀取字元

```text
length: 0 + 2 + 2 = 4 --> wordCount = 2
                             |
words:                     a b | c d
s:                         a b | e f
                                 ^
                              c != e --> false
```

## 複雜度與優缺點比較

令 `m` 為目標長度，`N` 為所有單字的總字元數。對串接解法，令 `L` 為最後建立的前綴長度，`P` 為**各輪前綴長度的總和**。不同解法可能在不同輪停止，因此各自計算 `L` 和 `P`。

以圖中的 `"abef"` 為例，解法一的 `L = 6`、`P = 2 + 4 + 6 = 12`，解法三的 `L = 4`、`P = 2 + 4 = 6`。C# 字串不可變，反覆串接時會複製先前累積的內容。若每個單字只有一個字元且讀完整個陣列，`P = 1 + 2 + ... + N`，會成長到平方級。

解法一可以釋放不再使用的舊前綴，因此峰值所需的有效資料量與最長前綴成正比。解法三保留每一個鍵，還要計算字串雜湊，最後查詢目標也要讀取最多 `m` 個字元。下表的字典成本採一般雜湊分布，額外空間不含輸入。

| 解法 | 時間複雜度 | 額外空間 | 優點 | 缺點 |
| --- | --- | --- | --- | --- |
| 一、串接 | `O(P)`，最差 `O(N²)` | `O(L)` | 直接依照題意列舉候選，容易追蹤每輪結果。 | 重複複製字串，等長但內容不同時可能多讀一個單字。 |
| 二、逐字元 | `O(min(m, N))` | `O(1)` | 不建立前綴，遇到字元不同或剩餘長度不足就結束。 | 必須正確維護跨單字的索引，並在完整單字結尾判斷成功。 |
| 三、字典 | 平均 `O(P + m)` | `O(P)` | 可直接查看已建立的合法前綴，適合演示字典查詢。 | 每次重建字典，需儲存所有已建立的前綴，單次查詢成本較高。 |
| 四、唯讀切片 | `O(min(m, N))` | `O(1)` | 以單字為單位比對，不配置子字串。 | 需理解 Span 切片及比對方向。 |
| 五、兩階段 | `O(min(m, N))` | `O(1)` | 長度不合時完全省去字元比對。 | 長度吻合時需再走訪候選單字。 |

解法二和四每次只比對尚未處理的部分。成功時會移過整個單字，失敗時立即停止，所以最多比對 `min(m, N)` 個字元。每個單字至少有一個字元，逐個單字的長度檢查也在同一時間上界內。索引與 Span 視窗的大小都不隨字串長度成長。

解法五若第一階段讀了 `k` 個單字，找邊界只需 `O(k)` 時間。只有長度相符才會多做最多 `m` 次字元比對。因為每個單字至少有一個字元，兩階段合計仍是線性時間，只需固定數量的計數器。

**單次查詢可優先選解法二或四。** 兩者都只走訪一次，差別在於逐字元維護索引，或讓 Span 表示剩餘範圍。最壞情況下，直到最後一個字元才出現差異，仍需檢查整個候選前綴。

**何時考慮解法五？** 若常遇到 `"abc"` 這類長度不合的輸入，先檢查邊界能省下內容比對。反過來，若目標是 `"xbcd"`，解法二和四在第一個單字就能結束，解法五要先讀完兩個單字的長度。實際速度取決於輸入分布，不能只靠複雜度判定。
