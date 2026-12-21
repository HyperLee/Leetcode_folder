namespace leetcode_2104;

class Program
{
    /// <summary>
    /// <para><see href="https://leetcode.com/problems/sum-of-subarray-ranges/description/">2104. Sum of Subarray Ranges</see></para>
    /// <para>You are given an integer array <c>nums</c>. The range of a subarray of <c>nums</c>
    /// is the difference between the largest and smallest element in the subarray.</para>
    /// <para>Return the sum of all subarray ranges of <c>nums</c>.</para>
    /// <para>A subarray is a contiguous non-empty sequence of elements within an array.</para>
    ///
    /// <para><see href="https://leetcode.cn/problems/sum-of-subarray-ranges/description/">2104. 子陣列範圍總和</see></para>
    /// <para>給定一個整數陣列 <c>nums</c>。<c>nums</c> 的任一子陣列的範圍，是該子陣列中的最大值減去最小值所得的差。</para>
    /// <para>請回傳 <c>nums</c> 所有子陣列的範圍總和。</para>
    /// <para>子陣列是陣列中一段連續且非空的元素序列。</para>
    /// </summary>
    /// <param name="args"></param>
    /// <remarks>
    /// 使用內建案例驗證兩種解法，無須命令列輸入。逐筆顯示結果並統計通過次數。
    /// </remarks>
    /// <returns>全部通過回傳 0，任一結果不符回傳 1。</returns>
    static int Main(string[] args)
    {
        var program = new Program();
        (int[] Nums, long Expected)[] cases =
        [
            ([1, 2, 3], 4),
            ([1, 3, 3], 4),
            ([4, -2, -3, 4, 1], 59),
            ([7], 0),
            ([5, 5, 5], 0),
            ([-1, -2, -3], 4),
            ([3, 1, 1, 3], 10),
            ([-1_000_000_000, 1_000_000_000, -1_000_000_000], 6_000_000_000L)
        ];
        (string Name, Func<int[], long> Solve)[] solutions =
        [
            ("枚舉法", program.SubArrayRanges),
            ("單調堆疊法", program.SubArrayRanges2)
        ];

        int passed = 0;
        foreach (var (nums, expected) in cases)
        {
            Console.WriteLine($"輸入 [{string.Join(", ", nums)}]，預期 {expected}");
            foreach (var (name, solve) in solutions)
            {
                long actual = solve(nums);
                bool success = actual == expected;
                Console.WriteLine($"  {name}：實際 {actual} [{(success ? "PASS" : "FAIL")}]");
                if (success)
                {
                    passed++;
                }
            }
        }

        int total = cases.Length * solutions.Length;
        Console.WriteLine($"驗證結果：{passed}/{total} 通過，{total - passed} 失敗");
        return passed == total ? 0 : 1;
    }

    /// <summary>
    /// 固定左端點，向右擴展並維護區間極值，累加所有非空連續子陣列的範圍。
    /// </summary>
    /// <param name="nums">長度為 1 至 1000，各元素介於 -10⁹ 與 10⁹ 的整數陣列。</param>
    /// <returns>所有子陣列的最大值與最小值之差的總和。</returns>
    public long SubArrayRanges(int[] nums)
    {
        int n = nums.Length;
        long res = 0;

        for (int i = 0; i < n; i++)
        {
            // 左端點改變時重新初始化，避免上一輪的極值影響新區間。
            int minVal = int.MaxValue;
            int maxVal = int.MinValue;

            for (int j = i; j < n; j++)
            {
                // 每次只新增 nums[j]，可沿用前一個區間的極值。
                minVal = Math.Min(minVal, nums[j]);
                maxVal = Math.Max(maxVal, nums[j]);

                res += maxVal - minVal;
            }
        }
        return res;
    }

    /// <summary>
    /// 用單調堆疊找出每個元素能代表最大值或最小值的邊界，
    /// 依子陣列數量計算貢獻，再以最大值總和減去最小值總和。
    /// </summary>
    /// <param name="nums">長度為 1 至 1000，各元素介於 -10⁹ 與 10⁹ 的整數陣列。</param>
    /// <returns>所有非空連續子陣列的範圍總和。</returns>
    public long SubArrayRanges2(int[] nums)
    {
        int n = nums.Length;
        int[] minLeft = new int[n];
        int[] minRight = new int[n];
        int[] maxLeft = new int[n];
        int[] maxRight = new int[n];
        Stack<int> minStack = new Stack<int>();
        Stack<int> maxStack = new Stack<int>();

        // 左界找最近的 ≤ 目前值（最小值）與 > 目前值（最大值）的索引。
        // 找不到時用 -1，右界則用 n，兩者都不屬於可選區間。
        for (int i = 0; i < n; i++)
        {
            while (minStack.Count > 0 && nums[minStack.Peek()] > nums[i])
            {
                minStack.Pop();
            }
            minLeft[i] = minStack.Count == 0 ? -1 : minStack.Peek();
            minStack.Push(i);

            while (maxStack.Count > 0 && nums[maxStack.Peek()] <= nums[i])
            {
                maxStack.Pop();
            }
            maxLeft[i] = maxStack.Count == 0 ? -1 : maxStack.Peek();
            maxStack.Push(i);
        }

        // 反向掃描只考慮右側索引，清除前一輪的候選。
        minStack.Clear();
        maxStack.Clear();
        for (int i = n - 1; i >= 0; i--)
        {
            // 右界找嚴格較小值，讓左側相等的最小值可以涵蓋右側。
            while (minStack.Count > 0 && nums[minStack.Peek()] >= nums[i])
            {
                minStack.Pop();
            }
            minRight[i] = minStack.Count == 0 ? n : minStack.Peek();
            minStack.Push(i);

            // 右界保留相等的最大值，阻止左側元素重複計入同一區間。
            while (maxStack.Count > 0 && nums[maxStack.Peek()] < nums[i])
            {
                maxStack.Pop();
            }
            maxRight[i] = maxStack.Count == 0 ? n : maxStack.Peek();
            maxStack.Push(i);
        }

        long sumMax = 0, sumMin = 0;
        for (int i = 0; i < n; i++)
        {
            // 左右端點可獨立選擇。先轉成 long，避免乘上元素值時發生 int 溢位。
            sumMax += (long)(maxRight[i] - i) * (i - maxLeft[i]) * nums[i];
            sumMin += (long)(minRight[i] - i) * (i - minLeft[i]) * nums[i];
        }
        return sumMax - sumMin;
    }
}
