namespace leetcode_319;

class Program
{
    /// <summary>
    /// 319. Bulb Switcher
    /// https://leetcode.com/problems/bulb-switcher/description/
    /// There are n bulbs that are initially off. You first turn on all the bulbs, then you turn off every second bulb.
    /// On the third round, you toggle every third bulb (turning on if it's off or turning off if it's on). For the ith round, you toggle every i bulb. For the nth round, you only toggle the last bulb.
    /// Return the number of bulbs that are on after n rounds.
    ///
    /// 319. 燈泡開關
    /// https://leetcode.cn/problems/bulb-switcher/description/
    /// 有 n 顆燈泡，起初全部熄滅。第一輪，你打開所有燈泡。第二輪，你關掉編號為 2 的倍數的燈泡。
    /// 第三輪，你切換所有編號為 3 的倍數的燈泡狀態（熄滅的就打開，亮著的就關掉）。
    /// 第 i 輪，你切換所有編號為 i 的倍數的燈泡狀態。第 n 輪，你只切換最後一顆燈泡的狀態。
    /// 回傳經過 n 輪後仍亮著的燈泡數量。
    /// </summary>
    /// <param name="args"></param>
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }

    /// <summary>
    /// 方法一：数学
    /// </summary>
    /// <param name="n"></param>
    /// <returns></returns>
    public int BulbSwitch(int n)
    {
        return (int)Math.Sqrt(n);
    }
}
