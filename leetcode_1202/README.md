# 1202. Smallest String With Swaps

給定一個由小寫英文字母組成的字串 `s`，以及一組允許交換的索引配對 `pairs`。每組 `[a, b]` 表示可以交換索引 `a` 和 `b` 當下的字元。可以自行決定交換順序、重複使用配對，或完全不交換。目標是回傳所有可達字串中字典序最小的一個。

比較兩個等長字串時，從左往右找到第一個不同的位置，該位置的字元較小，整個字串就較小。例如 `"abcd"` 和 `"abdc"` 在索引 `2` 首次不同，因為 `c < d`，所以 `"abcd"` 較小。

| 項目 | 限制 |
| --- | --- |
| 字串長度 | `1 <= s.length <= 10^5` |
| 配對數量 | `0 <= pairs.length <= 10^5` |
| 配對中的索引 | `0 <= pairs[i][0], pairs[i][1] < s.length` |
| 字元 | 小寫英文字母 `a` 到 `z` |

三種 C# 解法都由 `Main` 直接呼叫。並查集使用 `Program` 內的 `DisjointSetUnion`，BFS 與 DFS 共用建圖、排序和回填流程。完整題意與三個範例見 [PROBLEM.md](./PROBLEM.md)。並查集與圖走訪的前置知識見 [ALGORITHM_BASICS.md](./ALGORITHM_BASICS.md)。原始碼與可執行範例見 [Program.cs](./leetcode_1202/Program.cs)。

## 解題出發點

把索引視為節點，允許交換的配對視為無向邊。即使兩個索引沒有直接配對，只要中間有路徑，仍可把兩端的字元對調。例如路徑 `A–B–C` 可以依序交換 `A–B`、`B–C`、`A–B`，結果是 `A` 和 `C` 對調，`B` 回到原狀。對更長的路徑，可以先沿整條路徑向前交換，再從倒數第二條邊往回交換到起點。這會還原中間的字元，只交換兩端。

因此，同一連通分量內可以任意重排字元。不同連通分量之間沒有交換路徑，各組的字元只能留在各組自己的索引。回填時，從最左側的索引開始，選取該組尚未使用的最小字元。如果在某個位置選了較大的字元，把較小的字元往後留，得到的字串會在這個位置就輸掉字典序比較。

以下三種解法都用官方範例 2。輸入 `s = "dcab"`、`pairs = [[0,3],[1,2],[0,2]]`，預期輸出 `"abcd"`。第三組配對會把前兩組相接，最後所有索引都在同一個連通分量。

## 解法一：並查集

`SmallestStringWithSwapsUnionFind` 用並查集找出每個索引所屬集合的根，再用根作為字典的鍵收集字元。

### 步驟 1：合併可交換的索引

- 初始化 `parent[i] = i`、`size[i] = 1`，每個索引自成一組。`size` 在根節點上記錄該集合的成員數。
- 對每個配對執行 `Union`。先用 `Find` 找到兩端的根。根相同時，兩端已連通。根不同時，把較小集合的根接到較大集合的根，再更新新根的成員數。大小相同時保留第一個參數所在集合的根。

`parent[index]` 記錄目前索引直接指向的節點。`parent[index] == index` 表示這個索引指向自己，已經是根。`parent[index] != index` 表示它指向另一個索引，`Find` 會沿著那個索引繼續往上找。

```csharp
public int Find(int index)
{
    if (parent[index] != index)
    {
        parent[index] = Find(parent[index]);
    }

    return parent[index];
}
```

以官方範例 2 的 `s = "dcab"`、`pairs = [[0,3],[1,2],[0,2]]` 為例。陣列中的位置依序代表索引 `0`、`1`、`2`、`3`。

| 操作 | 根與合併結果 | 目前的 `parent` |
| --- | --- | --- |
| 初始化 | 每個索引自成一組 | `[0,1,2,3]` |
| `Union(0, 3)` | 根 `3` 接到根 `0`，根 `0` 的集合大小為 2 | `[0,1,2,0]` |
| `Union(1, 2)` | 根 `2` 接到根 `1`，根 `1` 的集合大小為 2 | `[0,1,1,0]` |
| `Union(0, 2)` | `Find(2)` 得到根 `1`。兩組大小相同，根 `1` 接到根 `0` | `[0,0,1,0]` |
| 收集字元時呼叫 `Find(2)` | 查找經過 `2 → 1 → 0`，回傳時讓 `2` 直接指向 `0` | `[0,0,0,0]` |

`Union(0, 2)` 先找到兩端當時的根 `0` 和 `1`，再把根 `1` 接到根 `0`，因此兩組索引一起合併。此時 `parent[2]` 仍然是 `1`。稍後收集字元時，`Find(2)` 會依序呼叫 `Find(1)`、`Find(0)`。到了 `0`，因為 `parent[0] == 0`，條件為假，直接回傳 `0`。遞迴回傳時，`parent[1]` 維持 `0`，`parent[2]` 從 `1` 改成 `0`。這就是**路徑壓縮**，下次查找就可以直接走 `2 → 0`。

### 步驟 2：用根當字典的鍵，收集每組字元

`charactersByRoot` 是 `Dictionary<int, List<char>>`。對每個索引，`dsu.Find(index)` 決定要用哪一組的清單，`s[index]` 決定要加入哪個字元。

```csharp
int root = dsu.Find(index);
if (!charactersByRoot.TryGetValue(root, out List<char>? characters))
{
    characters = new List<char>();
    charactersByRoot.Add(root, characters);
}

characters.Add(s[index]);
```

字典每筆資料的鍵是 `root`，值是指向一份 `List<char>` 的參考。區域變數 `characters` 和字典的值指向同一份清單，字元就存在這份清單裡。

用官方範例 1 的 `s = "dcab"`、`pairs = [[0,3],[1,2]]` 來看。根 `0` 代表索引 `{0,3}`，根 `1` 代表索引 `{1,2}`。

- **第一次遇到根 `0`** 時，`TryGetValue` 回傳 `false`。`new List<char>()` 建立空清單，`charactersByRoot.Add(root, characters)` 把它存到鍵 `0` 底下，此時清單是 `[]`。離開 `if` 後，`characters.Add(s[index])` 加入這次的字元，清單變成 `['d']`。
- **再次遇到根 `0`** 時，`TryGetValue` 透過 `out` 讓 `characters` 指向既有的 `['d']`，並回傳 `true`。程式跳過 `if`，直接執行 `characters.Add(s[index])`。加入 `'b'` 後，透過 `charactersByRoot[0]` 讀到的清單就是 `['d', 'b']`。

| 本輪索引 | 找到的根 | 原字元 `s[index]` | 本輪操作 | 根 `0` 的清單 | 根 `1` 的清單 |
| --- | --- | --- | --- | --- | --- |
| `0` | `0` | `d` | 建立清單並加入 `d` | `[d]` | 尚未建立 |
| `1` | `1` | `c` | 建立清單並加入 `c` | `[d]` | `[c]` |
| `2` | `1` | `a` | 取出既有清單並加入 `a` | `[d]` | `[c,a]` |
| `3` | `0` | `b` | 取出既有清單並加入 `b` | `[d,b]` | `[c,a]` |

### 步驟 3：將每組字元降冪排序

```csharp
foreach (List<char> characters in charactersByRoot.Values)
{
    characters.Sort(static (first, second) => second.CompareTo(first));
}
```

`charactersByRoot.Values` 讓 `foreach` 逐一走訪字典裡的字元清單。每輪的 `characters` 都指向其中一份清單，`Sort` 直接調整那份清單裡的字元順序。排序時，`Sort` 把兩個字元交給比較函式，並依回傳值決定 `first` 相對於 `second` 的順序。

| 回傳值 | `Sort` 的解讀 |
| --- | --- |
| 負數 | `first` 排在 `second` 前面 |
| `0` | 兩個字元相等 |
| 正數 | `first` 排在 `second` 後面 |

假設這一輪 `first = 'd'`、`second = 'a'`。`second.CompareTo(first)` 實際執行的是 `'a'.CompareTo('d')`。因為 `a < d`，所以回傳負數。`Sort` 收到負數，將這一輪的 `first` 排在 `second` 前面，於是 `d` 排在 `a` 前。用 `second.CompareTo(first)` 把比較方向反過來，就會讓較大的字元排在前面。

官方範例 2 的四個索引同屬根 `0`，依原始索引收集到 `[d,c,a,b]`，降冪排序後是 `[d,c,b,a]`。降冪排序讓每組最小的剩餘字元都在清單尾端。

### 步驟 4：從左到右取尾端字元回填

```csharp
// 從最左側索引開始，每個位置都先取自己所在組的最小剩餘字元。
char[] result = new char[s.Length];
for (int index = 0; index < s.Length; index++)
{
    List<char> characters = charactersByRoot[dsu.Find(index)];
    // 降冪排序後，尾端是這一組剩下的最小字元。
    int last = characters.Count - 1;
    result[index] = characters[last];
    characters.RemoveAt(last);
}

return new string(result);
```

`result` 是與原字串等長的字元陣列。每輪的 `index` 是結果陣列要填的位置，`dsu.Find(index)` 用來找出這個位置可以使用哪一組字元。`last` 是該組清單的尾端索引，例如清單有兩個字元時，`last` 就是 `2 - 1 = 1`。把 `characters[last]` 填入 `result[index]` 後，`RemoveAt(last)` 會從字典裡的同一份清單移除已用過的字元。移除尾端時無須搬移其他元素。所有位置填完後，`new string(result)` 將字元陣列轉成字串。

接續官方範例 1，兩份清單排序後仍是 `[d,b]` 與 `[c,a]`。索引 `0` 屬於根 `0`，這一輪可以取 `d` 或 `b`，所以取尾端的 `b`。根 `1` 清單裡的 `a` 會留給它所屬組的索引。

| 填入索引 | 所屬根 | 取值前的該組清單 | `last` | 取出的字元 | 取值後的該組清單 | 已填入的前綴 |
| --- | --- | --- | --- | --- | --- | --- |
| `0` | `0` | `[d,b]` | `1` | `b` | `[d]` | `b` |
| `1` | `1` | `[c,a]` | `1` | `a` | `[c]` | `ba` |
| `2` | `1` | `[c]` | `0` | `c` | `[]` | `bac` |
| `3` | `0` | `[d]` | `0` | `d` | `[]` | `bacd` |

外層迴圈依序走過 `0 → 1 → 2 → 3`，所以同組索引自然是由小到大處理。索引 `0` 取走 `'b'` 後，根 `0` 的清單只剩 `['d']`。輪到同組的索引 `3` 時，程式從同一份清單取出剩下的 `'d'`。

官方範例 2 只有一組，因此每輪都從根 `0` 的同一份清單取值，最後得到 `"abcd"`。

| 填入索引 | 取出的字元 | 該組剩餘字元 | 已填入的前綴 |
| --- | --- | --- | --- |
| `0` | `a` | `[d,c,b]` | `a` |
| `1` | `b` | `[d,c]` | `ab` |
| `2` | `c` | `[d]` | `abc` |
| `3` | `d` | `[]` | `abcd` |

## 解法二：建圖 + BFS

`SmallestStringWithSwapsBfs` 呼叫共用的 `SmallestStringWithSwapsGraph`，傳入 `useDfs: false`，以佇列逐個找出連通分量。

### 步驟 1：建立無向鄰接表

```csharp
List<int>?[] neighbors = new List<int>?[s.Length];
foreach (IList<int> pair in pairs)
{
    int first = pair[0];
    int second = pair[1];
    (neighbors[first] ??= new List<int>()).Add(second);
    (neighbors[second] ??= new List<int>()).Add(first);
}
```

`neighbors[index]` 儲存可以和 `index` 直接交換的索引。處理 `[0,3]` 時，把 `3` 加到 `neighbors[0]`，也把 `0` 加到 `neighbors[3]`，因此從任一端都能走到另一端。`??=` 會在該格是 `null` 時建立並存入清單，之後遇到同一索引就沿用那份清單。從未出現在配對中的孤立索引，其鄰接表欄位會維持 `null`。

官方範例 2 依序加入 `[0,3]`、`[1,2]`、`[0,2]`，因此 `0` 的鄰居順序是先 `3` 再 `2`。

| 索引 | 鄰居 |
| --- | --- |
| `0` | `[3,2]` |
| `1` | `[2]` |
| `2` | `[1,0]` |
| `3` | `[0]` |

### 步驟 2：用佇列收集連通分量

外層迴圈從索引 `0` 開始依序檢查。若 `visited[start]` 為 `true`，表示這個索引已由某次走訪找到，直接跳過。否則就把它當作下一個分量的起點，呼叫 `CollectWithBfs(start, queue)`。

```csharp
void CollectWithBfs(int start, Queue<int> pending)
{
    // 索引在入列時標記，避免沿不同路徑重複入列。
    visited[start] = true;
    pending.Enqueue(start);
    while (pending.TryDequeue(out int index))
    {
        indices.Add(index);
        if (neighbors[index] is not List<int> adjacent)
        {
            continue;
        }

        foreach (int neighbor in adjacent)
        {
            if (!visited[neighbor])
            {
                visited[neighbor] = true;
                pending.Enqueue(neighbor);
            }
        }
    }
}
```

`pending.Enqueue` 將索引放到佇列尾端，`TryDequeue` 則從前端取出下一個索引。`visited` 在**入列時**就設為 `true`，因此即使另一個節點也連到這個索引，仍會跳過它。`indices` 則在**出列時**才加入索引。若沒有鄰居，目前索引依然已收進分量，只需跳過檢查鄰居的步驟。當 `TryDequeue` 回傳 `false`，這個分量就收集完畢。

接續官方範例 2，佇列左端是下一個會取出的索引。

| 本步操作 | 新標記並入列的索引 | 步驟結束時的佇列 | 已收集的 `indices` |
| --- | --- | --- | --- |
| 將起點 `0` 入列 | `0` | `[0]` | `[]` |
| 取出 `0`，發現 `3` 和 `2` | `3,2` | `[3,2]` | `[0]` |
| 取出 `3`，跳過已拜訪的 `0` | 無 | `[2]` | `[0,3]` |
| 取出 `2`，發現 `1` 並跳過 `0` | `1` | `[1]` | `[0,3,2]` |
| 取出 `1`，跳過已拜訪的 `2` | 無 | `[]` | `[0,3,2,1]` |

### 步驟 3：排序並回填目前的分量

```csharp
if (indices.Count > 1)
{
    // 圖的走訪順序可能與索引的升冪順序不同。
    indices.Sort();
    char[] characters = new char[indices.Count];
    for (int position = 0; position < indices.Count; position++)
    {
        characters[position] = s[indices[position]];
    }

    Array.Sort(characters);
    for (int position = 0; position < indices.Count; position++)
    {
        result[indices[position]] = characters[position];
    }
}

indices.Clear();
```

`indices.Sort()` 把走訪順序 `[0,3,2,1]` 調整為 `[0,1,2,3]`。第一個迴圈從原字串 `s` 讀出這些索引的字元 `[d,c,a,b]`，`Array.Sort(characters)` 將它們排成 `[a,b,c,d]`。第二個迴圈用 `position` 同時讀取排序後的索引與字元。例如 `position = 0` 時，把 `characters[0]` 的 `'a'` 填入 `result[indices[0]]`。這樣最小的字元會放在分量中最左側的索引。

`result` 一開始是 `s.ToCharArray()` 產生的副本。接續官方範例 2，從 `"dcab"` 開始依序回填。

| 填入索引 | 填入的字元 | 回填後的結果陣列 |
| --- | --- | --- |
| `0` | `a` | `acab` |
| `1` | `b` | `abab` |
| `2` | `c` | `abcb` |
| `3` | `d` | `abcd` |

官方範例 1 的配對是 `[[0,3],[1,2]]`。從 `0` 啟動的 BFS 先收集 `[0,3]`，讓結果從 `"dcab"` 變成 `"bcad"`。接著 `indices.Clear()` 清空這一組的索引，`visited` 仍保留走訪記錄。外層迴圈走到 `1` 時，第二次 BFS 只收集 `[1,2]`，再把 `'a'` 和 `'c'` 填到索引 `1` 和 `2`，得到 `"bacd"`。

分量如果只有一個索引，`indices.Count > 1` 為 `false`，該位置保留 `result` 原先複製過來的字元。這一輪同樣會清空 `indices`，以便下一個分量使用。全部分量處理完後，`new string(result)` 將結果陣列轉成字串。

## 解法三：建圖 + 遞迴 DFS

### 步驟 1：沿著尚未拜訪的鄰居遞迴

`SmallestStringWithSwapsDfs` 呼叫 `SmallestStringWithSwapsGraph` 時傳入 `useDfs: true`，讓 `queue` 保持 `null`。外層迴圈找到尚未拜訪的起點後，就呼叫 `CollectWithDfs(start)`。鄰接表與分量處理流程沿用解法二。

```csharp
void CollectWithDfs(int index)
{
    visited[index] = true;
    indices.Add(index);
    if (neighbors[index] is not List<int> adjacent)
    {
        return;
    }

    foreach (int neighbor in adjacent)
    {
        if (!visited[neighbor])
        {
            CollectWithDfs(neighbor);
        }
    }
}
```

每進入一層呼叫，就先標記並收集目前的 `index`。在檢查鄰居前標記，可以避免沿無向邊立刻走回上一層。若鄰接表欄位是 `null`，這一層會直接回傳。若有鄰居，`foreach` 會逐一查看，遇到尚未拜訪的鄰居便先遞迴走訪它。子呼叫回傳後，上一層從剛才暫停的位置繼續檢查下一個鄰居。

### 步驟 2：追蹤遞迴呼叫與回傳

沿用官方範例 2。表中的呼叫路徑從最外層寫到目前仍在執行的最內層。回傳會結束一層呼叫，已收集的索引會留在同一份 `indices`。

| 本步操作 | 操作後仍在執行的呼叫路徑 | 已收集的 `indices` |
| --- | --- | --- |
| 進入 `0`，標記並收集 `0` | `0` | `[0]` |
| 從 `0` 進入第一個鄰居 `3` | `0 → 3` | `[0,3]` |
| `3` 跳過已拜訪的 `0`，回傳 | `0` | `[0,3]` |
| `0` 繼續檢查下一個鄰居，進入 `2` | `0 → 2` | `[0,3,2]` |
| 從 `2` 進入第一個鄰居 `1` | `0 → 2 → 1` | `[0,3,2,1]` |
| `1` 跳過已拜訪的 `2`，回傳 | `0 → 2` | `[0,3,2,1]` |
| `2` 繼續檢查並跳過已拜訪的 `0`，回傳 | `0` | `[0,3,2,1]` |
| `0` 的鄰居都已檢查，最外層回傳 | 空 | `[0,3,2,1]` |

### 步驟 3：共用排序與回填

最外層呼叫回傳後，`indices` 已收齊目前分量。官方範例 2 的兩種走訪恰好以同樣順序收集索引。若將配對換成 `[[0,1],[0,2],[1,3]]`，便能看到不同的走訪順序。

| 走訪方式 | 收集順序 | 先處理 `2` 或 `3` 的原因 |
| --- | --- | --- |
| BFS | `[0,1,2,3]` | `2` 是 `0` 的鄰居，已排在佇列中。從 `1` 發現的 `3` 會排在 `2` 後面。 |
| 遞迴 DFS | `[0,1,3,2]` | 先沿 `0 → 1 → 3` 走完這條分支，回到 `0` 才繼續走訪 `2`。 |

這兩個順序排序後都是 `[0,1,2,3]`，收集到的字元也相同。以 `s = "dcab"` 為例，兩種走訪都會進入解法二的共用回填流程，把排序後的 `[a,b,c,d]` 放回對應索引，得到 `"abcd"`。

### 遞迴深度與堆疊溢位

若配對形成 `0 → 1 → 2 → … → n - 1` 的長鏈，DFS 要等走到鏈尾才開始逐層回傳，最深可同時有 `n` 層呼叫。呼叫堆疊耗盡時，Java 會拋出 `StackOverflowError`，C# 的 .NET 預設會因 `StackOverflowException` 終止程序。可容納的遞迴深度取決於執行環境。 [Java 官方文件](https://docs.oracle.com/en/java/javase/21/docs/api/java.base/java/lang/StackOverflowError.html) [Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/api/system.stackoverflowexception)

若要處理可能形成長鏈的大型輸入，可以使用解法二的佇列 BFS，由迴圈逐一取出待走訪的索引。若想保留深度優先的走訪方式，可以用 `Stack<int>` 儲存待走訪的索引，由迴圈從堆疊頂端取出下一個索引。兩種迭代寫法都能在同一層方法呼叫中完成走訪，呼叫深度無須隨鏈長增加。

## 時間與空間複雜度

令 `n` 為字串長度、`m` 為配對數，`kᵢ` 為第 `i` 個連通分量的大小。所有分量大小加總為 `n`，所以各組排序成本 `Σ O(kᵢ log kᵢ)` 的最壞上界是 `O(n log n)`。`α(n)` 是成長極慢的反阿克曼函數，用來表示按大小合併與路徑壓縮的攤銷成本。

| 階段 | 並查集 | 建圖 + BFS／遞迴 DFS |
| --- | --- | --- |
| 建立結構與分組 | 初始化、合併與依根收集字元需要 `O((n + m) α(n))` 攤銷時間 | 建立鄰接表、走訪每個索引與鄰接項目需要 `O(n + m)` |
| 組內排序 | 每組排序一次字元，最壞 `O(n log n)` | 每個含多個索引的分量各排序一次索引與字元，最壞 `O(n log n)` |
| 回填 | 每個索引再查一次根並從清單尾端取值，攤銷 `O(n α(n))` | 依已排序的索引與字元回填，總計 `O(n)` |
| 總時間上界 | `O((n + m) α(n) + n log n)` | `O(n + m + n log n)` |
| 額外空間 | `O(n)`，包含父節點、集合大小、字元分組與結果陣列 | `O(n + m)`，包含鄰接表、拜訪狀態、當前分量與結果陣列。BFS 的佇列與 DFS 的呼叫堆疊最壞皆為 `O(n)`。 |

## 建置與執行

安裝 .NET 11 SDK 後，在題目根目錄執行以下指令。

```powershell
dotnet build leetcode_1202/leetcode_1202.csproj
dotnet run --project leetcode_1202/leetcode_1202.csproj
```

| 案例 | 輸入字串 | 配對 | 三種解法的預期輸出 |
| --- | --- | --- | --- |
| 官方範例 1 | `"dcab"` | `[[0,3],[1,2]]` | `"bacd"` |
| 官方範例 2 | `"dcab"` | `[[0,3],[1,2],[0,2]]` | `"abcd"` |
| 官方範例 3 | `"cba"` | `[[0,1],[1,2]]` | `"abc"` |
| 空配對 | `"dcab"` | `[]` | `"dcab"` |

`Main` 會將三種解法的結果各自與預期值比對。四組案例共有 12 項檢查，全部通過時最後一行是 `12/12 checks passed.`，結束碼為 `0`。有任一項不符合預期時，程式會列出預期與實際結果，並回傳結束碼 `1`。
