namespace leetcode_3738;

class Program
{
    /// <summary>
    /// 3738. Longest Non-Decreasing Subarray After Replacing at Most One Element
    /// https://leetcode.com/problems/longest-non-decreasing-subarray-after-replacing-at-most-one-element/description/
    /// 
    /// You are given an integer array nums.
    ///
    /// You are allowed to replace at most one element in the array with any other integer value of your choice.
    ///
    /// Return the length of the longest non-decreasing subarray that can be obtained after performing at most one replacement.
    ///
    /// An array is said to be non-decreasing if each element is greater than or equal to its previous one (if it exists).
    /// 
    /// 
    /// 3738. 替換至多一個元素後最長非遞減子陣列
    /// https://leetcode.cn/problems/longest-non-decreasing-subarray-after-replacing-at-most-one-element/description/
    ///
    /// 給定一個整數陣列 nums。
    ///
    /// 你最多可以將陣列中的一個元素替換成任意整數值。
    ///
    /// 請回傳至多進行一次替換後所能取得的最長非遞減子陣列長度。
    ///
    /// 若陣列中的每個元素都大於或等於前一個元素（若存在前一個元素），則稱該陣列為非遞減陣列。
    /// 
    /// </summary>
    /// <summary>
    /// 執行固定案例並比較三種解法的結果與預期答案，將逐筆結果及總通過數輸出至主控台。
    /// 本程式不讀取命令列參數；測試資料直接定義於此進入點。
    /// </summary>
    /// <param name="args">未使用的命令列參數。</param>
    static void Main(string[] args)
    {
        var solution = new Program();
        var testCases = new (string Name, int[] Numbers, int Expected)[]
        {
            ("官方範例一", new[] { 1, 2, 3, 1, 2 }, 4),
            ("官方範例二", new[] { 2, 2, 2, 2, 2 }, 5),
            ("橋接兩個非遞減段", new[] { 1, 4, 2, 3 }, 4),
            ("單一元素", new[] { 7 }, 1),
            ("嚴格遞減", new[] { 5, 4, 3 }, 2),
            ("元素值域邊界", new[] { -1_000_000_000, 1_000_000_000, -1_000_000_000 }, 3)
        };
        var methods = new (string Name, Func<int[], int> Solve)[]
        {
            ("分段枚舉", solution.LongestSubarray),
            ("前後綴分解", solution.LongestSubarray2),
            ("狀態機 DP", solution.LongestSubarray3)
        };

        int passedCases = 0;
        foreach (var testCase in testCases)
        {
            int[] results = methods
                .Select(method => method.Solve((int[])testCase.Numbers.Clone()))
                .ToArray();
            bool passed = results.All(result => result == testCase.Expected);
            string actualResults = string.Join("；", methods
                .Select((method, index) => $"{method.Name}：{results[index]}"));

            Console.WriteLine($"案例：{testCase.Name}");
            Console.WriteLine($"輸入：[{string.Join(", ", testCase.Numbers)}]");
            Console.WriteLine($"預期：{testCase.Expected}；{actualResults}；{(passed ? "通過" : "失敗")}");
            Console.WriteLine();

            if (passed)
            {
                passedCases++;
            }
        }

        Console.WriteLine($"測試結果：{passedCases}/{testCases.Length} 筆通過（每筆驗證三種解法）。");
        if (passedCases != testCases.Length)
        {
            Environment.ExitCode = 1;
        }
    }

    /// <summary>
    /// 使用分段枚舉找出替換至多一個元素後的最長非遞減子陣列。
    /// 掃描原陣列中的非遞減段，評估單段延伸及修補相鄰段落下降點後的合併長度。
    /// 輸入須為非 null 陣列，長度介於 1 至 10^5，且元素介於 -10^9 至 10^9；回傳可取得的最長長度。
    /// </summary>
    /// <param name="nums">符合題目限制的非 null 整數陣列。</param>
    /// <returns>替換至多一個元素後的最長非遞減子陣列長度。</returns>
    public int LongestSubarray(int[] nums)
    {
        int n = nums.Length;
        int res = 1;
        int pre = 0;
        int l = 0;

        while(l < n)
        {
            int r = l;
            while(r + 1 < n && nums[r] <= nums[r + 1])
            {
                r++;
            }

            // 每個原始非遞減段都可透過替換相鄰的一個元素，最多再延伸一格。
            int length = r - l + 1;
            res = Math.Max(res, Math.Min(n, length + 1));

            // 若下降點附近可由單次替換修補，就能把前後兩段的長度合併計算。
            if(l > 0 && (pre == 1 || length == 1 || nums[l - 2] <= nums[l] || nums[l - 1] <= nums[l + 1]))
            {
                res = Math.Max(res, pre + length);
            }

            pre = length;
            l = r + 1;
        }
        return res;
    }

    /// <summary>
    /// 方法二：前後綴分解
    /// 計算各位置開始的非遞減後綴長度，並在左側掃描時維護前綴長度，評估替換一個位置後能否銜接兩側。
    /// 輸入須為非 null 陣列，長度介於 1 至 10^5，且元素介於 -10^9 至 10^9；回傳可取得的最長長度。
    /// </summary>
    /// <param name="nums">符合題目限制的非 null 整數陣列。</param>
    /// <returns>替換至多一個元素後的最長非遞減子陣列長度。</returns>
    public int LongestSubarray2(int[] nums)
    {
        int n = nums.Length;
        if (n == 1)
        {
            return 1;
        }

        int[] suffixLengths = new int[n];
        suffixLengths[n - 1] = 1;
        int answer = 2;

        // 由右向左記錄從 i 開始的非遞減後綴；i=0 不需作為右側片段查詢。
        for (int i = n - 2; i > 0; i--)
        {
            if (nums[i] <= nums[i + 1])
            {
                suffixLengths[i] = suffixLengths[i + 1] + 1;
                answer = Math.Max(answer, suffixLengths[i] + 1);
            }
            else
            {
                suffixLengths[i] = 1;
            }
        }

        int prefixLength = 1;
        for (int i = 1; i < n - 1; i++)
        {
            // 若 nums[i-1] <= nums[i+1]，可將 nums[i] 換成介於兩者之間的值以接合前後段。
            if (nums[i - 1] <= nums[i + 1])
            {
                answer = Math.Max(answer, prefixLength + 1 + suffixLengths[i + 1]);
            }

            if (nums[i - 1] <= nums[i])
            {
                prefixLength++;
                answer = Math.Max(answer, prefixLength + 1);
            }
            else
            {
                prefixLength = 1;
            }
        }

        return answer;
    }

    /// <summary>
    /// 方法三：狀態機 DP
    /// 分別記錄不使用替換，以及至多使用一次替換時，以目前元素結尾的最長非遞減子陣列長度。
    /// 輸入須為非 null 陣列，長度介於 1 至 10^5，且元素介於 -10^9 至 10^9；回傳可取得的最長長度。
    /// </summary>
    /// <param name="nums">符合題目限制的非 null 整數陣列。</param>
    /// <returns>替換至多一個元素後的最長非遞減子陣列長度。</returns>
    public int LongestSubarray3(int[] nums)
    {
        int n = nums.Length;
        int[,] lengths = new int[n, 2];

        // 第二維 0 表示未替換，1 表示至多替換一次。
        lengths[0, 0] = lengths[0, 1] = 1;

        int answer = 1;
        for (int i = 1; i < n; i++)
        {
            if (nums[i - 1] <= nums[i])
            {
                lengths[i, 0] = lengths[i - 1, 0] + 1;
                lengths[i, 1] = lengths[i - 1, 1] + 1;
            }
            else
            {
                lengths[i, 0] = 1;
            }

            // 若跨過 i-1 後仍符合邊界順序，可替換 nums[i-1] 接合兩側 DP 區段。
            if (i >= 2 && nums[i - 2] <= nums[i])
            {
                lengths[i, 1] = Math.Max(lengths[i, 1], lengths[i - 2, 0] + 2);
            }
            else
            {
                lengths[i, 1] = Math.Max(lengths[i, 1], 2);
            }

            // 也考慮把目前元素替換後接在未修改的前一段末端。
            answer = Math.Max(answer, Math.Max(lengths[i - 1, 0] + 1, lengths[i, 1]));
        }

        return answer;
    }
}
