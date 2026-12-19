namespace leetcode_1961;

class Program
{
    /// <summary>
    /// 1961. Check If String Is a Prefix of Array
    /// https://leetcode.com/problems/check-if-string-is-a-prefix-of-array/
    ///
    /// English
    /// Given a string s and an array of strings words, determine whether
    /// s is a prefix string of words.
    /// A string s is a prefix string of words if s can be made
    /// by concatenating the first k strings in words for some positive
    /// k no larger than words.length.
    /// Return true if s is a prefix string of words,
    /// or false otherwise.
    ///
    /// 繁體中文
    /// 給定一個字串 s 和一個字串陣列 words，請判斷
    /// s 是否為 words 的前綴字串。
    /// 若存在一個不大於 words.length 的正整數 k，
    /// 使得將 words 的前 k 個完整字串依序串接後恰好得到 s，
    /// 則稱 s 為 words 的前綴字串。
    /// 若 s 是 words 的前綴字串，則回傳 true，
    /// 否則回傳 false。
    /// </summary>
    /// <param name="args">本範例不使用命令列引數。</param>
    static void Main(string[] args)
    {
        var solution = new Program();
        string[] sampleWords = ["ab", "cd", "ef"];
        (string Name, string Input, string[] Words, bool Expected)[] cases =
        [
            ("MatchesFirstWord", "ab", sampleWords, true),
            ("MatchesWholeWords", "abcd", sampleWords, true),
            ("EndsInsideWord", "abc", sampleWords, false),
            ("SkipsFirstWord", "cd", sampleWords, false),
            ("SameLengthDifferentContent", "abef", sampleWords, false),
            ("LastCharacterMismatch", "abcx", sampleWords, false),
            ("FirstWordTooLong", "a", ["ab"], false),
            ("MatchesAllWords", "abcdef", sampleWords, true),
            ("LongerThanAllWords", "abcdefg", sampleWords, false),
            ("Example1", "iloveleetcode", ["i", "love", "leetcode", "apples"], true),
            ("Example2", "iloveleetcode", ["apples", "i", "love", "leetcode"], false)
        ];

        (string Name, Func<string, string[], bool> Check)[] solutions =
        [
            ("串接", solution.IsPrefixString),
            ("逐字元", solution.IsPrefixString2),
            ("Dictionary", solution.IsPrefixString3),
            ("Span", solution.IsPrefixString4),
            ("兩階段", solution.IsPrefixString5)
        ];

        int passed = 0;
        foreach (var (name, input, words, expected) in cases)
        {
            Console.Write($"{name} 預期 {expected}");
            foreach (var (method, check) in solutions)
            {
                bool actual = check(input, words);
                Console.Write($"，{method} {actual}");
                if (actual == expected)
                {
                    passed++;
                }
            }
            Console.WriteLine();
        }

        int total = cases.Length * solutions.Length;
        Console.WriteLine($"通過 {passed}/{total} 項檢查");
        if (passed != total)
        {
            Environment.ExitCode = 1;
        }
    }

    /// <summary>
    /// 從陣列開頭依序串接完整單字，每加入一個單字就檢查結果是否等於目標字串。
    /// </summary>
    /// <param name="s">要比對的非空小寫英文字串。</param>
    /// <param name="words">至少含一個單字的陣列，每個單字都是非空小寫英文字串。</param>
    /// <returns>若從開頭取出的一個或多個完整單字恰好串成 s，則回傳 true，否則回傳 false。</returns>
    public bool IsPrefixString(string s, string[] words)
    {
        string prefix = "";
        foreach (var word in words)
        {
            // 加入整個單字後才比對，避免把停在單字中間的字串當成合法前綴。
            prefix += word;
            if (prefix == s)
            {
                return true;
            }

            // 保留逐次串接的示範。若要在等長但內容不同時也停止，此處可改用 >=。
            // 前面的相等檢查已經處理成功的情況。
            if (prefix.Length > s.Length)
            {
                return false;
            }
        }
        return false;
    }

    /// <summary>
    /// 從第一個單字開始逐字元比對，判斷前幾個完整單字能否依序串成 s。
    /// </summary>
    /// <param name="s">要比對的目標字串。</param>
    /// <param name="words">必須從頭依序取用的單字陣列。</param>
    /// <returns>若剛好在某個單字結尾比對完 s，則回傳 true，否則回傳 false。</returns>
    public bool IsPrefixString2(string s, string[] words)
    {
        // index 是已成功匹配的字元數，也是下一個要比對的字元在 s 中的位置。
        // 換到下一個單字時，從上次比對結束的位置繼續，不必重設 index。
        int index = 0;

        foreach (var word in words)
        {
            // 每次都必須取用完整單字。若 s 剩下的字元不足，就無法匹配。
            // 例如 s 為 "abc"，比對完 "ab" 後只剩 "c"，無法容納整個 "cd"。
            // 先檢查剩餘長度，也能確保下方讀取 s[index] 時不會超出範圍。
            if (word.Length > s.Length - index)
            {
                return false;
            }

            foreach (char c in word)
            {
                // 單字不能跳過或重新排序，任何一個字元不同就能確定匹配失敗。
                if (s[index] != c)
                {
                    return false;
                }

                index++;
            }

            // 走到這裡，整個 word 的字元都已吻合，且剛好位於單字結尾。
            // 此時若 s 也已比對完，就符合題意，無須繼續讀取後面的單字。
            if (index == s.Length)
            {
                return true;
            }
        }

        // 所有單字都已用完，s 仍有尚未匹配的字元。
        return false;
    }

    /// <summary>
    /// 使用 Dictionary 記錄由完整單字組成的前綴及其長度，再以 s 查詢。
    /// </summary>
    /// <param name="s">要查詢的目標字串。</param>
    /// <param name="words">從第一個單字開始依序串接的字串陣列。</param>
    /// <returns>若前幾個完整單字恰好串成 s，則回傳 true，否則回傳 false。</returns>
    public bool IsPrefixString3(string s, string[] words)
    {
        // Key 是從 words[0] 累積到目前單字的完整字串，Value 是該字串的長度。
        // 例如依序加入 "ab" 和 "cd" 後，字典會記錄 "ab" → 2 和 "abcd" → 4。
        var prefixLengths = new Dictionary<string, int>();
        string prefix = "";

        foreach (var word in words)
        {
            // 每次加入一整個單字才記錄前綴，因此上例中的 "abc" 不會成為鍵。
            prefix += word;
            prefixLengths[prefix] = prefix.Length;

            // 前綴太短時，下一個單字仍可能補齊 s，必須繼續累積。
            // 一旦長度達到或超過目標，再加入單字只會更長，可以停止。
            // 此處用 break 保留查詢機會，因為長度相同仍須確認內容。
            if (prefix.Length >= s.Length)
            {
                break;
            }
        }

        // TryGetValue 會用完整的 s 查找鍵。即使 "abef" 和 "abcd" 都有 4 個字元，
        // 也不會把兩者視為同一個鍵。查無此鍵時，&& 會直接回傳 false。
        // 找到鍵就已保證長度相同，這裡保留長度檢查，示範如何讀取並使用 Value。
        return prefixLengths.TryGetValue(s, out int length) && length == s.Length;
    }

    /// <summary>
    /// 用唯讀切片表示尚未匹配的部分，每次比對並移過一個完整單字。
    /// </summary>
    /// <param name="s">要比對的目標字串。</param>
    /// <param name="words">從第一個開始依序取用的單字。</param>
    /// <returns>若匹配完整單字後剛好用完目標字串，則回傳 true，否則回傳 false。</returns>
    public bool IsPrefixString4(string s, string[] words)
    {
        ReadOnlySpan<char> remaining = s.AsSpan();
        foreach (var word in words)
        {
            // 剩餘長度不足或開頭內容不同時，StartsWith 都會失敗。
            if (!remaining.StartsWith(word.AsSpan(), StringComparison.Ordinal))
            {
                return false;
            }

            // 比對成功才移動切片起點，沿用原字串的記憶體，不複製字元。
            remaining = remaining[word.Length..];
            if (remaining.IsEmpty)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 先找出長度吻合的單字邊界，再逐字元驗證該前綴的內容。
    /// </summary>
    /// <param name="s">要比對的目標字串。</param>
    /// <param name="words">依序累加長度的非空單字。</param>
    /// <returns>若前幾個完整單字的總長度與內容都符合 s，則回傳 true，否則回傳 false。</returns>
    public bool IsPrefixString5(string s, string[] words)
    {
        // 第一階段只讀長度。每個單字都非空，因此最多只有一個可行的結尾。
        int length = 0;
        int wordCount = 0;
        while (wordCount < words.Length && length < s.Length)
        {
            length += words[wordCount].Length;
            wordCount++;
        }

        // 可能已經跨過目標長度，也可能所有單字加起來仍然太短。
        if (length != s.Length)
        {
            return false;
        }

        // 第二階段只讀前 wordCount 個單字，已知總長度剛好等於 s.Length。
        int index = 0;
        for (int i = 0; i < wordCount; i++)
        {
            foreach (char c in words[i])
            {
                if (s[index] != c)
                {
                    return false;
                }

                index++;
            }
        }

        return true;
    }
}