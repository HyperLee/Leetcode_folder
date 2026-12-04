namespace leetcode_3884;

class Program
{
    /// <summary>
    /// 3884. First Matching Character From Both Ends
    /// https://leetcode.com/problems/first-matching-character-from-both-ends/description/
    /// 3884. 双端字符匹配
    /// https://leetcode.cn/problems/first-matching-character-from-both-ends/description/
    /// 
    /// You are given a string s of length n consisting of lowercase English letters.
    /// Return the smallest index i such that s[i] == s[n - i - 1].
    /// If no such index exists, return -1.
    /// 繁體中文
    /// 給定一個長度為 n 的字串 s，其中只包含小寫英文字母。
    /// 回傳滿足 s[i] == s[n - i - 1] 的最小索引 i。
    /// 如果沒有符合條件的索引，回傳 -1。
    /// </summary>
    /// <remarks>
    /// 使用內建案例驗證 <see cref="FirstMatchingIndex"/> 和 <see cref="FirstMatchingIndexTwoPointers"/>，並列出各筆結果與通過筆數。
    /// </remarks>
    /// <param name="args">命令列參數，此測試入口無需傳入參數。</param>
    /// <returns>全部案例通過時回傳 0，有任一案例失敗時回傳 1。</returns>
    private static int Main(string[] args)
    {
        (string Name, string Input, int Expected)[] testCases =
        [
            ("First of multiple matches", "abcacbd", 1),
            ("Odd-length center match", "abc", 1),
            ("Even-length no match", "abcdab", -1),
            ("Match at index zero", "abba", 0),
            ("Single character", "a", 0),
            ("Maximum length, innermost match", new string('a', 50) + "a" + new string('b', 49), 49)
        ];

        Program solution = new();
        int passedCount = 0;

        foreach ((string name, string input, int expected) in testCases)
        {
            int singleIndexResult = solution.FirstMatchingIndex(input);
            int twoPointersResult = solution.FirstMatchingIndexTwoPointers(input);
            bool passed = singleIndexResult == expected && twoPointersResult == expected;
            if (passed)
            {
                passedCount++;
            }

            string status = passed ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name} | s=\"{input}\" | expected={expected} | singleIndex={singleIndexResult} | twoPointers={twoPointersResult}");
        }

        Console.WriteLine($"{passedCount}/{testCases.Length} tests passed.");
        return passedCount == testCases.Length ? 0 : 1;
    }

    /// <summary>
    /// 從字串兩端往中央逐組比較對稱字元，找出第一組相同字元的左側索引。
    /// </summary>
    /// <param name="s">長度介於 1 到 100 且只含小寫英文字母的字串。</param>
    /// <returns>最小的符合條件索引。若找不到相同的對稱字元，回傳 -1。</returns>
    public int FirstMatchingIndex(string s)
    {
        int n = s.Length;

        // 每組對稱位置只需比較一次。奇數長度還要比較中央字元和自己。
        for (int i = 0; i < (n + 1) / 2; i++)
        {
            if (s[i] == s[n - i - 1])
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>
    /// 用兩個指標從字串兩端往中央比較對稱字元，找出第一組相同字元的左側索引。
    /// </summary>
    /// <param name="s">長度介於 1 到 100 且只含小寫英文字母的字串。</param>
    /// <returns>最小的符合條件索引。若找不到相同的對稱字元，回傳 -1。</returns>
    public int FirstMatchingIndexTwoPointers(string s)
    {
        int left = 0;
        int right = s.Length - 1;

        // 指標相遇時仍須比較，因為奇數長度的中央字元可和自己配對。
        while (left <= right)
        {
            if (s[left] == s[right])
            {
                return left;
            }

            // 兩端各往內移一格，讓 left + right 始終等於 s.Length - 1。
            left++;
            right--;
        }

        return -1;
    }
}
