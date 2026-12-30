namespace leetcode_2053
{
    internal class Program
    {
        /// <summary>
        /// <para>
        /// 2053. Kth Distinct String in an Array
        /// https://leetcode.com/problems/kth-distinct-string-in-an-array/description/
        ///
        /// A distinct string appears exactly once in an array. Given string array arr and integer k, return the k-th distinct string in its original order. If fewer than k distinct strings exist, return "".
        ///
        /// Example 1:
        /// Input: arr = ["d","b","c","b","c","a"], k = 2
        /// Output: "a"
        /// Explanation: The distinct strings are "d" and "a". "d" is 1st and "a" is 2nd, so k == 2 returns "a".
        ///
        /// Example 2:
        /// Input: arr = ["aaa","aa","a"], k = 1
        /// Output: "aaa"
        /// Explanation: Every string is distinct, so the 1st string is returned.
        ///
        /// Example 3:
        /// Input: arr = ["a","b","a"], k = 3
        /// Output: ""
        /// Explanation: Only "b" is distinct. Fewer than 3 distinct strings exist, so return "".
        ///
        /// Constraints:
        /// - 1 <= k <= arr.length <= 1000
        /// - 1 <= arr[i].length <= 5
        /// - arr[i] consists of lowercase English letters.
        /// </para>
        /// <para>
        /// 2053. 陣列中第 K 個獨一無二的字串
        /// https://leetcode.cn/problems/kth-distinct-string-in-an-array/description/
        ///
        /// 獨一無二的字串是在陣列中恰好出現一次的字串。給定字串陣列 arr 與整數 k，依原始出現順序回傳第 k 個獨一無二的字串。若不足 k 個，回傳 ""。
        ///
        /// 範例 1：
        /// 輸入：arr = ["d","b","c","b","c","a"], k = 2
        /// 輸出："a"
        /// 說明：獨一無二的字串是 "d" 與 "a"；"d" 是第 1 個、"a" 是第 2 個，因此 k == 2 時回傳 "a"。
        ///
        /// 範例 2：
        /// 輸入：arr = ["aaa","aa","a"], k = 1
        /// 輸出："aaa"
        /// 說明：所有字串都獨一無二，因此回傳第 1 個字串。
        ///
        /// 範例 3：
        /// 輸入：arr = ["a","b","a"], k = 3
        /// 輸出：""
        /// 說明：只有 "b" 獨一無二；不足 3 個，因此回傳 ""。
        ///
        /// 限制條件：
        /// - 1 <= k <= arr.length <= 1000
        /// - 1 <= arr[i].length <= 5
        /// - arr[i] 僅由小寫英文字母組成。
        /// </para>
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            Func<string[], int, string>[] solutions =
            [
                KthDistinct,
                KthDistinctBruteForce,
                KthDistinctHashSet,
                KthDistinctIndex,
                KthDistinctLinkedList
            ];

            (string Name, string[] Arr, int K, string Expected)[] testCases =
            [
                ("官方範例一", ["d", "b", "c", "b", "c", "a"], 2, "a"),
                ("官方範例二：全部字串皆不重複", ["aaa", "aa", "a"], 1, "aaa"),
                ("官方範例三：不重複字串不足 k 個", ["a", "b", "a"], 3, string.Empty),
                ("邊界案例：陣列只有一個字串", ["only"], 1, "only"),
                ("全部重複", ["x", "x", "y", "y"], 1, string.Empty),
                ("維持原始順序", ["x", "y", "x", "z", "w", "z"], 2, "w"),
                ("同一字串出現三次", ["a", "a", "a", "b"], 1, "b"),
                ("最後才發現首項重複", ["a", "b", "c", "a"], 1, "b"),
                ("k 等於陣列長度", ["z", "a", "m"], 3, "m")
            ];

            int passedChecks = 0;
            int totalChecks = testCases.Length * solutions.Length;

            foreach (var testCase in testCases)
            {
                passedChecks += RunCase(testCase.Name, testCase.Arr, testCase.K, testCase.Expected, solutions);
            }

            Console.WriteLine($"Summary: {passedChecks}/{totalChecks} checks passed.");

            if (passedChecks != totalChecks)
            {
                Environment.ExitCode = 1;
            }
        }

        /// <summary>
        /// <para>解法一、字典計數</para>
        /// 使用字典統計每個字串的出現次數，再依原陣列順序尋找第 k 個只出現一次的字串。
        /// 輸入須符合題目條件：陣列非空、字串由小寫英文字母組成，且 k 介於 1 與陣列長度之間。
        /// 此方法不會修改輸入陣列；若不重複字串不足 k 個，則回傳空字串。
        /// <para>時間複雜度：平均 O(n)</para>
        /// <para>額外空間複雜度：O(m)</para>
        /// <para>n 為陣列長度，m 為不同字串的數量。</para>
        /// </summary>
        /// <param name="arr">依題目原始順序排列的字串陣列。</param>
        /// <param name="k">要取得的不重複字串順位，從 1 開始計算。</param>
        /// <returns>第 k 個只出現一次的字串；若不存在則為空字串。</returns>
        public static string KthDistinct(string[] arr, int k)
        {
            Dictionary<string, int> frequency = new Dictionary<string, int>();

            // 第一輪只負責建立完整頻率，避免尚未看完陣列就誤判字串為不重複。
            foreach (string value in arr)
            {
                if (frequency.TryGetValue(value, out int count))
                {
                    frequency[value] = count + 1;
                }
                else
                {
                    frequency[value] = 1;
                }
            }

            int distinctCount = 0;

            // 第二輪掃描原陣列，直接以輸入順序決定第 k 個不重複字串。
            foreach (string value in arr)
            {
                if (frequency[value] == 1)
                {
                    distinctCount++;

                    if (distinctCount == k)
                    {
                        return value;
                    }
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// <para>解法二、暴力逐項比對</para>
        /// 以暴力逐項比對計算每個候選字串的出現次數，並依原陣列順序尋找第 k 個不重複字串。
        /// 輸入須符合題目條件：陣列非空、字串由小寫英文字母組成，且 k 介於 1 與陣列長度之間。
        /// 此方法不使用額外集合且不修改輸入陣列；若不重複字串不足 k 個，則回傳空字串。
        /// <para>時間複雜度：最壞 O(n²)</para>
        /// <para>額外空間複雜度：O(1)</para>
        /// <para>n 為陣列長度。</para>
        /// </summary>
        /// <param name="arr">依題目原始順序排列的字串陣列。</param>
        /// <param name="k">要取得的不重複字串順位，從 1 開始計算。</param>
        /// <returns>第 k 個只出現一次的字串；若不存在則為空字串。</returns>
        public static string KthDistinctBruteForce(string[] arr, int k)
        {
            int distinctCount = 0;

            for (int candidateIndex = 0; candidateIndex < arr.Length; candidateIndex++)
            {
                int occurrenceCount = 0;

                for (int comparisonIndex = 0; comparisonIndex < arr.Length; comparisonIndex++)
                {
                    if (string.Equals(arr[candidateIndex], arr[comparisonIndex], StringComparison.Ordinal))
                    {
                        occurrenceCount++;

                        // 一旦確認至少重複一次，就不必繼續掃描剩餘元素。
                        if (occurrenceCount > 1)
                        {
                            break;
                        }
                    }
                }

                if (occurrenceCount == 1)
                {
                    distinctCount++;

                    if (distinctCount == k)
                    {
                        return arr[candidateIndex];
                    }
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// <para>解法三、雙 HashSet</para>
        /// 用兩個集合分別記錄看過的字串和重複的字串，再依原陣列順序跳過所有重複項目。
        /// <para>時間複雜度：平均 O(n)</para>
        /// <para>額外空間複雜度：O(m)</para>
        /// <para>n 為陣列長度，m 為不同字串的數量。</para>
        /// </summary>
        /// <param name="arr">依題目原始順序排列的字串陣列。</param>
        /// <param name="k">要取得的不重複字串順位，從 1 開始計算。</param>
        /// <returns>第 k 個只出現一次的字串；若不存在則為空字串。</returns>
        public static string KthDistinctHashSet(string[] arr, int k)
        {
            HashSet<string> seen = new HashSet<string>();
            HashSet<string> duplicates = new HashSet<string>();

            foreach (string value in arr)
            {
                // Add 回傳 false 表示先前已看過這個值，連第一次出現的位置也要排除。
                if (!seen.Add(value))
                {
                    duplicates.Add(value);
                }
            }

            int distinctCount = 0;

            foreach (string value in arr)
            {
                if (duplicates.Contains(value))
                {
                    continue;
                }

                // 只有通過判重的字串才占一個順位。
                distinctCount++;

                if (distinctCount == k)
                {
                    return value;
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// <para>解法四、字典與布林陣列</para>
        /// 記住每個字串第一次出現的位置，遇到重複時取消該位置的標記。
        /// 第二輪直接按索引讀取標記，無須再用字串查詢字典。
        /// <para>時間複雜度：平均 O(n)</para>
        /// <para>額外空間複雜度：O(n)</para>
        /// <para>n 為陣列長度。</para>
        /// </summary>
        /// <param name="arr">依題目原始順序排列的字串陣列。</param>
        /// <param name="k">要取得的不重複字串順位，從 1 開始計算。</param>
        /// <returns>第 k 個只出現一次的字串；若不存在則為空字串。</returns>
        public static string KthDistinctIndex(string[] arr, int k)
        {
            Dictionary<string, int> firstIndex = new Dictionary<string, int>();
            bool[] isUnique = new bool[arr.Length];

            for (int i = 0; i < arr.Length; i++)
            {
                if (firstIndex.TryGetValue(arr[i], out int index))
                {
                    // 只有首次出現的位置可能為 true，後續位置保留預設的 false。
                    isUnique[index] = false;
                }
                else
                {
                    firstIndex.Add(arr[i], i);
                    isUnique[i] = true;
                }
            }

            int distinctCount = 0;

            for (int i = 0; i < isUnique.Length; i++)
            {
                if (!isUnique[i])
                {
                    continue;
                }

                distinctCount++;

                if (distinctCount == k)
                {
                    return arr[i];
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// <para>解法五、字典與雙向鏈結串列</para>
        /// 依出現順序將字串加入雙向鏈結串列，第二次出現時透過字典找到並移除原節點。
        /// 讀完陣列後，串列只留下恰好出現一次的字串。
        /// <para>時間複雜度：平均 O(n)</para>
        /// <para>額外空間複雜度：O(m)</para>
        /// <para>n 為陣列長度，m 為不同字串的數量。</para>
        /// </summary>
        /// <param name="arr">依題目原始順序排列的字串陣列。</param>
        /// <param name="k">要取得的不重複字串順位，從 1 開始計算。</param>
        /// <returns>第 k 個只出現一次的字串；若不存在則為空字串。</returns>
        public static string KthDistinctLinkedList(string[] arr, int k)
        {
            Dictionary<string, LinkedListNode<string>?> nodes =
                new Dictionary<string, LinkedListNode<string>?>();
            LinkedList<string> uniqueList = new LinkedList<string>();

            foreach (string value in arr)
            {
                if (!nodes.TryGetValue(value, out LinkedListNode<string>? node))
                {
                    nodes[value] = uniqueList.AddLast(value);
                }
                else if (node != null)
                {
                    uniqueList.Remove(node);
                    // 保留鍵並用 null 表示已重複，避免第三次出現時又被當成新字串。
                    nodes[value] = null;
                }
            }

            int distinctCount = 0;

            foreach (string value in uniqueList)
            {
                distinctCount++;

                if (distinctCount == k)
                {
                    return value;
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// 以同一組輸入逐一驗證各解法，並列印每個方法的預期值、實際值與檢查結果。
        /// </summary>
        /// <param name="caseName">顯示於主控台的案例名稱。</param>
        /// <param name="arr">本案例使用的字串陣列。</param>
        /// <param name="k">本案例要查找的不重複字串順位。</param>
        /// <param name="expected">各解法都應回傳的預期結果。</param>
        /// <param name="solutions">依展示順序排列的解法。</param>
        /// <returns>本案例通過的解法檢查數。</returns>
        private static int RunCase(string caseName, string[] arr, int k, string expected, Func<string[], int, string>[] solutions)
        {
            Console.WriteLine($"Case: {caseName}");
            Console.WriteLine($"Input: arr = {FormatArray(arr)}, k = {k}");

            int passedChecks = 0;
            foreach (Func<string[], int, string> solve in solutions)
            {
                string actual = solve(arr, k);
                bool passed = string.Equals(actual, expected);
                PrintResult(solve.Method.Name, expected, actual, passed);

                if (passed)
                {
                    passedChecks++;
                }
            }

            Console.WriteLine();
            return passedChecks;
        }

        /// <summary>
        /// 將單一解法的名稱、預期值、實際值與驗證結果輸出成一致格式，方便人工閱讀及 README 收錄。
        /// 輸入字串可為空字串；此方法沒有回傳值，只負責輸出一筆檢查結果。
        /// </summary>
        /// <param name="methodName">受測解法名稱。</param>
        /// <param name="expected">預期回傳值。</param>
        /// <param name="actual">實際回傳值。</param>
        /// <param name="passed">預期值與實際值是否相同。</param>
        private static void PrintResult(string methodName, string expected, string actual, bool passed)
        {
            Console.WriteLine($"{methodName}:");
            Console.WriteLine($"  Expected: {FormatValue(expected)}");
            Console.WriteLine($"  Actual:   {FormatValue(actual)}");
            Console.WriteLine($"  Result:   {(passed ? "PASS" : "FAIL")}");
        }

        /// <summary>
        /// 將字串陣列格式化為包含雙引號的可讀表示法，供測試輸入輸出使用。
        /// 輸入須為非 null 陣列；回傳結果不會修改原陣列。
        /// </summary>
        /// <param name="arr">要格式化的字串陣列。</param>
        /// <returns>例如 <c>["a", "b"]</c> 的陣列文字。</returns>
        private static string FormatArray(string[] arr)
        {
            return $"[{string.Join(", ", arr.Select(FormatValue))}]";
        }

        /// <summary>
        /// 將字串包在雙引號中，讓空字串也能明確顯示為 <c>""</c>。
        /// 輸入須為非 null 字串；輸出僅供測試與文件展示。
        /// </summary>
        /// <param name="value">要格式化的字串。</param>
        /// <returns>加上雙引號的字串。</returns>
        private static string FormatValue(string value)
        {
            return $"\"{value}\"";
        }
    }
}
