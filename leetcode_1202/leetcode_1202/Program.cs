namespace leetcode_1202;

class Program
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

        Solution solution = new();
        int failures = 0;

        foreach ((string name, string input, IList<IList<int>> pairs, string expected) in cases)
        {
            failures += Check("Union-Find", name, expected, solution.SmallestStringWithSwapsUnionFind(input, pairs));
            failures += Check("Graph + BFS", name, expected, solution.SmallestStringWithSwapsBfs(input, pairs));
        }

        Console.WriteLine($"{cases.Length * 2 - failures}/{cases.Length * 2} checks passed.");
        return failures == 0 ? 0 : 1;
    }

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
}

public sealed class Solution
{
    public string SmallestStringWithSwapsUnionFind(string s, IList<IList<int>> pairs)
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

    public string SmallestStringWithSwapsBfs(string s, IList<IList<int>> pairs)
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
        Queue<int> queue = new();
        List<int> indices = new();

        for (int start = 0; start < s.Length; start++)
        {
            if (visited[start])
            {
                continue;
            }

            visited[start] = true;
            queue.Enqueue(start);

            while (queue.TryDequeue(out int index))
            {
                indices.Add(index);
                if (neighbors[index] is not List<int> adjacent)
                {
                    continue;
                }

                foreach (int neighbor in adjacent)
                {
                    if (visited[neighbor])
                    {
                        continue;
                    }

                    visited[neighbor] = true;
                    queue.Enqueue(neighbor);
                }
            }

            if (indices.Count > 1)
            {
                // BFS 的走訪順序可能與索引的升冪順序不同。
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
    }

    private sealed class DisjointSetUnion
    {
        private readonly int[] parent;
        private readonly int[] size;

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

        public int Find(int index)
        {
            if (parent[index] != index)
            {
                parent[index] = Find(parent[index]);
            }

            return parent[index];
        }

        public void Union(int first, int second)
        {
            int firstRoot = Find(first);
            int secondRoot = Find(second);
            if (firstRoot == secondRoot)
            {
                return;
            }

            if (size[firstRoot] < size[secondRoot])
            {
                (firstRoot, secondRoot) = (secondRoot, firstRoot);
            }

            parent[secondRoot] = firstRoot;
            size[firstRoot] += size[secondRoot];
        }
    }
}