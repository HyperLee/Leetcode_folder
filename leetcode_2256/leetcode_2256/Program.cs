namespace leetcode_2256;

class Program
{
    /// <summary>
    /// 2256. Minimum Average Difference
    /// https://leetcode.com/problems/minimum-average-difference/description/
    /// 2256. 最小平均差
    /// https://leetcode.cn/problems/minimum-average-difference/description/
    /// <para>You are given a <b>0-indexed</b> integer array <c>nums</c> of length <c>n</c>.</para>
    /// <para>
    /// The <b>average difference</b> of the index <c>i</c> is the <b>absolute difference</b>
    /// between the average of the <b>first</b> <c>i + 1</c> elements of <c>nums</c> and the
    /// average of the <b>last</b> <c>n - i - 1</c> elements. Both averages should be
    /// <b>rounded down</b> to the nearest integer.
    /// </para>
    /// <para>
    /// Return <i>the index with the <b>minimum average difference</b></i>.
    /// If there are multiple such indices, return the <b>smallest</b> one.
    /// </para>
    /// <para><b>Note:</b></para>
    /// <list type="bullet">
    /// <item><description>The <b>absolute difference</b> of two numbers is the absolute value of their difference.</description></item>
    /// <item><description>The <b>average</b> of <c>n</c> elements is the <b>sum</b> of the <c>n</c> elements divided (<b>integer division</b>) by <c>n</c>.</description></item>
    /// <item><description>The average of <c>0</c> elements is considered to be <c>0</c>.</description></item>
    /// </list>
    ///
    /// <para><b>繁體中文</b></para>
    /// <para>給定一個長度為 <c>n</c> 的整數陣列 <c>nums</c>，索引從 <c>0</c> 開始。</para>
    /// <para>
    /// 索引 <c>i</c> 的<b>平均差</b>，是 <c>nums</c> 的前 <c>i + 1</c> 個元素的平均值，
    /// 與最後 <c>n - i - 1</c> 個元素的平均值之間的<b>絕對差</b>。
    /// 兩個平均值都要<b>向下取整</b>。
    /// </para>
    /// <para>回傳<b>平均差最小</b>的索引。若有多個索引符合條件，回傳其中<b>最小</b>的索引。</para>
    /// <para><b>注意事項</b></para>
    /// <list type="bullet">
    /// <item><description>兩個數的<b>絕對差</b>是兩數相減後取絕對值。</description></item>
    /// <item><description><c>n</c> 個元素的<b>平均值</b>，是將這 <c>n</c> 個元素的<b>總和</b>除以 <c>n</c>，採用<b>整數除法</b>。</description></item>
    /// <item><description><c>0</c> 個元素的平均值視為 <c>0</c>。</description></item>
    /// </list>
    /// </summary>
    /// <param name="args"></param>
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }
}
