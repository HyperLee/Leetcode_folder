namespace leetcode_2086;

class Program
{
    /// <summary>
    /// 2086. Minimum Number of Food Buckets to Feed the Hamsters
    /// https://leetcode.com/problems/minimum-number-of-food-buckets-to-feed-the-hamsters/description/
    ///
    /// You are given a 0-indexed string hamsters where hamsters[i] is either:
    ///
    /// 'H' indicating that there is a hamster at index i, or
    /// '.' indicating that index i is empty.
    ///
    /// You will add some number of food buckets at the empty indices in order to feed the hamsters.
    /// A hamster can be fed if there is at least one food bucket to its left or to its right.
    /// More formally, a hamster at index i can be fed if you place a food bucket at index i - 1 and/or at index i + 1.
    ///
    /// Return the minimum number of food buckets you should place at empty indices to feed all the hamsters or -1 if it is impossible to feed all of them.
    ///
    /// 繁體中文
    /// 給定一個索引從 0 開始的字串 hamsters，其中 hamsters[i] 為下列其中一種：
    ///
    /// 'H' 表示索引 i 的位置有一隻倉鼠。
    /// '.' 表示索引 i 的位置是空的。
    /// 你會在空位放置若干個食物桶，用來餵食倉鼠。
    /// 只要一隻倉鼠的左側或右側相鄰位置至少有一個食物桶，牠就能吃到食物。
    /// 具體來說，對於索引 i 的倉鼠，只要在索引 i - 1 或 i + 1 放置食物桶，或兩邊都放，牠就能吃到食物。
    ///
    /// 回傳為了餵食所有倉鼠，必須放在空位上的最少食物桶數量。如果無法餵食所有倉鼠，回傳 -1。
    ///
    /// </summary>
    /// <remarks>
    /// 執行固定的官方範例和邊界案例，比對兩種解法的實際桶數與預期值，
    /// 並列印每筆結果和通過筆數。
    /// </remarks>
    /// <returns>全部通過時回傳 0，有任一案例失敗時回傳 1。</returns>
    static int Main()
    {
        (string Hamsters, int Expected)[] cases =
        [
            ("H..H", 2),
            (".H.H.", 1),
            (".HHH.", -1),
            ("H", -1),
            (".", 0),
            ("HH", -1),
            ("H.", 1),
            (".H", 1),
            (".HH.", 2),
            ("H.H.H", 2),
            ("H.H.H.H", 2),
            ("HH.", -1),
            (".HH", -1),
            ("....", 0),
        ];

        Program solution = new();
        int passed = 0;
        foreach ((string hamsters, int expected) in cases)
        {
            int greedy = solution.MinimumBuckets(hamsters);
            int counting = solution.MinimumBucketsByCounting(hamsters);
            bool greedyMatches = greedy == expected;
            bool countingMatches = counting == expected;
            passed += greedyMatches ? 1 : 0;
            passed += countingMatches ? 1 : 0;

            string status = greedyMatches && countingMatches ? "PASS" : "FAIL";
            Console.WriteLine($"{status} {hamsters} | 預期 {expected} | 解法一 {greedy} | 解法二 {counting}");
        }

        int total = cases.Length * 2;
        Console.WriteLine($"通過 {passed}/{total} 次結果比對（{cases.Length} 筆案例）");
        return passed == total ? 0 : 1;
    }

    /// <summary>
    /// 由左往右掃描倉鼠，優先在右側空位放桶。若桶右側也有倉鼠，兩隻即可共用。
    /// 輸入為只含 <c>H</c> 和 <c>.</c> 的字串，結果為餵飽所有倉鼠的最少桶數，無解時為 -1。
    /// </summary>
    /// <param name="hamsters">長度介於 1 到 100,000 的字串，<c>H</c> 代表倉鼠，<c>.</c> 代表空位。</param>
    /// <returns>最少食物桶數，沒有倉鼠時回傳 0，無法餵飽所有倉鼠時回傳 -1。</returns>
    public int MinimumBuckets(string hamsters)
    {
        int n = hamsters.Length;
        int res = 0;
        for (int i = 0; i < n; i++)
        {
            if (hamsters[i] == 'H')
            {
                if (i + 1 < n && hamsters[i + 1] == '.')
                {
                    res++;
                    // i + 1 放桶後，i + 2 的倉鼠也能共用。加上迴圈的 i++，下一輪從 i + 3 開始。
                    i += 2;
                }
                else if (i - 1 >= 0 && hamsters[i - 1] == '.')
                {
                    // 右側無法放桶，改用左側空位。這個桶照顧不到右方尚未掃描的倉鼠。
                    res++;
                }
                else
                {
                    // 目前的倉鼠仍未被餵食，且左右相鄰位置都無法放桶。
                    return -1;
                }
            }
        }
        return res;
    }

    /// <summary>
    /// 確認每隻倉鼠都有可放桶的鄰位，再用倉鼠總數扣除不重疊的 H.H 配對數。
    /// </summary>
    /// <param name="hamsters">只含 <c>H</c> 和 <c>.</c> 的字串。</param>
    /// <returns>最少食物桶數，無法餵飽所有倉鼠時回傳 -1。</returns>
    public int MinimumBucketsByCounting(string hamsters)
    {
        int length = hamsters.Length;
        int buckets = 0;

        for (int i = 0; i < length; i++)
        {
            if (hamsters[i] != 'H')
            {
                continue;
            }

            bool leftBlocked = i == 0 || hamsters[i - 1] == 'H';
            bool rightBlocked = i == length - 1 || hamsters[i + 1] == 'H';
            if (leftBlocked && rightBlocked)
            {
                return -1;
            }

            buckets++;
        }

        for (int i = 0; i + 2 < length; i++)
        {
            if (hamsters[i] == 'H' && hamsters[i + 1] == '.' && hamsters[i + 2] == 'H')
            {
                buckets--;
                // 下一輪從 i + 3 開始，讓這一組的兩隻倉鼠只計入一次。
                i += 2;
            }
        }

        return buckets;
    }
}
