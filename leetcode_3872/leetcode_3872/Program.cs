namespace leetcode_3872;

class Program
{
    /// <summary>
    /// 3872. Longest Arithmetic Sequence After Changing At Most One Element
    /// https://leetcode.com/problems/longest-arithmetic-sequence-after-changing-at-most-one-element/description/
    /// 3872. 替换最多一个元素后的最长等差子数组
    /// https://leetcode.cn/problems/longest-arithmetic-sequence-after-changing-at-most-one-element/description/
    /// <para>English:</para>
    /// <para>You are given an integer array <c>nums</c>.</para>
    /// <para>A subarray is arithmetic if the difference between consecutive elements in the subarray is constant.</para>
    /// <para>You can replace at most one element in <c>nums</c> with any integer. Then, you select an arithmetic subarray from <c>nums</c>.</para>
    /// <para>Return an integer denoting the maximum length of the arithmetic subarray you can select.</para>
    /// <para>繁體中文：</para>
    /// <para>給定一個整數陣列 <c>nums</c>。</para>
    /// <para>若子陣列中相鄰元素的差為固定值，則該子陣列稱為等差子陣列。</para>
    /// <para>你可以將 <c>nums</c> 中最多一個元素替換成任意整數，接著從 <c>nums</c> 中選取一個等差子陣列。</para>
    /// <para>請回傳你能選取的最長等差子陣列長度。</para>
    /// </summary>
    /// <param name="args"></param>
    static void Main(string[] args)
    {
        var cases = new (int[] Nums, int Expected)[]
        {
            ([9, 7, 5, 10, 1], 5),
            ([1, 2, 6, 7], 3),
            ([1, 3, 5, 7, 9], 5),
            ([5, 5, 5, 5, 5], 5),
            ([1, 3, 100, 7, 9], 5),
            ([100, 2, 3, 4, 5], 5),
            ([1, 2, 3, 4, 100], 5),
            ([1, 3, 100, 6, 8], 3),
            ([1, 3, 99, 7, 10], 4),
            ([1, 4, 99, 8, 10], 4)
        };

        var solution = new Program();
        Func<int[], int>[] methods =
        [
            solution.LongestArithmetic,
            solution.LongestArithmetic2,
            solution.LongestArithmetic3
        ];
        int passed = 0;
        for (int index = 0; index < cases.Length; index++)
        {
            var (nums, expected) = cases[index];
            Console.WriteLine($"Test {index + 1:00}: [{string.Join(", ", nums)}]");
            Console.WriteLine($"Expected: {expected}");
            foreach (var solve in methods)
            {
                int actual = solve(nums);
                bool success = actual == expected;
                if (success)
                {
                    passed++;
                }

                Console.WriteLine($"  {solve.Method.Name,-18} = {actual}  {(success ? "PASS" : "FAIL")}");
            }

            Console.WriteLine();
        }

        int total = cases.Length * methods.Length;
        Console.WriteLine($"Passed {passed}/{total}");
        Environment.ExitCode = passed == total ? 0 : 1;
    }

    /// <summary>
    /// 以「前後綴分解」求出最多替換一個元素後的最長連續等差子陣列長度。
    /// 先記錄各位置左右兩側的等差區段，再比較端點延伸與替換中間元素後可串接的長度。
    /// </summary>
    /// <param name="nums">長度介於 4 與 100,000 的整數陣列，每個元素介於 1 與 100,000，均含上下限。</param>
    /// <returns>不替換或將一個元素改為任意整數時，可取得的最大連續等差長度。</returns>
    public int LongestArithmetic(int[] nums)
    {
        int n = nums.Length;

        // pre 以 i 結尾，suf 以 i 開頭。第 0 欄存最長等差區段長度，第 1 欄存公差。
        // 單一元素沒有固定公差，表中的 0 僅為初始值。
        var pre = new int[n, 2];
        var suf = new int[n, 2];

        pre[0, 0] = 1;
        pre[0, 1] = 0;
        int ans = 1;

        for (int i = 1; i < n; i++)
        {
            int d = nums[i] - nums[i - 1];

            // 公差相同才能延續前一段，否則從最後兩個元素重新起算。
            if (i > 1 && pre[i - 1, 1] == d)
            {
                pre[i, 0] = pre[i - 1, 0] + 1;
            }
            else
            {
                pre[i, 0] = 2;
            }

            pre[i, 1] = d;
            ans = Math.Max(ans, pre[i, 0]);
        }

        // 整個陣列已等差，無須替換就達到長度上限。
        if (ans == n)
        {
            return n;
        }

        // 最長區段外至少還有一個相鄰元素，可將它改成符合公差的值來延長一格。
        ans++;

        suf[n - 1, 0] = 1;
        suf[n - 1, 1] = 0;

        for (int i = n - 2; i >= 0; i--)
        {
            // 雖然由右往左掃描，公差仍以右值減左值，才能與前綴直接比較。
            int d = nums[i + 1] - nums[i];

            if (i < n - 2 && suf[i + 1, 1] == d)
            {
                suf[i, 0] = suf[i + 1, 0] + 1;
            }
            else
            {
                suf[i, 0] = 2;
            }

            suf[i, 1] = d;
        }

        for (int i = 1; i < n - 1; i++)
        {
            // 左右鄰居相隔兩步，差值必須是公差的兩倍，才有整數中點。
            int d = nums[i + 1] - nums[i - 1];
            if (d % 2 != 0)
            {
                continue;
            }

            int diff = d / 2;

            // 左段可延續時，額外計入替換位置與右鄰居。右側同理。
            if (pre[i - 1, 1] == diff)
            {
                ans = Math.Max(ans, pre[i - 1, 0] + 2);
            }

            if (suf[i + 1, 1] == diff)
            {
                ans = Math.Max(ans, suf[i + 1, 0] + 2);
            }

            // 兩段都符合時可全部串接，替換位置只計算一次。
            if (pre[i - 1, 1] == diff && suf[i + 1, 1] == diff)
            {
                ans = Math.Max(ans, pre[i - 1, 0] + suf[i + 1, 0] + 1);
            }
        }

        return ans;
    }

    // 方法二、三改寫自灵茶山艾府的力扣題解（Java 分組循環、Python 狀態機 DP）。
    // https://leetcode.cn/problems/longest-arithmetic-sequence-after-changing-at-most-one-element/solutions/3925831/qian-hou-zhui-fen-jie-pythonjavacgo-by-e-hys8/

    /// <summary>
    /// 以分組循環找出最多替換一項後的最長等差子陣列。
    /// 固定每組前兩項的公差，分別嘗試替換左、右鄰居。時間 O(n)，額外空間 O(1)。
    /// </summary>
    /// <param name="nums">長度為 4 至 100,000 的整數陣列，每項介於 1 至 100,000。</param>
    /// <returns>最多替換一項為任意整數後，可取得的最長連續等差長度。</returns>
    public int LongestArithmetic2(int[] nums)
    {
        int n = nums.Length;
        int ans = 0;
        int i = 1;
        while (i < n)
        {
            // 固定兩個不替換的相鄰元素。掃描後 [start, i) 是公差為 d 的完整區段。
            int start = i - 1;
            int d = nums[i] - nums[i - 1];
            i++;
            while (i < n && nums[i] - nums[i - 1] == d)
            {
                i++;
            }

            // 替換 start - 1 後，跨兩步的差必須是 2d 才能接上 start - 2。
            // 若左側還能再接更長，前面的同公差區段向右延伸時已經算過。
            if (start >= 2 && nums[start] - nums[start - 2] == 2 * d)
            {
                ans = Math.Max(ans, i - start + 2);
            }
            else
            {
                ans = Math.Max(ans, i - Math.Max(start - 1, 0));
            }

            if (i == n)
            {
                break;
            }

            // 改用 j 試算替換 i 後能接多遠，保留 i - 1 和原本的 i 作為下一組起點。
            if (i + 1 < n && nums[i + 1] - nums[i - 1] == 2 * d)
            {
                int j = i + 2;
                while (j < n && nums[j] - nums[j - 1] == d)
                {
                    j++;
                }

                ans = Math.Max(ans, j - start);
            }
            else
            {
                // 即使接不上 i + 1，仍可把 i 改成這一段的下一項。
                ans = Math.Max(ans, i - start + 1);
            }
        }

        return ans;
    }

    /// <summary>
    /// 以狀態機動態規劃求最多替換一項後的最長等差子陣列。
    /// 依替換位置與右端點的距離分成四種狀態，由左往右遞推。時間 O(n)，額外空間 O(n)。
    /// </summary>
    /// <param name="nums">長度為 4 至 100,000 的整數陣列，每項介於 1 至 100,000。</param>
    /// <returns>所有右端點與替換狀態中，最長的連續等差長度。</returns>
    public int LongestArithmetic3(int[] nums)
    {
        int n = nums.Length;
        var dp = new int[n, 4];
        // 一項或兩項一定等差，這兩列也作為尚無足夠元素時的初始長度。
        for (int state = 0; state < 4; state++)
        {
            dp[0, state] = 1;
            dp[1, state] = 2;
        }

        int ans = 2;
        for (int i = 2; i < n; i++)
        {
            int d = nums[i] - nums[i - 1];
            bool sameDiff = nums[i - 1] - nums[i - 2] == d;

            // 0：未替換。最後兩步公差不同時，只保留最後一對。
            dp[i, 0] = sameDiff ? dp[i - 1, 0] + 1 : 2;

            // 1：替換位置在 i - 2 或更早。由最後兩項反推 i - 2，至少可取三項。
            dp[i, 1] = 3;
            if (i >= 3 && nums[i - 1] - nums[i - 3] == 2 * d)
            {
                // 上一列的狀態 3 改的是 i - 2，跨兩步的差確認它能接上目前的公差。
                dp[i, 1] = dp[i - 1, 3] + 1;
            }

            if (sameDiff)
            {
                // 替換位置更早，最後三項皆保留原值。
                dp[i, 1] = Math.Max(dp[i, 1], dp[i - 1, 1] + 1);
            }

            // 2：替換 i，沿用前一段的公差補上最後一項。
            dp[i, 2] = dp[i - 1, 0] + 1;

            // 3：替換 i - 1。中點必須是整數，且公差吻合時才能接上 i - 2 以前的區段。
            int gap = nums[i] - nums[i - 2];
            dp[i, 3] = 2;
            if (gap % 2 == 0)
            {
                dp[i, 3] = 3;
                if (i >= 3 && nums[i - 2] - nums[i - 3] == gap / 2)
                {
                    dp[i, 3] = dp[i - 2, 0] + 2;
                }
            }

            for (int state = 0; state < 4; state++)
            {
                ans = Math.Max(ans, dp[i, state]);
            }
        }

        return ans;
    }
}
