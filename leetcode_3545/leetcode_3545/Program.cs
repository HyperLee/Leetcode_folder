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
            ("PartialBucket", "abbbcccddd", 1, 7),
            ("KeepMostFrequent", "aaabbc", 1, 3),
            ("LeastFrequentFirst", "abbbcc", 2, 1),
            ("OfficialExample3", "yyyzz", 1, 2),
            ("SingleCharacter", "z", 16, 0),
            ("MaximumLength", "abcdefghijklmnop", 1, 15)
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
    /// 以固定長度陣列統計字母頻率，保留頻率最高的 k 個位置，
    /// 以 for 迴圈從頭累加前 26 - k 格的頻率，求出最少刪除次數。
    /// </summary>
    /// <param name="s">長度為 1 至 16 的小寫英文字串。</param>
    /// <param name="k">可保留的字元種類數上限，範圍為 1 至 16。</param>
    /// <returns>使相異字元數不超過 k 的最少刪除次數。</returns>
    public int MinDeletion(string s, int k)
    {
        int[] cnt = new int[26];
        foreach (char c in s)
        {
            cnt[c - 'a']++;
        }
        // 未出現的字母排序後會排在最前面，頻率為 0，納入加總也不增加刪除次數。
        Array.Sort(cnt);

        // 保留出現頻率最高的 k 種字元
        // 累加其餘 26 - k 種字元的出現次數
        int deletions = 0;
        for (int i = 0; i < cnt.Length - k; i++)
        {
            deletions += cnt[i];
        }

        return deletions;
    }

    /// <summary>
    /// 以字典統計字元頻率，再用計數排序統計每個頻率的字元種類數。
    /// 從低頻到高頻逐桶累加刪除次數，直到只剩 k 種字元。
    /// </summary>
    /// <param name="s">長度為 1 至 16 的小寫英文字串。</param>
    /// <param name="k">可保留的字元種類數上限，範圍為 1 至 16。</param>
    /// <returns>已符合上限時回傳 0，否則回傳最少刪除次數。</returns>
    public int MinDeletion2(string s, int k)
    {
        var frequencies = CountFrequencies(s);
        if (frequencies.Count <= k)
        {
            return 0;
        }

        // buckets[f] 表示恰好出現 f 次的字元有幾種。
        int[] buckets = new int[s.Length + 1];
        foreach (int frequency in frequencies.Values)
        {
            buckets[frequency]++;
        }

        int remaining = frequencies.Count - k;
        int deletions = 0;
        for (int frequency = 1; frequency < buckets.Length && remaining > 0; frequency++)
        {
            // 同一桶內的刪除成本相同，只需刪除尚未達標的種類數。
            int remove = Math.Min(buckets[frequency], remaining);
            deletions += frequency * remove;
            remaining -= remove;
        }

        return deletions;
    }

    /// <summary>
    /// 將字典中的頻率複製到串列並遞增排序，以迴圈累加最低的頻率，
    /// 直到剩下 k 種字元，求出最少刪除次數。
    /// </summary>
    /// <param name="s">長度為 1 至 16 的小寫英文字串。</param>
    /// <param name="k">可保留的字元種類數上限，範圍為 1 至 16。</param>
    /// <returns>已符合上限時回傳 0，否則回傳最少刪除次數。</returns>
    public int MinDeletion3(string s, int k)
    {
        var frequencies = CountFrequencies(s);
        if (frequencies.Count <= k)
        {
            return 0;
        }

        var counts = new List<int>(frequencies.Values);
        counts.Sort();

        // 最後 k 項是要保留的頻率，迴圈只累加前面的刪除成本。
        int deletions = 0;
        for (int i = 0; i < counts.Count - k; i++)
        {
            deletions += counts[i];
        }

        return deletions;
    }

    /// <summary>
    /// 掃描字串一次，以字元為鍵累加出現次數，供兩種字典解法共用。
    /// </summary>
    /// <param name="s">長度為 1 至 16 的小寫英文字串。</param>
    /// <returns>只包含實際出現的字元及其次數的字典，鍵的數量即為相異字元數。</returns>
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
