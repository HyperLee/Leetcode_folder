namespace leetcode_3738;

class Program
{
    /// <summary>
    /// 3738. Longest Non-Decreasing Subarray After Replacing at Most One Element
    /// https://leetcode.com/problems/longest-non-decreasing-subarray-after-replacing-at-most-one-element/description/
    /// 3738. 替换至多一个元素后最长非递减子数组
    /// https://leetcode.cn/problems/longest-non-decreasing-subarray-after-replacing-at-most-one-element/description/
    /// 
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
