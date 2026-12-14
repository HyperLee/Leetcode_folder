using System.Globalization;

namespace leetcode_643;

internal static class Program
{
    /// <summary>
    /// 643. Maximum Average Subarray I；643. 子陣列最大平均數 I。
    /// English URL: https://leetcode.com/problems/maximum-average-subarray-i/
    /// 中文 URL: https://leetcode.cn/problems/maximum-average-subarray-i/
    /// Given an integer array and k, return the largest average among all contiguous subarrays of length k.
    /// 給定整數陣列與 k，回傳所有長度為 k 的連續子陣列中最大的平均值。
    /// </summary>
    private static void Main()
    {
        Func<int[], int, double>[] solutions = [FindMaxAverage, FindMaxAverage2, FindMaxAverage3];
        int passedCount = 0;
        int totalCount = 0;

        foreach (var solve in solutions)
        {
            Console.WriteLine($"Solution: {solve.Method.Name}");
            CaseResult[] cases =
            [
                RunAverageCase(solve, "Official example", 12.75, [1, 12, -5, -6, 50, 3], 4),
                RunAverageCase(solve, "Minimum valid input", 5, [5], 1),
                RunAverageCase(solve, "k = 1 regression", -1, [-2, -1], 1),
                RunAverageCase(solve, "All negative values", -6.5, [-8, -6, -7], 2),
                RunAverageCase(solve, "k equals n", 14d / 3d, [7, -3, 10], 3),
                RunAverageCase(solve, "Last window wins", 2.5, [0, 4, 0, 3, 2], 2),
                RunAverageCase(solve, "First window wins", 7, [9, 5, 1], 2),
                RunAverageCase(solve, "All zeros", 0, [0, 0, 0], 2),
                RunUpperBoundCase(solve),
                RunInputUnchangedCase(solve)
            ];

            foreach (CaseResult caseResult in cases)
            {
                Console.WriteLine($"Case: {caseResult.Name}");
                Console.WriteLine($"Input: {caseResult.Input}");
                Console.WriteLine($"Expected: {caseResult.Expected}");
                Console.WriteLine($"Actual: {caseResult.Actual}");
                Console.WriteLine(caseResult.Passed ? "PASS" : "FAIL");
            }

            passedCount += cases.Count(result => result.Passed);
            totalCount += cases.Length;
        }

        Console.WriteLine($"Summary: {passedCount}/{totalCount} checks passed.");
        Environment.ExitCode = passedCount == totalCount ? 0 : 1;
    }

    /// <summary>
    /// 解法一：先建立第一個長度為 k 的視窗，再逐步右移，回傳最大平均值。
    /// </summary>
    public static double FindMaxAverage(int[] nums, int k)
    {
        int currentSum = 0;

        for (int index = 0; index < k; index++)
        {
            currentSum += nums[index];
        }

        int maxSum = currentSum;

        for (int right = k; right < nums.Length; right++)
        {
            // 固定視窗右移時只加入新右端並移除舊左端，總和始終對應長度 k 的連續區間。
            currentSum += nums[right] - nums[right - k];
            maxSum = Math.Max(maxSum, currentSum);
        }

        return (double)maxSum / k;
    }

    /// <summary>
    /// 解法二：用前綴和相減取得每個長度為 k 的區間總和，回傳最大平均值。
    /// </summary>
    public static double FindMaxAverage2(int[] nums, int k)
    {
        int n = nums.Length;
        int[] prefix = new int[n + 1];

        // prefix[i] 代表前 i 個元素的總和，prefix[0] 為 0。
        for (int i = 0; i < n; i++)
        {
            prefix[i + 1] = prefix[i] + nums[i];
        }

        int maxSum = prefix[k];

        // i 是區間的右邊界（不含），最後一個區間的右邊界為 n。
        for (int i = k + 1; i <= n; i++)
        {
            int currentSum = prefix[i] - prefix[i - k];
            maxSum = Math.Max(maxSum, currentSum);
        }

        return (double)maxSum / k;
    }

    /// <summary>
    /// 解法三：在單一迴圈內維護固定長度視窗，只比較完整視窗並回傳最大平均值。
    /// </summary>
    public static double FindMaxAverage3(int[] nums, int k)
    {
        int currentSum = 0;
        int maxSum = int.MinValue;

        for (int right = 0; right < nums.Length; right++)
        {
            currentSum += nums[right];

            // 加入第 k + 1 個元素後，移除舊左端。
            if (right >= k)
            {
                currentSum -= nums[right - k];
            }

            // 第一次湊滿 k 個元素時就要比較。
            if (right >= k - 1)
            {
                maxSum = Math.Max(maxSum, currentSum);
            }
        }

        return (double)maxSum / k;
    }

    private static CaseResult RunAverageCase(Func<int[], int, double> solve, string name, double expected, int[] nums, int k, string? input = null)
    {
        input ??= $"nums = {FormatNumbers(nums)}, k = {k}";
        double actual = solve(nums, k);
        return new CaseResult(name, input, FormatDouble(expected), FormatDouble(actual), AreClose(expected, actual));
    }

    private static CaseResult RunUpperBoundCase(Func<int[], int, double> solve)
    {
        const int valueCount = 100000;
        const int value = 10000;
        int[] nums = Enumerable.Repeat(value, valueCount).ToArray();
        return RunAverageCase(solve, "Upper-bound spot check", value, nums, valueCount, $"nums = [{value} x {valueCount}], k = {valueCount}");
    }

    private static CaseResult RunInputUnchangedCase(Func<int[], int, double> solve)
    {
        int[] nums = [1, 12, -5, -6, 50, 3];
        int[] original = (int[])nums.Clone();
        const int k = 4;
        string input = $"nums = {FormatNumbers(original)}, k = {k}";
        double actual = solve(nums, k);
        bool passed = AreClose(12.75, actual) && nums.SequenceEqual(original);
        string expected = $"average = 12.75; nums = {FormatNumbers(original)}";
        string actualDescription = $"average = {FormatDouble(actual)}; nums = {FormatNumbers(nums)}";
        return new CaseResult("Input remains unchanged", input, expected, actualDescription, passed);
    }

    private static bool AreClose(double expected, double actual)
    {
        return Math.Abs(expected - actual) <= 0.000001;
    }

    private static string FormatDouble(double value)
    {
        return value.ToString("0.######", CultureInfo.InvariantCulture);
    }

    private static string FormatNumbers(IEnumerable<int> values)
    {
        return $"[{string.Join(", ", values)}]";
    }

    private sealed record CaseResult(string Name, string Input, string Expected, string Actual, bool Passed);
}
