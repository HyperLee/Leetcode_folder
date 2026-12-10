namespace leetcode_2295;

class Program
{
    /// <summary>
    /// 2295. Replace Elements in an Array
    /// https://leetcode.com/problems/replace-elements-in-an-array/description/
    /// You are given a 0-indexed array nums that consists of ndistinct positive integers. 
    /// Apply m operations to this array, where in the ith operation you replace the number operations[i][0] with operations[i][1].
    /// It is guaranteed that in the ith operation:
    /// 
    /// operations[i][0]exists in nums.
    /// operations[i][1] does not exist in nums.
    /// 
    /// Return <i>the array obtained after applying all the operations</i>.
    ///
    /// 2295. 替換陣列中的元素（繁體中文）
    /// https://leetcode.cn/problems/replace-elements-in-an-array/description/
    /// 給定一個從索引 0 開始的陣列 nums，其中包含 n 個互不相同的正整數。依序對陣列執行 m 次操作。在第 i 次操作中，將數值 operations[i][0] 替換為 operations[i][1]。
    /// 每次操作開始前，保證符合以下條件。
    /// 
    /// operations[i][0] 存在於當下的 nums 中。
    /// operations[i][1] 不存在於當下的 nums 中。
    /// 
    /// 回傳執行完所有操作後的陣列。
    /// </summary>
    /// <param name="args"></param>
    /// <remarks>
    /// 主控台進入點，無須命令列引數。以符合題目條件的內建案例驗證兩種解法，並列出每次比對的結果。
    /// </remarks>
    /// <returns>所有比對通過時回傳 0，任一比對失敗時回傳 1。</returns>
    static int Main(string[] args)
    {
        (string Name, int[] Nums, int[][] Operations, int[] Expected)[] cases =
        [
            ("official-1", [1, 2, 4, 6], [[1, 3], [4, 7], [6, 1]], [3, 2, 7, 1]),
            ("official-2", [1, 2], [[1, 3], [2, 1], [3, 2]], [2, 1]),
            ("repeated-old-value", [1, 2], [[1, 3], [2, 1], [1, 4]], [3, 4]),
            ("back-to-original", [5], [[5, 8], [8, 5]], [5])
        ];

        Program program = new Program();
        (string Name, Func<int[], int[][], int[]> Run)[] solutions =
        [
            (nameof(ArrayChange), program.ArrayChange),
            (nameof(ArrayChange2), program.ArrayChange2)
        ];

        int passed = 0;
        foreach ((string caseName, int[] nums, int[][] operations, int[] expected) in cases)
        {
            foreach ((string solutionName, Func<int[], int[][], int[]> run) in solutions)
            {
                // 兩種解法都會原地更新陣列，所以每次都從同一份初始資料的副本開始。
                int[] actual = run((int[])nums.Clone(), operations);
                string actualValues = string.Join(", ", actual);
                if (actual.SequenceEqual(expected))
                {
                    passed++;
                    Console.WriteLine($"PASS {solutionName} / {caseName}: [{actualValues}]");
                }
                else
                {
                    Console.WriteLine($"FAIL {solutionName} / {caseName}: [{actualValues}], expected [{string.Join(", ", expected)}]");
                }
            }
        }

        int total = cases.Length * solutions.Length;
        Console.WriteLine($"{passed}/{total} checks passed.");
        return passed == total ? 0 : 1;
    }

    /// <summary>
    /// 依輸入順序執行替換，使用字典記錄當前值的索引，以便直接更新原陣列並回傳結果。
    /// </summary>
    /// <param name="nums">初始包含互不相同的正整數的陣列。</param>
    /// <param name="operations">依序執行的 [舊值, 新值]。每次操作前，舊值存在於當下的陣列中，新值則不在其中。</param>
    /// <returns>執行所有替換後的原陣列，保留原本的索引順序。</returns>
    public int[] ArrayChange(int[] nums, int[][] operations)
    {
        int n = nums.Length;
        Dictionary<int, int> map = new Dictionary<int, int>();
        for (int i = 0; i < n; i++)
        {
            map[nums[i]] = i;
        }

        foreach (int[] op in operations)
        {
            int oldValue = op[0];
            int newValue = op[1];
            int index = map[oldValue];
            nums[index] = newValue;

            // 舊值已離開陣列，由新值接手同一個索引，供後續操作查找。
            map.Remove(oldValue);
            map[newValue] = index;
        }
        return nums;
    }

    /// <summary>
    /// 從最後一筆操作往前推算每個值經過後續替換後的最終值，再一次掃描原陣列完成更新。
    /// </summary>
    /// <param name="nums">初始包含互不相同的正整數的陣列。</param>
    /// <param name="operations">依序執行的 [舊值, 新值]。每次操作前，舊值存在於當下的陣列中，新值則不在其中。</param>
    /// <returns>原地填入所有最終值的原陣列，保留原本的索引順序。</returns>
    public int[] ArrayChange2(int[] nums, int[][] operations)
    {
        Dictionary<int, int> trans = new Dictionary<int, int>();
        int m = operations.Length;

        for (int i = m - 1; i >= 0; i--)
        {
            int x = operations[i][0];
            int y = operations[i][1];

            // 接上 y 經過後續操作的最終值。逆序走到更早的操作時，覆寫 x 的既有結果。
            if (trans.ContainsKey(y))
            {
                trans[x] = trans[y];
            }
            else
            {
                trans[x] = y;
            }
        }

        // 字典已算出完整替換結果，每個初始值只套用一層對應。
        for (int i = 0; i < nums.Length; i++)
        {
            if (trans.ContainsKey(nums[i]))
            {
                nums[i] = trans[nums[i]];
            }
        }
        return nums;
    }
}