namespace leetcode_1201;

class Program
{
    /// <summary>
    /// 1201. Ugly Number III
    /// https://leetcode.com/problems/ugly-number-iii/description/
    /// 1201. 丑数 III
    /// https://leetcode.cn/problems/ugly-number-iii/description/
    /// An ugly number is a positive integer that is divisible by a, b, or c.
    /// Given four integers n, a, b, and c, return the nth ugly number.
    /// 醜數是指能被 a、b 或 c 其中至少一個整除的正整數。
    /// 給定四個整數 n、a、b 和 c，回傳第 n 個醜數。
    /// </summary>
    /// <param name="args">命令列引數。內建案例不使用這些引數。</param>
    /// <remarks>
    /// 執行固定的輸入案例，將解法的回傳值與預期值比對，並印出每筆結果與通過總數。
    /// 任一案例失敗時，程序以結束碼 1 回報。
    /// </remarks>
    static void Main(string[] args)
    {
        (string Name, int N, int A, int B, int C, int Expected)[] testCases =
        [
            ("題目範例 1", 3, 2, 3, 5, 4),
            ("題目範例 2", 4, 2, 3, 4, 6),
            ("題目範例 3", 5, 2, 11, 13, 10),
            ("第一個醜數", 1, 7, 5, 11, 5),
            ("三重交集只算一次", 8, 2, 3, 4, 12),
            ("三個除數相同", 4, 7, 7, 7, 28),
            ("順位及答案達上限", 1_000_000_000, 2, 2, 2, 2_000_000_000),
            ("最小公倍數超出 int", 2, 999_999_999, 1_000_000_000, 1, 2),
            ("最小公倍數溢位防護", 3, 65_536, 65_537, 65_538, 65_538)
        ];

        Program solution = new Program();
        int passedCount = 0;

        foreach ((string name, int n, int a, int b, int c, int expected) in testCases)
        {
            int actual = solution.NthUglyNumber(n, a, b, c);
            bool passed = actual == expected;

            if (passed)
            {
                passedCount++;
            }

            string status = passed ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}，預期 {expected}，實際 {actual}");
        }

        Console.WriteLine($"測試結果 {passedCount}/{testCases.Length} 通過");
        Environment.ExitCode = passedCount == testCases.Length ? 0 : 1;
    }

    /// <summary>
    /// 使用容斥原理，計算從 1 到指定上界有多少個不同的醜數。
    /// 上界可為 0，除數及其交集的最小公倍數須為正整數。
    /// </summary>
    /// <param name="x">包含在計數範圍內的非負上界。</param>
    /// <param name="a">第一個正整數除數。</param>
    /// <param name="b">第二個正整數除數。</param>
    /// <param name="c">第三個正整數除數。</param>
    /// <param name="lab"><paramref name="a"/> 與 <paramref name="b"/> 的最小公倍數。</param>
    /// <param name="lac"><paramref name="a"/> 與 <paramref name="c"/> 的最小公倍數。</param>
    /// <param name="lbc"><paramref name="b"/> 與 <paramref name="c"/> 的最小公倍數。</param>
    /// <param name="labc">三個除數的最小公倍數。</param>
    /// <returns>範圍內能被至少一個除數整除的正整數個數。</returns>
    private long CountUgly(long x, long a, long b, long c, long lab, long lac, long lbc, long labc)
    {
        // 加總各組倍數並扣掉兩兩交集後，三組共有的倍數被扣了三次，需加回一次。
        return x / a + x / b + x / c - x / lab - x / lac - x / lbc + x / labc;
    }

    /// <summary>
    /// 以兩個正整數的乘積除以最大公因數，求出兩數的最小公倍數。
    /// </summary>
    /// <param name="x">第一個正整數。</param>
    /// <param name="y">第二個正整數，且兩數的最小公倍數須可由 <see cref="long"/> 表示。</param>
    /// <returns>同時是兩數倍數的最小正整數。</returns>
    private long LCM(long x, long y)
    {
        // 先除掉公因數，避免先算 x * y 時產生過大的中間值。
        return (x / GCD(x, y)) * y;
    }

    /// <summary>
    /// 使用歐幾里得演算法反覆取餘數，求兩個非負整數的最大公因數。
    /// 輸入至少有一個數須大於 0。
    /// </summary>
    /// <param name="x">第一個非負整數。</param>
    /// <param name="y">第二個非負整數。</param>
    /// <returns>餘數降為 0 時，回傳最後一個非零值，也就是最大公因數。</returns>
    private long GCD(long x, long y)
    {
        while (y != 0)
        {
            long temp = y;
            y = x % y;
            x = temp;
        }

        return x;
    }

    /// <summary>
    /// 以容斥原理計算醜數的累計數量，再用二分搜尋找出第 <paramref name="n"/> 個醜數。
    /// 順位與除數須符合題目限制，且答案介於 1 與 2,000,000,000 之間。
    /// </summary>
    /// <param name="n">從 1 起算的順位，最大為 10 億。</param>
    /// <param name="a">第一個正整數除數，最大為 10 億。</param>
    /// <param name="b">第二個正整數除數，最大為 10 億。</param>
    /// <param name="c">第三個正整數除數，最大為 10 億。三個除數的乘積最多為 10^18。</param>
    /// <returns>由小到大排列後，第 <paramref name="n"/> 個醜數的值。</returns>
    public int NthUglyNumber(int n, int a, int b, int c)
    {
        // 交集的最小公倍數與搜尋位置無關，先算一次，讓每次計數只做固定次數的運算。
        long lab = LCM(a, b);
        long lac = LCM(a, c);
        long lbc = LCM(b, c);
        long labc = LCM(lab, c);

        long left = 1;
        long right = 2_000_000_000L;
        while (left < right)
        {
            long mid = left + (right - left) / 2;
            if (CountUgly(mid, a, b, c, lab, lac, lbc, labc) >= n)
            {
                // mid 已達到目標數量，也可能就是第一個達標的位置，因此保留它。
                right = mid;
            }
            else
            {
                left = mid + 1;
            }
        }

        return (int)left;
    }
}
