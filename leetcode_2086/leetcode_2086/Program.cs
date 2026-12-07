namespace leetcode_2086;

class Program
{
    /// <summary>
    /// 2086. Minimum Number of Food Buckets to Feed the Hamsters
    /// https://leetcode.com/problems/minimum-number-of-food-buckets-to-feed-the-hamsters/description/
    /// <para><b>English</b></para>
    /// <para>You are given a <b>0-indexed</b> string <c>hamsters</c> where <c>hamsters[i]</c> is either:</para>
    /// <list type="bullet">
    /// <item><description><c>'H'</c> indicating that there is a hamster at index <c>i</c>, or</description></item>
    /// <item><description><c>'.'</c> indicating that index <c>i</c> is empty.</description></item>
    /// </list>
    /// <para>
    /// You will add some number of food buckets at the empty indices in order to feed the hamsters.
    /// A hamster can be fed if there is at least one food bucket to its left or to its right.
    /// More formally, a hamster at index <c>i</c> can be fed if you place a food bucket at index <c>i - 1</c> <b>and/or</b> at index <c>i + 1</c>.
    /// </para>
    /// <para>
    /// Return the minimum number of food buckets you should <b>place at empty indices</b> to feed all the hamsters or <c>-1</c> if it is impossible to feed all of them.
    /// </para>
    /// <para><b>繁體中文</b></para>
    /// <para>給定一個<b>索引從 0 開始</b>的字串 <c>hamsters</c>，其中 <c>hamsters[i]</c> 為下列其中一種：</para>
    /// <list type="bullet">
    /// <item><description><c>'H'</c> 表示索引 <c>i</c> 的位置有一隻倉鼠。</description></item>
    /// <item><description><c>'.'</c> 表示索引 <c>i</c> 的位置是空的。</description></item>
    /// </list>
    /// <para>
    /// 你會在空位放置若干個食物桶，用來餵食倉鼠。
    /// 只要一隻倉鼠的左側或右側相鄰位置至少有一個食物桶，牠就能吃到食物。
    /// 具體來說，對於索引 <c>i</c> 的倉鼠，只要在索引 <c>i - 1</c> 或 <c>i + 1</c> 放置食物桶，或兩邊都放，牠就能吃到食物。
    /// </para>
    /// <para>
    /// 回傳為了餵食所有倉鼠，必須<b>放在空位上</b>的最少食物桶數量。如果無法餵食所有倉鼠，回傳 <c>-1</c>。
    /// </para>
    /// </summary>
    /// <param name="args"></param>
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }
}
