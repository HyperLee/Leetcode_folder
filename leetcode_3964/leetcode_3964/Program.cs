namespace leetcode_3964;

class Program
{
    /// <summary>
    /// 3964. Minimum Lights to Illuminate a Road
    /// https://leetcode.com/problems/minimum-lights-to-illuminate-a-road/description/
    ///
    /// English
    /// You are given an integer array lights of length n, representing positions 0 through n - 1 on a road.
    /// For each position i:
    /// 
    /// If lights[i] = v, where v > 0, there is a working bulb at position i that illuminates every position
    /// from max(0, i - v) to min(n - 1, i + v), inclusive.
    /// 
    /// If lights[i] = 0, there is no working bulb at position i.
    /// A position is visible if it is illuminated by at least one working bulb.
    /// 
    /// You may install additional bulbs at any positions. Each additional bulb installed at position j
    /// illuminates positions from max(0, j - 1) to min(n - 1, j + 1), inclusive.
    /// 
    /// Return the minimum number of additional bulbs required to make every position on the road visible.
    ///
    /// 繁體中文
    /// 給定一個長度為 n 的整數陣列 lights，代表道路上編號從 0 到 n - 1 的各個位置。
    /// 對於每個位置 i：
    /// 
    /// 若 lights[i] = v 且 v > 0，則位置 i 有一顆能正常運作的燈泡，
    /// 可照亮從 max(0, i - v) 到 min(n - 1, i + v) 的所有位置（包含兩端）。
    /// 
    /// 若 lights[i] = 0，則位置 i 沒有能正常運作的燈泡。
    /// 只要一個位置被至少一顆正常運作的燈泡照亮，該位置就視為可見。
    /// 
    /// 你可以在任意位置加裝燈泡。每顆加裝在位置 j 的燈泡都能照亮
    /// 從 max(0, j - 1) 到 min(n - 1, j + 1) 的所有位置（包含兩端）。
    /// 
    /// 請回傳使道路上所有位置都可見所需加裝的最少燈泡數量。
    /// </summary>
    /// <param name="args"></param>
    /// <remarks>
    /// 執行兩種解法的共用案例，逐一比對預期值。若有錯誤，程序結束碼為 1。
    /// </remarks>
    static void Main(string[] args)
    {
        (string Name, int[] Lights, int Expected)[] cases =
        [
            ("官方範例一", [0, 0, 0, 0], 2),
            ("官方範例二", [0, 0, 0, 2, 0], 1),
            ("單格無燈", [0], 1),
            ("單格有燈", [1], 0),
            ("重疊照明", [0, 2, 0, 2, 0], 0),
            ("兩端各暗一格", [0, 0, 1, 0, 0], 2),
            ("尾端暗三格", [1, 0, 0, 0, 0], 1),
            ("中間暗兩格", [1, 0, 0, 0, 0, 1], 1),
            ("右端大半徑", [0, 0, 0, 4], 0),
            ("最長全暗道路", new int[100_000], 33_334)
        ];

        var solver = new Program();
        int passed = 0;
        foreach (var (name, lights, expected) in cases)
        {
            int first = solver.MinLights(lights);
            int second = solver.MinLightsTwoPass(lights);
            if (first == expected) passed++;
            if (second == expected) passed++;

            string status = first == expected && second == expected ? "通過" : "失敗";
            Console.WriteLine($"[{status}] {name}｜預期 {expected}，差分 {first}，雙向掃描 {second}");
        }

        int total = cases.Length * 2;
        Console.WriteLine($"共 {cases.Length} 組案例，通過 {passed}/{total} 項檢查。");
        Environment.ExitCode = passed == total ? 0 : 1;
    }

    /// <summary>
    /// 對長度為 n、各半徑介於 0 與 n 的道路，以差分陣列和前綴和找出連續暗區，
    /// 將各段長度除以 3 後向上取整並加總，回傳最少新增燈數。
    /// </summary>
    /// <param name="lights">1 至 100,000 個位置的原有燈半徑，0 表示此處無燈。</param>
    /// <returns>讓全路可見所需的最少新增燈數，全路已亮時為 0。</returns>
    public int MinLights(int[] lights)
    {
        int n = lights.Length;
        int[] diff = new int[n + 1];

        for (int i = 0; i < n; i++)
        {
            int v = lights[i];
            if (v > 0)
            {
                // 照明包含右端點，因此要到下一格才扣除這盞燈。
                diff[Math.Max(0, i - v)]++;
                diff[Math.Min(n, i + v + 1)]--;
            }
        }

        // 保留原有區間在 n 的扣除量，再加一個虛擬亮點以結算尾端暗區。
        diff[n] += 1;

        int coverage = 0;
        int len = 0;
        int result = 0;
        for (int i = 0; i <= n; i++)
        {
            coverage += diff[i];
            if (coverage > 0)
            {
                // 每盞最多補三格，剩下一格或兩格都需要再加一盞。
                result += (len + 2) / 3;
                len = 0;
            }
            else
            {
                len++;
            }
        }
        return result;
    }

    /// <summary>
    /// 對長度為 n、各半徑介於 0 與 n 的道路，從兩側掃描標記原有照明，
    /// 再從最左暗格開始盡量向右補燈，回傳最少新增燈數。
    /// </summary>
    /// <param name="lights">1 至 100,000 個位置的原有燈半徑，0 表示此處無燈。</param>
    /// <returns>讓全路可見所需的最少新增燈數，全路已亮時為 0。</returns>
    public int MinLightsTwoPass(int[] lights)
    {
        int n = lights.Length;
        bool[] visible = new bool[n];

        // 保留所有已掃過的燈能到達的最遠邊界，避免近處的小燈縮短覆蓋範圍。
        int rightmost = -1;
        for (int i = 0; i < n; i++)
        {
            if (lights[i] > 0)
            {
                rightmost = Math.Max(rightmost, i + lights[i]);
            }
            visible[i] = i <= rightmost;
        }

        int leftmost = n;
        for (int i = n - 1; i >= 0; i--)
        {
            if (lights[i] > 0)
            {
                leftmost = Math.Min(leftmost, i - lights[i]);
            }
            // 保留左側燈已照亮的位置，再合併右側燈的照明。
            visible[i] |= i >= leftmost;
        }

        int result = 0;
        int pos = 0;
        while (pos < n)
        {
            if (visible[pos])
            {
                pos++;
                continue;
            }

            // 在右鄰裝燈可照到 pos 至 pos + 2。若只剩最後一格，就裝在該格。
            result++;
            pos += 3;
        }
        return result;
    }
}
