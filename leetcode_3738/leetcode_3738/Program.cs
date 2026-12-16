namespace leetcode_3738;

class Program
{
    /// <summary>
    /// 3738. Longest Non-Decreasing Subarray After Replacing at Most One Element
    /// https://leetcode.com/problems/longest-non-decreasing-subarray-after-replacing-at-most-one-element/description/
    /// <para>
    /// You are given an integer array <c>nums</c>.
    ///
    /// You are allowed to replace at most one element in the array with any other integer value of your choice.
    ///
    /// Return the length of the longest non-decreasing subarray that can be obtained after performing at most one replacement.
    ///
    /// An array is said to be non-decreasing if each element is greater than or equal to its previous one (if it exists).
    /// </para>
    /// <para>
    /// 3738. 替換至多一個元素後最長非遞減子陣列
    /// https://leetcode.cn/problems/longest-non-decreasing-subarray-after-replacing-at-most-one-element/description/
    ///
    /// 給定一個整數陣列 <c>nums</c>。
    ///
    /// 你最多可以將陣列中的一個元素替換成任意整數值。
    ///
    /// 請回傳至多進行一次替換後所能取得的最長非遞減子陣列長度。
    ///
    /// 若陣列中的每個元素都大於或等於前一個元素（若存在前一個元素），則稱該陣列為非遞減陣列。
    /// </para>
    /// </summary>
    /// <param name="args"></param> <summary>
    /// 
    /// </summary>
    /// <param name="args"></param>
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }

    /// <summary>
    /// 方法一：枚举非递减段
    /// </summary>
    /// <param name="nums"></param>
    /// <returns></returns>
    public int LongestSubarray(int[] nums)
    {
        int n = nums.Length;
        int res = 1;
        int pre = 0;
        int l = 0;

        while(l < n)
        {
            int r = l;
            while(r + 1 < n && nums[r] <= nums[r + 1])
            {
                r++;
            }

            int length = r - l + 1;
            res = Math.Max(res, Math.Min(n, length + 1));
            if(l > 0 && (pre == 1 || length == 1 || nums[l - 2] <= nums[l] || nums[l - 1] <= nums[l + 1]))
            {
                res = Math.Max(res, pre + length);
            }

            pre = length;
            l = r + 1;
        }
        return res;
    }
}
