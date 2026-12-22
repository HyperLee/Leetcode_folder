namespace leetcode_3545;

class Program
{
    /// <summary>
    /// 3545. Minimum Deletions for At Most K Distinct Characters
    /// https://leetcode.com/problems/minimum-deletions-for-at-most-k-distinct-characters/description/
    /// You are given a string s consisting of lowercase English letters, and an integer k.
    /// Your task is to delete some (possibly none) of the characters in the string so that the number of distinct characters in the resulting string is at most k.
    /// Return the minimum number of deletions required to achieve this.
    ///
    /// 3545. 使相異字元數最多為 K 所需的最少刪除次數
    /// https://leetcode.cn/problems/minimum-deletions-for-at-most-k-distinct-characters/description/
    /// 給定一個由英文小寫字母組成的字串 s，以及一個整數 k。
    /// 你的任務是從字串中刪除一些字元（也可以完全不刪除），使剩下的字串中最多只有 k 種不同的字元。
    /// 請回傳達成此條件所需的最少刪除次數。
    /// </summary>
    /// <param name="args"></param>
    static void Main(string[] args)
    {
        var solution = new Program();
        var cases = new[]
        {
            ("AlreadyWithinLimit", "aabb", 2, 0),
            ("BelowLimit", "aabb", 3, 0),
            ("EqualFrequencies", "abc", 2, 1),
            ("KeepMostFrequent", "aaabbc", 1, 3),
            ("LeastFrequentFirst", "abbbcc", 2, 1)
        };
        Func<string, int, int>[] methods =
        [
            solution.MinDeletion,
            solution.MinDeletion2,
            solution.MinDeletion3
        ];

        foreach (var (name, s, k, expected) in cases)
        {
            foreach (var method in methods)
            {
                int actual = method(s, k);
                bool passed = actual == expected;
                Console.WriteLine($"{name} / {method.Method.Name}: expected={expected}, actual={actual} [{(passed ? "PASS" : "FAIL")}]");
                if (!passed)
                {
                    Environment.ExitCode = 1;
                }
            }
        }
    }

    /// <summary>
    /// 方法一：贪心 + 排序
    /// </summary>
    /// <param name="s"></param>
    /// <param name="k"></param>
    /// <returns></returns>
    public int MinDeletion(string s, int k)
    {
        int[] cnt = new int[26];
        foreach(char c in s)
        {
            cnt[c - 'a']++;
        }
        Array.Sort(cnt);
        return cnt.Take(26 - k).Sum();
    }

    /// <summary>
    /// 方法二：用 Dictionary 統計頻率，以 LINQ 加總最小的幾個頻率。
    /// </summary>
    public int MinDeletion2(string s, int k)
    {
        var frequencies = CountFrequencies(s);
        if (frequencies.Count <= k)
        {
            return 0;
        }

        return frequencies.Values
            .OrderBy(count => count)
            .Take(frequencies.Count - k)
            .Sum();
    }

    /// <summary>
    /// 方法三：將 Dictionary 的頻率由小到大排序，逐一累加要刪除的字元數。
    /// </summary>
    public int MinDeletion3(string s, int k)
    {
        var frequencies = CountFrequencies(s);
        if (frequencies.Count <= k)
        {
            return 0;
        }

        var counts = new List<int>(frequencies.Values);
        counts.Sort();

        int deletions = 0;
        for (int i = 0; i < counts.Count - k; i++)
        {
            deletions += counts[i];
        }

        return deletions;
    }

    private static Dictionary<char, int> CountFrequencies(string s)
    {
        var frequencies = new Dictionary<char, int>();
        foreach (char c in s)
        {
            frequencies[c] = frequencies.GetValueOrDefault(c) + 1;
        }

        return frequencies;
    }
}
