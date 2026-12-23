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
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }

    /// <summary>
    /// 方法一：贡献法
    /// </summary>
    /// <param name="s"></param>
    /// <returns></returns>
    public long AppealSum(string s)
    {
        int[] last = new int[26];
        Array.Fill(last, -1);
        int n = s.Length;
        long ans = 0;
        for (int i = 0; i < n; i++)
        {
            int index = s[i] - 'a';
            ans += (long)(i - last[index]) * (n - i);
            last[index] = i;
        }
        return ans;
    }

    /// <summary>
    /// 方法二：增量法
    /// </summary>
    /// <param name="s"></param>
    /// <returns></returns>
    public long AppealSum2(string s)
    {
        int[] last = new int[26];
        for (int i = 0; i < 26; i++) {
            last[i] = -1;
        }
        long ans = 0;
        int sum = 0;
        for (int i = 0; i < s.Length; i++) {
            int c = s[i] - 'a';
            sum += i - last[c];
            ans += sum;
            last[c] = i;
        }
        return ans;    
    }
}
