namespace leetcode_3872;

class Program
{
    /// <summary>
    /// 3872. Longest Arithmetic Sequence After Changing At Most One Element
    /// https://leetcode.com/problems/longest-arithmetic-sequence-after-changing-at-most-one-element/description/
    /// 3872. 替换最多一个元素后的最长等差子数组
    /// https://leetcode.cn/problems/longest-arithmetic-sequence-after-changing-at-most-one-element/description/
    /// 
    /// </summary>
    /// <param name="args"></param>
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }

    /// <summary>
    /// 方法一：前后缀分解
    /// </summary>
    /// <param name="nums"></param>
    /// <returns></returns>
    public int LongestArithmetic(int[] nums)
    {
        int n = nums.Length;

        // pre[i][0]：长度，pre[i][1]：公差
        var pre = new int[n, 2];
        var suf = new int[n, 2];

        pre[0, 0] = 1;
        pre[0, 1] = 0;
        int ans = 1;

        for (int i = 1; i < n; i++) 
		{
            int d = nums[i] - nums[i - 1];

            if (i > 1 && pre[i - 1, 1] == d) 
			{
                pre[i, 0] = pre[i - 1, 0] + 1;
                pre[i, 1] = d;
            } 
			else 
			{
                pre[i, 0] = 2;
                pre[i, 1] = d;
            }

            ans = Math.Max(ans, pre[i, 0]);
        }

        if (ans == n) 
		{
            return n;
        }
        ans++;

        suf[n - 1, 0] = 1;
        suf[n - 1, 1] = 0;

        for (int i = n - 2; i >= 0; i--) 
		{
            int d = nums[i + 1] - nums[i];

            if (i < n - 2 && suf[i + 1, 1] == d) 
			{
                suf[i, 0] = suf[i + 1, 0] + 1;
                suf[i, 1] = d;
            } 
			else 
			{
                suf[i, 0] = 2;
                suf[i, 1] = d;
            }
        }

        for (int i = 1; i < n - 1; i++) 
		{
            int d = nums[i + 1] - nums[i - 1];

            if (d % 2 != 0) 
			{
                continue;
            }
            int diff = d / 2;

            if (pre[i - 1, 1] == diff) 
			{
                ans = Math.Max(ans, pre[i - 1, 0] + 2);
            }

            if (suf[i + 1, 1] == diff) 
			{
                ans = Math.Max(ans, suf[i + 1, 0] + 2);
            }

            if (pre[i - 1, 1] == diff && suf[i + 1, 1] == diff) 
			{
                ans = Math.Max(ans, pre[i - 1, 0] + suf[i + 1, 0] + 1);
            }
        }

        return ans;        
    }
}
