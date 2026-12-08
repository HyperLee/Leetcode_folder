namespace leetcode_2256;

class Program
{
    /// <summary>
    /// 2256. Minimum Average Difference
    /// https://leetcode.com/problems/minimum-average-difference/description/
    /// 2256. 最小平均差
    /// https://leetcode.cn/problems/minimum-average-difference/description/
    /// You are given a 0-indexed integer array nums of length n.
    /// 
    /// The average difference of the index i is the absolute difference
    /// between the average of the first i + 1 elements of nums and the
    /// average of the last n - i - 1 elements. Both averages should be
    /// rounded down to the nearest integer.
    /// 
    /// 
    /// Return the index with the minimum average difference.
    /// If there are multiple such indices, return the smallest one.
    /// 
    /// Note:
    /// 
    /// The absolute difference of two numbers is the absolute value of their difference.
    /// The average of n elements is the sum of the n elements divided (integer division) by n.
    /// The average of 0 elements is considered to be 0.
    /// 
    ///
    /// 繁體中文
    /// 給定一個長度為 n 的整數陣列 nums，索引從 0 開始。
    /// 
    /// 索引 i 的平均差，是 nums 的前 i + 1 個元素的平均值，
    /// 與最後 n - i - 1 個元素的平均值之間的絕對差。
    /// 兩個平均值都要向下取整。
    /// 
    /// 回傳平均差最小的索引。若有多個索引符合條件，回傳其中最小的索引。
    /// 注意事項
    /// 
    /// 兩個數的絕對差是兩數相減後取絕對值。
    /// n 個元素的平均值，是將這 n 個元素的總和除以 n，採用整數除法。
    /// 0 個元素的平均值視為 0。
    /// 
    /// </summary>
    /// <remarks>
    /// 以兩種解法執行同一組案例，比對各自回傳的最小平均差索引並輸出測試結果。
    /// 任一案例失敗時，結束碼為 1。
    /// </remarks>
    /// <param name="args"></param>
    static void Main(string[] args)
    {
        int[] largeInput = new int[100_000];
        Array.Fill(largeInput, 100_000, 0, 50_000);

        (string Name, int[] Nums, int Expected)[] testCases =
        [
            ("官方範例 1", [2, 5, 3, 9, 5, 3], 3),
            ("官方範例 2", [0], 0),
            ("非零單元素", [7], 0),
            ("同分時保留最早索引", [4, 4, 4], 0),
            ("最後一個索引最佳", [0, 3], 1),
            ("最大長度且總和超過 Int32", largeInput, 99_998)
        ];

        Program solution = new Program();
        (string Name, Func<int[], int> Solve)[] solutions =
        [
            ("累加前綴和", solution.MinimumAverageDifference),
            ("前綴和陣列", solution.MinimumAverageDifferenceWithPrefixArray)
        ];

        int passed = 0;
        foreach ((string solutionName, Func<int[], int> solve) in solutions)
        {
            foreach ((string caseName, int[] nums, int expected) in testCases)
            {
                int actual = solve(nums);
                bool matches = actual == expected;
                if (matches)
                {
                    passed++;
                }

                string status = matches ? "PASS" : "FAIL";
                Console.WriteLine($"[{status}] {solutionName}｜{caseName}（預期 {expected}，實際 {actual}）");
            }
        }

        int totalChecks = solutions.Length * testCases.Length;
        Console.WriteLine($"Passed {passed}/{totalChecks} checks.");
        Environment.ExitCode = passed == totalChecks ? 0 : 1;
    }

    /// <summary>
    /// 先求陣列總和，再從左至右累加前綴和，據此算出各分界左右兩段的整數平均值。
    /// 對符合題目限制的非空陣列，回傳平均差最小的零起算索引。若有同分，回傳最早的索引。
    /// </summary>
    /// <param name="nums">長度為 1 至 100,000 的陣列，每個元素介於 0 至 100,000。</param>
    /// <returns>平均差最小的索引。有多個最小值時回傳最小的索引。</returns>
    public int MinimumAverageDifference(int[] nums)
    {
        int bestIndex = 0;
        long totalSum = 0;
        foreach (int value in nums)
        {
            totalSum += value;
        }

        long prefixSum = 0;
        long minDifference = long.MaxValue;
        for (int i = 0; i < nums.Length; i++)
        {
            prefixSum += nums[i];
            int leftCount = i + 1;
            int rightCount = nums.Length - leftCount;
            long leftAverage = prefixSum / leftCount;

            // 右段總和可由總和扣掉目前的前綴和。右段為空時，平均值依題意為 0。
            long rightAverage = rightCount == 0 ? 0 : (totalSum - prefixSum) / rightCount;
            long difference = Math.Abs(leftAverage - rightAverage);

            // 從小到大掃描，只在平均差變小時更新，才能保留同分時最早的索引。
            if (difference < minDifference)
            {
                minDifference = difference;
                bestIndex = i;
            }
        }

        return bestIndex;
    }

    /// <summary>
    /// 建立前綴和陣列，再比對每個分界左右兩段的整數平均值。
    /// </summary>
    /// <param name="nums">長度為 1 至 100,000 的陣列，每個元素介於 0 至 100,000。</param>
    /// <returns>平均差最小的索引。有多個最小值時回傳最小的索引。</returns>
    public int MinimumAverageDifferenceWithPrefixArray(int[] nums)
    {
        int n = nums.Length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++)
        {
            prefix[i + 1] = prefix[i] + nums[i];
        }

        int bestIndex = 0;
        long minDifference = long.MaxValue;
        for (int i = 0; i < n; i++)
        {
            int leftCount = i + 1;
            int rightCount = n - leftCount;
            long leftSum = prefix[leftCount];
            long rightSum = prefix[n] - leftSum;
            long leftAverage = leftSum / leftCount;
            long rightAverage = rightCount == 0 ? 0 : rightSum / rightCount;
            long difference = Math.Abs(leftAverage - rightAverage);

            if (difference < minDifference)
            {
                minDifference = difference;
                bestIndex = i;
            }
        }

        return bestIndex;
    }
}