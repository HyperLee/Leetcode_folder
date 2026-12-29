namespace leetcode_3894;

class Program
{
    /// <summary>
    /// 3894. Traffic Signal Color
    /// https://leetcode.com/problems/traffic-signal-color/description/
    /// You are given an integer timer representing the remaining time (in seconds) on a traffic signal.
    /// The signal follows these rules:
    ///
    /// If timer == 0, the signal is "Green"
    /// If timer == 30, the signal is "Orange"
    /// If 30 < timer <= 90, the signal is "Red"
    /// </list>
    /// Return the current state of the signal. If none of the above conditions are met, return "Invalid".
    ///
    /// 3894. 交通號誌的顏色
    /// https://leetcode.cn/problems/traffic-signal-color/description/
    /// 給定一個整數 timer，表示交通號誌的剩餘時間（以秒為單位）。
    /// 號誌遵循以下規則：
    ///
    /// 若 timer == 0，號誌為綠燈（"Green"）。
    /// 若 timer == 30，號誌為橘燈（"Orange"）。
    /// 若 30 < timer <= 90，號誌為紅燈（"Red"）。
    /// </list>
    /// 請回傳號誌目前的狀態。若以上條件皆不符合，請回傳 "Invalid"。
    /// </summary>
    /// <param name="args"></param>
    /// <remarks>
    /// 使用內建測資逐一核對兩種解法，列出結果與通過次數。若有錯誤，結束代碼為 1。
    /// </remarks>
    static void Main(string[] args)
    {
        // 以題目規則指定預期值，避免兩種解法犯相同錯誤時仍通過測試。
        (int Timer, string Expected)[] cases =
        [
            (0, "Green"), (1, "Invalid"), (5, "Invalid"), (29, "Invalid"),
            (30, "Orange"), (31, "Red"), (60, "Red"), (90, "Red"),
            (91, "Invalid"), (1000, "Invalid")
        ];

        var solution = new Program();
        int passed = 0;
        foreach (var (timer, expected) in cases)
        {
            string ifResult = solution.TrafficSignal(timer);
            string switchResult = solution.TrafficSignalSwitch(timer);
            if (ifResult == expected)
            {
                passed++;
            }
            if (switchResult == expected)
            {
                passed++;
            }

            string status = ifResult == expected && switchResult == expected ? "PASS" : "FAIL";
            Console.WriteLine($"{status} timer={timer} expected={expected} if/else={ifResult} switch={switchResult}");
        }

        int total = cases.Length * 2;
        Console.WriteLine($"Passed {passed}/{total} checks.");
        Environment.ExitCode = passed == total ? 0 : 1;
    }

    /// <summary>
    /// 依序比對 0 秒、30 秒與紅燈區間，將 0 至 1000 的整數秒數轉為號誌狀態。
    /// </summary>
    /// <param name="timer">剩餘秒數，範圍為 0 至 1000。</param>
    /// <returns>符合規則時回傳 Green、Orange 或 Red，其餘回傳 Invalid。</returns>
    public string TrafficSignal(int timer)
    {
        if (timer == 0)
        {
            return "Green";
        }
        else if (timer == 30)
        {
            return "Orange";
        }
        // 30 秒只屬於橘燈，90 秒仍屬於紅燈。
        else if (30 < timer && timer <= 90)
        {
            return "Red";
        }
        else
        {
            return "Invalid";
        }
    }

    /// <summary>
    /// 使用 switch 運算式比對特定秒數與區間，回傳 0 至 1000 秒所對應的號誌狀態。
    /// </summary>
    /// <param name="timer">剩餘秒數，範圍為 0 至 1000。</param>
    /// <returns>符合規則時回傳 Green、Orange 或 Red，其餘回傳 Invalid。</returns>
    public string TrafficSignalSwitch(int timer)
    {
        return timer switch
        {
            0 => "Green",
            30 => "Orange",
            > 30 and <= 90 => "Red",
            // 合法輸入中仍有兩段未指定燈色的秒數，統一由預設分支處理。
            _ => "Invalid"
        };
    }
}
