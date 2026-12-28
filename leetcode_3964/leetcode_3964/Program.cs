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
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }
}
