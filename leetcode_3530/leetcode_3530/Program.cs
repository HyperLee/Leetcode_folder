namespace leetcode_3530;

class Program
{
    /// <summary>
    /// 3530. Maximum Profit from Valid Topological Order in DAG
    /// https://leetcode.com/problems/maximum-profit-from-valid-topological-order-in-dag/description/
    /// 
    /// You are given a Directed Acyclic Graph (DAG) with n nodes labeled from 0 to n - 1,
    /// represented by a 2D array edges, where edges[i] = [ui, vi] indicates a directed edge
    /// from node ui to vi. Each node has an associated score given in an array score,
    /// where score[i] represents the score of node i.
    /// 
    /// You must process the nodes in a valid topological order.
    /// Each node is assigned a 1-based position in the processing order.
    /// The profit is calculated by summing up the product of each node's score and its position in the ordering.
    /// Return the maximum possible profit achievable with an optimal topological order.
    /// 
    /// A topological order of a DAG is a linear ordering of its nodes such that for every directed edge u → v,
    /// node u comes before v in the ordering.
    /// 
    ///
    /// 3530. 有向無環圖中合法拓撲排序的最大利潤
    /// https://leetcode.cn/problems/maximum-profit-from-valid-topological-order-in-dag/description/
    /// 
    /// 給定一張有 n 個節點的有向無環圖（DAG），節點編號從 0 到 n - 1。
    /// 此圖以二維陣列 edges 表示，其中 edges[i] = [ui, vi] 代表一條從節點 ui 指向節點 vi 的有向邊。
    /// 每個節點都有一個對應的分數，陣列 score 中的 score[i] 代表節點 i 的分數。
    /// 
    /// 你必須依照合法的拓撲順序處理所有節點。每個節點在處理順序中的位置從 1 開始編號。
    /// 將每個節點的分數乘以它在處理順序中的位置，再將所有乘積相加，即為總利潤。
    /// 請回傳採用最佳拓撲順序所能獲得的最大利潤。
    /// 
    /// 有向無環圖的拓撲排序是將所有節點排成一個線性序列，
    /// 使得對於每一條有向邊 u → v，節點 u 都排在節點 v 之前。
    /// 
    /// </summary>
    /// <param name="args"></param>
    /// <remarks>執行內建案例，比對三種解法與預期收益。忽略命令列參數，若有失敗則結束碼為 1。</remarks>
    static void Main(string[] args)
    {
        (string Name, int[][] Edges, int[] Score, int Expected)[] cases =
        [
            ("Example1_Returns8", [[0, 1]], [2, 3], 8),
            ("Example2_Returns25", [[0, 1], [0, 2]], [1, 6, 3], 25),
            ("SingleNode_Returns7", [], [7], 7),
            ("IndependentNodes_Returns14", [], [3, 1, 2], 14),
            ("ForcedChain_Returns17", [[0, 1], [1, 2]], [8, 3, 1], 17),
            ("MultiplePrerequisites_Returns26", [[0, 2], [1, 2]], [9, 5, 1], 26)
        ];

        var solver = new Program();
        int passed = 0;
        foreach (var (name, edges, score, expected) in cases)
        {
            int n = score.Length;
            int brute = solver.MaxProfitBruteForce(n, edges, score);
            int memo = solver.MaxProfitMemoization(n, edges, score);
            int dp = solver.MaxProfit(n, edges, score);
            bool success = brute == expected && memo == expected && dp == expected;
            Console.WriteLine($"{(success ? "PASS" : "FAIL")} {name} expected={expected} brute={brute} memo={memo} dp={dp}");
            if (success)
            {
                passed++;
            }
        }

        Console.WriteLine($"{passed}/{cases.Length} cases passed");
        Environment.ExitCode = passed == cases.Length ? 0 : 1;
    }

    /// <summary>
    /// 【解法一】暴力搜尋（DFS）
    /// 深度優先列舉小型 DAG 的所有合法拓撲順序，回傳最大總收益。
    /// </summary>
    /// <param name="n">節點數，介於 1 和 22。無相依時會列舉 n! 種順序。</param>
    /// <param name="edges">每條邊 [u, v] 表示 u 必須先於 v 完成。</param>
    /// <param name="score">按節點編號排列的 n 個正整數分數。</param>
    /// <returns>各節點分數乘以其處理位置（從 1 起算）後，加總可得的最大值。</returns>
    public int MaxProfitBruteForce(int n, int[][] edges, int[] score)
    {
        return Search(0, BuildPrerequisites(n, edges), score, null);
    }

    /// <summary>
    /// 【解法二】記憶化搜尋（DFS + Memoization）
    /// 對 DAG 進行深度優先搜尋，按已完成的節點集合快取最佳剩餘收益，回傳最大總收益。
    /// </summary>
    /// <param name="n">節點數，介於 1 和 22。</param>
    /// <param name="edges">每條邊 [u, v] 表示 u 必須先於 v 完成。</param>
    /// <param name="score">按節點編號排列的 n 個正整數分數。</param>
    /// <returns>從空集合開始可取得的最大總收益。</returns>
    public int MaxProfitMemoization(int n, int[][] edges, int[] score)
    {
        int[] memo = new int[1 << n];
        Array.Fill(memo, -1);
        return Search(0, BuildPrerequisites(n, edges), score, memo);
    }

    /// <summary>
    /// 【解法一、二共用】遞迴搜尋（解法一傳入 null，解法二傳入快取陣列）
    /// 從合法的完成集合嘗試每個可選節點，回傳尚未處理的節點能貢獻的最大收益。
    /// </summary>
    /// <param name="mask">第 v 位為 1 表示節點 v 已完成。</param>
    /// <param name="pre">各節點的直接前置節點遮罩。</param>
    /// <param name="score">各節點的正整數分數。</param>
    /// <param name="memo">以 -1 表示尚未計算的快取，傳入 null 時完整列舉。</param>
    /// <returns>最佳剩餘收益，所有節點都完成時為 0。</returns>
    private static int Search(int mask, int[] pre, int[] score, int[]? memo)
    {
        if (mask == (1 << score.Length) - 1)
        {
            return 0;
        }

        // 先前的收益由呼叫端累加。同一集合的下一個位置與可選節點完全相同。
        if (memo != null && memo[mask] != -1)
        {
            return memo[mask];
        }

        int position = System.Numerics.BitOperations.PopCount((uint)mask) + 1;
        int best = 0;
        for (int v = 0; v < score.Length; v++)
        {
            int bit = 1 << v;
            if ((mask & bit) != 0 || (mask & pre[v]) != pre[v])
            {
                continue;
            }

            // 新遮罩以值傳遞，返回後下一個分支仍從原集合出發。
            int remaining = Search(mask | bit, pre, score, memo);
            best = Math.Max(best, position * score[v] + remaining);
        }

        if (memo != null)
        {
            memo[mask] = best;
        }
        return best;
    }

    /// <summary>
    /// 【解法三】狀態壓縮動態規劃（Bitmask DP）
    /// 從空集合開始，依序求出 DAG 各合法完成集合的最大累計收益。
    /// </summary>
    /// <param name="n">節點數，介於 1 和 22。</param>
    /// <param name="edges">每條邊 [u, v] 表示 u 必須先於 v 完成。</param>
    /// <param name="score">按節點編號排列的 n 個正整數分數。</param>
    /// <returns>完成全部節點時的最大總收益。</returns>
    public int MaxProfit(int n, int[][] edges, int[] score)
    {
        int[] pre = BuildPrerequisites(n, edges);
        int[] f = new int[1 << n];
        // 分數皆為正，因此 -1 可以區分不可達集合與收益為 0 的空集合。
        Array.Fill(f, -1);
        f[0] = 0;
        for (int s = 0; s < f.Length; ++s)
        {
            if (f[s] == -1)
            {
                continue;
            }

            int pos = System.Numerics.BitOperations.PopCount((uint)s) + 1;
            for (int v = 0; v < n; ++v)
            {
                // 節點不可重複選取，且所有前置位元都必須已包含在 s 中。
                if (((s >> v) & 1) == 1 || (s & pre[v]) != pre[v])
                {
                    continue;
                }

                // 新增一個位元後 t 必大於 s，輪到 t 時所有來源都已更新完畢。
                int t = s | (1 << v);
                f[t] = Math.Max(f[t], f[s] + pos * score[v]);
            }
        }
        return f[(1 << n) - 1];
    }

    /// <summary>
    /// 【解法一、二、三共用】建立前置節點遮罩
    /// 將 DAG 的邊按終點合併，產生可一次檢查所有直接前置節點的位元遮罩。
    /// </summary>
    /// <param name="n">節點數，介於 1 和 22。</param>
    /// <param name="edges">以從 0 開始的節點編號表示的有向邊 [u, v]。</param>
    /// <returns>第 v 個遮罩的第 u 位為 1，代表存在邊 u → v。</returns>
    private static int[] BuildPrerequisites(int n, int[][] edges)
    {
        // 建立前置節點陣列
        // pre[i] 的每個 bit 代表節點 i 所依賴的直接前置節點
        int[] pre = new int[n];

        // 走訪所有有向邊
        foreach (var edge in edges)
        {
            // edge[0]：起點，必須先完成的節點
            // edge[1]：終點，需要等待前置節點完成的節點

            // 1 << edge[0]：將起點轉換成對應的位元遮罩
            // |=：保留既有的前置節點，並加入新的前置節點
            pre[edge[1]] |= 1 << edge[0];
        }

        // 回傳每個節點的前置節點集合
        return pre;
    }
}