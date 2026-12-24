namespace leetcode_319;

class Program
{
    /// <summary>
    /// 319. Bulb Switcher
    /// https://leetcode.com/problems/bulb-switcher/description/
    /// There are n bulbs that are initially off. You first turn on all the bulbs, then you turn off every second bulb.
    /// On the third round, you toggle every third bulb (turning on if it's off or turning off if it's on). For the ith round, you toggle every i bulb. For the nth round, you only toggle the last bulb.
    /// Return the number of bulbs that are on after n rounds.
    ///
    /// 319. 燈泡開關
    /// https://leetcode.cn/problems/bulb-switcher/description/
    /// 有 n 顆燈泡，起初全部熄滅。第一輪，你打開所有燈泡。第二輪，你關掉編號為 2 的倍數的燈泡。
    /// 第三輪，你切換所有編號為 3 的倍數的燈泡狀態（熄滅的就打開，亮著的就關掉）。
    /// 第 i 輪，你切換所有編號為 i 的倍數的燈泡狀態。第 n 輪，你只切換最後一顆燈泡的狀態。
    /// 回傳經過 n 輪後仍亮著的燈泡數量。
    /// </summary>
    /// <param name="args"></param>
    /// <remarks>
    /// 使用內建案例核對四種解法，大型案例略過模擬法，忽略命令列參數。
    /// 輸出各案例的預期值與實際值，若有差異則以非零結束碼回報。
    /// </remarks>
    static void Main(string[] args)
    {
        var solution = new Program();
        (int n, int expected)[] cases =
        [
            (0, 0), (1, 1), (3, 1), (8, 2), (9, 3), (10, 3), (20, 4),
            (1_000_000_000, 31_622)
        ];

        foreach (var (n, expected) in cases)
        {
            int math = solution.BulbSwitch(n);
            int squares = solution.BulbSwitchEnumerateSquares(n);
            int binary = solution.BulbSwitchBinarySearch(n);
            Console.Write($"n={n}, expected={expected}, math={math}, squares={squares}, binary={binary}");
            if (math != expected || squares != expected || binary != expected)
            {
                Environment.ExitCode = 1;
            }

            // 只用小型案例模擬，避免上限案例耗用大量時間與記憶體。
            if (n <= 20)
            {
                int simulation = solution.BulbSwitchSimulation(n);
                Console.Write($", simulation={simulation}");
                if (simulation != expected)
                {
                    Environment.ExitCode = 1;
                }
            }

            Console.WriteLine();
        }

        Console.WriteLine(Environment.ExitCode == 0 ? "All tests passed." : "Tests failed.");
    }

    /// <summary>
    /// 計算 1 到 n 之間的完全平方數個數，得到 n 輪後仍亮著的燈泡數。
    /// </summary>
    /// <param name="n">燈泡數與輪數，範圍為 0 到 10 億。</param>
    /// <returns>亮燈數，等於 n 的平方根向下取整。</returns>
    public int BulbSwitch(int n)
    {
        // 因數通常成對出現，只有平方數的平方根會落單，使切換次數為奇數。
        return (int)Math.Sqrt(n);
    }

    /// <summary>
    /// 逐輪切換編號為輪次倍數的燈泡，統計最後的亮燈數。
    /// </summary>
    /// <param name="n">燈泡數與輪數，範圍為 0 到 10 億。模擬需線性空間，適合小型案例。</param>
    /// <returns>完成所有輪次後仍亮著的燈泡數。</returns>
    public int BulbSwitchSimulation(int n)
    {
        // 保留索引 0，讓陣列索引直接對應從 1 開始的燈泡編號。
        var bulbs = new bool[n + 1];
        for (int round = 1; round <= n; round++)
        {
            // 以輪次為步長，直接走訪本輪要切換的倍數。
            for (int bulb = round; bulb <= n; bulb += round)
            {
                bulbs[bulb] = !bulbs[bulb];
            }
        }

        int count = 0;
        for (int i = 1; i <= n; i++)
        {
            if (bulbs[i] == true)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>
    /// Enumerate positive perfect squares up to n.
    /// 逐一列舉不超過 n 的正完全平方數，每個平方數對應一顆亮燈。
    /// </summary>
    /// <param name="n">燈泡數與輪數，範圍為 0 到 10 億。</param>
    /// <returns>最後亮著的燈泡數。</returns>
    public int BulbSwitchEnumerateSquares(int n)
    {
        int count = 0;
        for (int i = 1; (long)i * i <= n; i++)
        {
            count++;
        }

        return count;
    }

    /// <summary>
    /// Find the largest integer whose square does not exceed n using binary search.
    /// 用二分搜尋找出平方不超過 n 的最大非負整數。
    /// </summary>
    /// <param name="n">燈泡數與輪數，範圍為 0 到 10 億。</param>
    /// <returns>最後亮著的燈泡數。</returns>
    public int BulbSwitchBinarySearch(int n)
    {
        int left = 1;
        int right = n;
        int result = 0;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;
            // 先轉為 long 再相乘，避免平方超出 int 範圍。
            if ((long)mid * mid <= n)
            {
                // 記住目前可行的答案，再往右找更大的底數。
                result = mid;
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        return result;
    }
}