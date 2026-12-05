using System.Text;

namespace leetcode_3561;

class Program
{
    /// <summary>
    /// 3561. Resulting String After Adjacent Removals
    /// https://leetcode.com/problems/resulting-string-after-adjacent-removals/description/
    /// You are given a string s consisting of lowercase English letters.
    /// You must repeatedly perform the following operation while the string s has at least two consecutive characters:
    /// Remove the leftmost pair of adjacent characters in the string that are consecutive in the alphabet, in either order (e.g., 'a' and 'b', or 'b' and 'a').
    /// Shift the remaining characters to the left to fill the gap.
    /// Return the resulting string after no more operations can be performed.
    /// Note: Consider the alphabet as circular, thus 'a' and 'z' are consecutive.
    /// 
    /// 3561. 移除相鄰字元（繁體中文）
    /// https://leetcode.cn/problems/resulting-string-after-adjacent-removals/description/
    /// 給定一個只由小寫英文字母組成的字串 s。
    /// 只要字串中還有符合條件的一對字元，就必須重複以下操作：
    /// 移除最靠左的合格字元對。這兩個字元必須在字串中相鄰，且在英文字母表中連續，順序不限，例如 a、b 或 b、a。
    /// 將剩餘字元向左移以填補空缺。
    /// 直到無法再移除時，回傳剩下的字串。
    /// 注意：英文字母表視為環狀，因此 a 和 z 也算連續。
    /// </summary>
    /// <param name="args">Command-line arguments.</param>
    /// <remarks>
    /// 不需命令列參數。執行內建測資並列印每筆結果及通過總數，全部通過時結束碼為 0，否則為 1。
    /// </remarks>
    private static int Main(string[] args)
    {
        Program solution = new Program();
        string maxLengthInput = string.Concat(Enumerable.Repeat("ac", 50_000));
        (string Name, string Input, string Expected)[] cases =
        [
            ("官方範例 1（最左優先）", "abc", "c"),
            ("官方範例 2（連鎖移除）", "adcb", ""),
            ("官方範例 3（環狀相鄰）", "zadb", "db"),
            ("單一字元", "q", "q"),
            ("環狀相鄰 az", "az", ""),
            ("環狀相鄰 za", "za", ""),
            ("連鎖移除 acdb", "acdb", ""),
            ("沒有可移除的字元對", "ace", "ace"),
            ("重複字元", "aa", "aa"),
            ("長度上限 100,000", maxLengthInput, maxLengthInput)
        ];

        int passedCount = 0;
        foreach ((string name, string input, string expected) in cases)
        {
            string actual = solution.ResultingString(input);
            bool passed = actual == expected;
            if (passed)
            {
                passedCount++;
            }

            Console.WriteLine($"[{(passed ? "PASS" : "FAIL")}] {name}");
        }

        Console.WriteLine($"{passedCount}/{cases.Length}");
        return passedCount == cases.Length ? 0 : 1;
    }

    /// <summary>
    /// 對長度為 1 到 100,000 的小寫英文字串，使用堆疊由左至右配對，
    /// 依題意反覆移除最靠左的相鄰字母對，並回傳剩餘字串。全部移除時回傳空字串。
    /// </summary>
    /// <param name="s">長度為 1 到 100,000 且只包含小寫英文字母的字串。</param>
    /// <returns>沒有可移除字元對的剩餘字串，可能為空字串。</returns>
    public string ResultingString(string s)
    {
        StringBuilder remaining = new StringBuilder(s.Length);
        foreach (char current in s)
        {
            // 已處理的前綴沒有可移除的字元對，新字元只能和堆疊頂端形成新的配對。
            if (remaining.Length > 0)
            {
                int difference = Math.Abs(remaining[remaining.Length - 1] - current);
                // 差 1 代表一般相鄰，差 25 則代表環狀字母表中的 a 和 z。
                if (difference == 1 || difference == 25)
                {
                    // 彈出堆疊頂端並略過目前字元，下一個字元會和新的頂端比較。
                    remaining.Length--;
                    continue;
                }
            }

            remaining.Append(current);
        }

        return remaining.ToString();
    }
}
