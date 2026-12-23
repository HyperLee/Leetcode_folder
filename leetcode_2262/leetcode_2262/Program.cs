namespace leetcode_2262;

class Program
{
    /// <summary>
    /// https://leetcode.com/problems/total-appeal-of-a-string/description/
    /// 2262. Total Appeal of A String
    /// The appeal of a string is the number of distinct characters found in the string.
    /// For example, the appeal of "abbca" is 3 because it has 3 distinct characters: 'a', 'b', and 'c'.
    /// Given a string s, return the total appeal of all of its substrings.
    /// A substring is a contiguous sequence of characters within a string.
    ///
    /// https://leetcode.cn/problems/total-appeal-of-a-string/description/
    /// 2262. 字串的總引力
    /// 字串的引力是指該字串中不同字元的數量。
    /// 例如，"abbca" 的引力為 3，因為它包含 'a'、'b' 和 'c' 這 3 個不同的字元。
    /// 給定一個字串 s，請回傳其所有子字串的引力總和。
    /// 子字串是字串中一段連續的字元序列。
    /// </summary>
    /// <param name="args">命令列引數。</param>
    /// <remarks>
    /// 以內建案例分別驗證貢獻法與增量法，列出預期值、實際值和通過總數。
    /// 不需命令列輸入。若任一結果不符，程式結束碼為 1。
    /// </remarks>
    static void Main(string[] args)
    {
        Program solution = new Program();
        (string Name, string Input, long Expected)[] cases =
        [
            ("單一字元", "a", 1),
            ("全部相同", "aaaa", 10),
            ("混合重複", "abbca", 28),
            ("全部相異", "code", 20),
            // 中間唯一的 b 就貢獻 50,000 × 50,001，足以檢查乘法是否溢位。
            ("長字串", new string('a', 49_999) + "b" + new string('a', 50_000), 7_500_099_999L)
        ];
        (string Name, Func<string, long> Solve)[] methods =
        [
            (nameof(AppealSum), solution.AppealSum),
            (nameof(AppealSum2), solution.AppealSum2)
        ];

        int passed = 0;
        foreach ((string name, string input, long expected) in cases)
        {
            foreach ((string method, Func<string, long> solve) in methods)
            {
                long actual = solve(input);
                bool success = actual == expected;
                if (success)
                {
                    passed++;
                }

                Console.WriteLine($"[{(success ? "通過" : "失敗")}] {name} {method} 預期 {expected}，實際 {actual}");
            }
        }

        int total = cases.Length * methods.Length;
        Console.WriteLine($"通過 {passed}/{total} 項檢查");
        Environment.ExitCode = passed == total ? 0 : 1;
    }

    /// <summary>
    /// 貢獻法。對每個位置計算它是子字串中該字元首次出現的區間數，
    /// 加總後得到所有非空子字串的引力總和。
    /// </summary>
    /// <param name="s">長度為 1 至 100,000，僅含小寫英文字母的字串。</param>
    /// <returns>所有連續非空子字串各自的相異字元數之和。</returns>
    public long AppealSum(string s)
    {
        int[] last = new int[26];
        // 尚未出現時視為位於 -1，讓起點 0 也能列入計算。
        Array.Fill(last, -1);
        int n = s.Length;
        long ans = 0;
        for (int i = 0; i < n; i++)
        {
            int index = s[i] - 'a';
            // 起點在上次出現位置之後且不超過 i，終點可從 i 選到 n - 1。
            // 先轉為 long，因為單一位置的貢獻就可能超過 int 上限。
            ans += (long)(i - last[index]) * (n - i);
            last[index] = i;
        }
        return ans;
    }

    /// <summary>
    /// 增量法。將右端點逐一向右移動，依新字元上次出現的位置更新
    /// 以當前位置結尾的子字串引力和，再累加得到總引力。
    /// </summary>
    /// <param name="s">長度為 1 至 100,000，僅含小寫英文字母的字串。</param>
    /// <returns>所有連續非空子字串各自的相異字元數之和。</returns>
    public long AppealSum2(string s)
    {
        int[] last = new int[26];
        Array.Fill(last, -1);
        long ans = 0;
        int sum = 0;
        for (int i = 0; i < s.Length; i++)
        {
            int c = s[i] - 'a';
            // 只有起點在上次出現位置之後的區間會多一種字元，包含單字元區間 [i, i]。
            sum += i - last[c];
            // sum 只涵蓋以 i 結尾的區間，ans 則累計所有已處理的右端點。
            ans += sum;
            last[c] = i;
        }
        return ans;
    }
}