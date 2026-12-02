namespace leetcode_1202;

static class Program
{
    /// <summary>
    /// 1202. Smallest String With Swaps
    /// https://leetcode.com/problems/smallest-string-with-swaps/description/
    /// You are given a string s, and an array of pairs of indices in the string
    /// pairs where pairs[i] = [a, b] indicates 2 indices(0-indexed) of the string.
    /// You can swap the characters at any pair of indices in the given pairs <b>any number of times</b>.
    /// Return the lexicographically smallest string that s can be changed to after using the swaps.
    /// 1202. 交換字串中的元素
    /// https://leetcode.cn/problems/smallest-string-with-swaps/description/
    /// 給定一個字串 s 和一個索引配對陣列 pairs。
    /// 其中 pairs[i] = [a, b] 表示字串中的兩個索引，索引從 0 開始。
    /// 你可以交換 pairs 中任一對索引所對應的字元，交換次數不限。
    /// 回傳經過這些交換後，s 能形成的字典序最小字串。
    /// </summary>
    /// <param name="args"></param>
    static int Main(string[] args)
    {
        (string Name, string Input, IList<IList<int>> Pairs, string Expected)[] cases =
        [
            ("DisconnectedGroups_ReturnsBacd", "dcab", [[0, 3], [1, 2]], "bacd"),
            ("BridgeJoinsGroups_ReturnsAbcd", "dcab", [[0, 3], [1, 2], [0, 2]], "abcd"),
            ("TransitiveSwaps_ReturnsAbc", "cba", [[0, 1], [1, 2]], "abc"),
            ("EmptyPairs_ReturnsOriginalString", "dcab", [], "dcab"),
        ];

        int failures = 0;

        foreach ((string name, string input, IList<IList<int>> pairs, string expected) in cases)
        {
            failures += Check("Union-Find", name, expected, SmallestStringWithSwapsUnionFind(input, pairs));
            failures += Check("Graph + BFS", name, expected, SmallestStringWithSwapsBfs(input, pairs));
            failures += Check("Graph + DFS", name, expected, SmallestStringWithSwapsDfs(input, pairs));
        }

        int checks = cases.Length * 3;
        Console.WriteLine($"{checks - failures}/{checks} checks passed.");
        return failures == 0 ? 0 : 1;
    }

    /// <summary>
    /// 比對測試案例的實際與預期結果，並輸出該解法的檢查結果。
    /// </summary>
    /// <param name="method">受測解法的名稱。</param>
    /// <param name="name">測試案例的名稱。</param>
    /// <param name="expected">預期得到的字串。</param>
    /// <param name="actual">解法實際回傳的字串。</param>
    /// <returns>通過時為 0，失敗時為 1，供測試入口累計失敗數。</returns>
    private static int Check(string method, string name, string expected, string actual)
    {
        if (actual == expected)
        {
            Console.WriteLine($"PASS {method} | {name} | {actual}");
            return 0;
        }

        Console.Error.WriteLine($"FAIL {method} | {name} | expected \"{expected}\", got \"{actual}\"");
        return 1;
    }

    /// <summary>
    /// 用並查集合併可交換的索引，將同組字元排序後由左到右回填。
    /// </summary>
    /// <param name="s">由小寫英文字母組成的非空字串。</param>
    /// <param name="pairs">允許交換的零起始索引配對。索引須在字串範圍內，配對清單可為空。</param>
    /// <returns>透過允許的交換可得到的字典序最小字串。</returns>
    private static string SmallestStringWithSwapsUnionFind(string s, IList<IList<int>> pairs)
    {
        DisjointSetUnion dsu = new(s.Length);
        foreach (IList<int> pair in pairs)
        {
            dsu.Union(pair[0], pair[1]);
        }

        Dictionary<int, List<char>> charactersByRoot = new();
        for (int index = 0; index < s.Length; index++)
        {
            int root = dsu.Find(index);
            if (!charactersByRoot.TryGetValue(root, out List<char>? characters))
            {
                characters = new List<char>();
                charactersByRoot.Add(root, characters);
            }

            characters.Add(s[index]);
        }

        foreach (List<char> characters in charactersByRoot.Values)
        {
            characters.Sort(static (first, second) => second.CompareTo(first));
        }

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
    }

    /// <summary>
    /// 將交換配對建成無向圖，逐組以 BFS 找出連通索引，再依索引順序填入排序後的字元。
    /// </summary>
    /// <param name="s">由小寫英文字母組成的非空字串。</param>
    /// <param name="pairs">允許交換的零起始索引配對。索引須在字串範圍內，配對清單可為空。</param>
    /// <returns>透過允許的交換可得到的字典序最小字串。</returns>
    private static string SmallestStringWithSwapsBfs(string s, IList<IList<int>> pairs)
    {
        return SmallestStringWithSwapsGraph(s, pairs, useDfs: false);
    }

    /// <summary>
    /// 將交換配對建成無向圖，以遞迴 DFS 找出連通索引，再排序回填。
    /// </summary>
    /// <param name="s">由小寫英文字母組成的非空字串。</param>
    /// <param name="pairs">允許交換的零起始索引配對。索引須在字串範圍內，配對清單可為空。</param>
    /// <returns>透過允許的交換可得到的字典序最小字串。</returns>
    private static string SmallestStringWithSwapsDfs(string s, IList<IList<int>> pairs)
    {
        return SmallestStringWithSwapsGraph(s, pairs, useDfs: true);
    }

    private static string SmallestStringWithSwapsGraph(string s, IList<IList<int>> pairs, bool useDfs)
    {
        List<int>?[] neighbors = new List<int>?[s.Length];
        foreach (IList<int> pair in pairs)
        {
            int first = pair[0];
            int second = pair[1];
            (neighbors[first] ??= new List<int>()).Add(second);
            (neighbors[second] ??= new List<int>()).Add(first);
        }

        char[] result = s.ToCharArray();
        bool[] visited = new bool[s.Length];
        Queue<int>? queue = useDfs ? null : new Queue<int>();
        List<int> indices = new();

        for (int start = 0; start < s.Length; start++)
        {
            if (visited[start])
            {
                continue;
            }

            if (queue is null)
            {
                CollectWithDfs(start);
            }
            else
            {
                CollectWithBfs(start, queue);
            }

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
        }

        return new string(result);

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
    }

    private class DisjointSetUnion
    {
        private readonly int[] parent;
        private readonly int[] size;

        /// <summary>
        /// 初始化指定數量的單元素集合，每個索引的根一開始是自己。
        /// </summary>
        /// <param name="count">用來建立集合的索引數量。</param>
        public DisjointSetUnion(int count)
        {
            parent = new int[count];
            size = new int[count];
            for (int index = 0; index < count; index++)
            {
                parent[index] = index;
                size[index] = 1;
            }
        }

        /// <summary>
        /// 沿父節點找到所在集合的根，並在遞迴回傳時縮短查找路徑。
        /// </summary>
        /// <param name="index">並查集中的有效索引。</param>
        /// <returns>該索引所在集合的根索引。</returns>
        public int Find(int index)
        {
            if (parent[index] != index)
            {
                parent[index] = Find(parent[index]);
            }

            return parent[index];
        }

        /// <summary>
        /// 合併兩個索引所在的集合，讓較小集合的根接到較大集合的根。
        /// </summary>
        /// <param name="first">並查集中的第一個有效索引。</param>
        /// <param name="second">並查集中的第二個有效索引。</param>
        public void Union(int first, int second)
        {
            int firstRoot = Find(first);
            int secondRoot = Find(second);
            if (firstRoot == secondRoot)
            {
                return;
            }

            // 只讓較小集合的節點多一層，限制查找路徑的長度。
            if (size[firstRoot] < size[secondRoot])
            {
                (firstRoot, secondRoot) = (secondRoot, firstRoot);
            }

            parent[secondRoot] = firstRoot;
            size[firstRoot] += size[secondRoot];
        }
    }
}
