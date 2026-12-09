namespace leetcode_2301;

class Program
{
    /// <summary>
    /// 2301. Match Substring After Replacement
    /// https://leetcode.com/problems/match-substring-after-replacement/description/
    /// 
    /// You are given two strings s and sub. You are also given a 2D character array
    /// mappings where mappings[i] = [oldi, newi] indicates that you may perform the
    /// following operation any number of times:
    /// 
    /// Replace a character oldi of sub with newi.
    /// Each character in sub cannot be replaced more than once.
    /// 
    /// Return true if it is possible to make sub a substring of s by replacing
    /// zero or more characters according to mappings. Otherwise, return false.
    /// 
    /// A substring is a contiguous non-empty sequence of characters within a string.
    /// 
    /// 2301. 替换字符后匹配
    /// https://leetcode.cn/problems/match-substring-after-replacement/description/
    /// 
    /// 給定兩個字串 s 和 sub，以及一個二維字元陣列 mappings。
    /// mappings[i] = [oldi, newi] 表示你可以執行下列操作任意次：
    /// 
    /// 將 sub 中的一個字元 oldi 替換成 newi。
    /// sub 中每個位置的字元最多只能被替換一次。
    /// 
    /// 如果根據 mappings 替換零個或多個字元後，能讓 sub 成為 s 的子字串，
    /// 則回傳 true，否則回傳 false。
    /// 
    /// 子字串是字串中由連續字元組成的非空序列。
    /// </summary>
    /// <remarks>使用同一組內建測資驗證兩種解法，逐項輸出預期值、實際值及通過總數。</remarks>
    /// <param name="args">命令列引數。測試可直接執行，無需傳入引數。</param>
    /// <returns>全部檢查通過時回傳 0，有任何檢查失敗時回傳 1。</returns>
    static int Main(string[] args)
    {
        (string Name, string S, string Sub, char[][] Mappings, bool Expected)[] testCases =
        [
            ("官方範例 1：同時保留與替換", "fool3e7bar", "leet", [['e', '3'], ['t', '7'], ['t', '8']], true),
            ("官方範例 2：映射不可反向", "fooleetbar", "f00l", [['o', '0']], false),
            ("官方範例 3：同一規則可用在多個位置", "Fool33tbaR", "leetd", [['e', '3'], ['t', '7'], ['t', '8'], ['d', 'b'], ['p', 'b']], true),
            ("無映射且完全相符", "abc", "bc", [], true),
            ("無映射且沒有相符視窗", "abc", "bd", [], false),
            ("同一位置不可連鎖替換", "c", "a", [['a', 'b'], ['b', 'c']], false),
            ("最後一個起點才能替換成功", "bbA9", "A8", [['8', '9']], true),
            ("比對區分大小寫", "a", "A", [], false),
            ("替換目標使用位元索引 61", "z", "0", [['0', 'z']], true),
        ];

        Program solution = new Program();
        (string Name, Func<string, string, char[][], bool> Match)[] methods =
        [
            (nameof(MatchReplacement), solution.MatchReplacement),
            (nameof(MatchReplacement2), solution.MatchReplacement2),
        ];

        int passed = 0;
        int total = testCases.Length * methods.Length;

        foreach ((string name, string s, string sub, char[][] mappings, bool expected) in testCases)
        {
            foreach ((string methodName, Func<string, string, char[][], bool> match) in methods)
            {
                bool actual = match(s, sub, mappings);
                bool success = actual == expected;
                string status = success ? "PASS" : "FAIL";
                Console.WriteLine($"[{status}] {name} / {methodName}（預期 {expected}，實際 {actual}）");

                if (success)
                {
                    passed++;
                }
            }
        }

        Console.WriteLine($"通過 {passed}/{total} 項檢查。");
        return passed == total ? 0 : 1;
    }

    /// <summary>
    /// 將每個原字元的直接替換目標存入雜湊集合，再逐一檢查與樣式等長的候選視窗。
    /// 每個位置可以保留原字元，或使用集合中的一個目標字元。
    /// </summary>
    /// <param name="s">供搜尋的字串。長度為 1 至 5000，只含大小寫英文字母及數字。</param>
    /// <param name="sub">可替換的非空樣式。長度不超過 <paramref name="s"/>，字元範圍相同。</param>
    /// <param name="mappings">0 至 1000 筆由原字元到目標字元的有向規則。每筆包含兩個不同的合法字元。</param>
    /// <returns>存在符合替換規則的連續視窗時為 <see langword="true"/>，否則為 <see langword="false"/>。</returns>
    public bool MatchReplacement(string s, string sub, char[][] mappings)
    {
        int n = s.Length;
        int m = sub.Length;
        Dictionary<char, HashSet<char>> mappingDict = new Dictionary<char, HashSet<char>>();

        // 只記錄從 sub 原字元出發的直接替換，保留規則的方向。
        foreach (char[] p in mappings)
        {
            if (!mappingDict.ContainsKey(p[0]))
            {
                mappingDict[p[0]] = new HashSet<char>();
            }
            mappingDict[p[0]].Add(p[1]);
        }

        // 一個位置不符就淘汰整個視窗，從下一個起點重新配對。
        for (int i = 0; i < n - m + 1; i++)
        {
            for (int j = 0; j < m; j++)
            {
                char source = sub[j];
                char target = s[i + j];
                if (source != target && (!mappingDict.TryGetValue(source, out HashSet<char>? targets) || !targets.Contains(target)))
                {
                    break;
                }

                if (j == m - 1)
                {
                    return true;
                }
            }
        }
        return false;
    }

    /// <summary>
    /// 將保留原字元及允許的直接替換目標編入 64 位元遮罩，掃描每個等長視窗時用位元 AND 查詢各位置。
    /// </summary>
    /// <param name="s">供搜尋的字串。長度為 1 至 5000，只含大小寫英文字母及數字。</param>
    /// <param name="sub">可替換的非空樣式。長度不超過 <paramref name="s"/>，字元範圍相同。</param>
    /// <param name="mappings">0 至 1000 筆由原字元到目標字元的有向規則。每筆包含兩個不同的合法字元。</param>
    /// <returns>存在符合替換規則的連續視窗時為 <see langword="true"/>，否則為 <see langword="false"/>。</returns>
    public bool MatchReplacement2(string s, string sub, char[][] mappings)
    {
        int n = s.Length;
        int m = sub.Length;
        long[] allowed = new long[62];

        // 先設好每個字元自己的位元，讓不替換也能通過同一個遮罩查詢。
        for (int i = 0; i < allowed.Length; i++)
        {
            allowed[i] = 1L << i;
        }

        foreach (char[] p in mappings)
        {
            allowed[GetCharacterIndex(p[0])] |= 1L << GetCharacterIndex(p[1]);
        }

        for (int i = 0; i < n - m + 1; i++)
        {
            for (int j = 0; j < m; j++)
            {
                long allowedTargets = allowed[GetCharacterIndex(sub[j])];
                long targetBit = 1L << GetCharacterIndex(s[i + j]);

                // 交集為零表示目標位元未設定，這個視窗無法匹配。
                if ((allowedTargets & targetBit) == 0)
                {
                    break;
                }

                if (j == m - 1)
                {
                    return true;
                }
            }
        }
        return false;
    }

    /// <summary>
    /// 將數字、大寫英文字母、小寫英文字母依序編碼，供遮罩陣列與位移共用同一份索引。
    /// </summary>
    /// <param name="c">題目允許的單一字元，限 0 到 9、A 到 Z 或 a 到 z。</param>
    /// <returns>對應的零起算索引，範圍為 0 至 61。</returns>
    private static int GetCharacterIndex(char c)
    {
        if ('0' <= c && c <= '9')
        {
            return c - '0';
        }

        if ('A' <= c && c <= 'Z')
        {
            return c - 'A' + 10;
        }

        return c - 'a' + 36;
    }
}