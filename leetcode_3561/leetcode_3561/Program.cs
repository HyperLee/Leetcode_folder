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
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }
}
