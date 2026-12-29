namespace leetcode_3530;

class Program
{
    /// <summary>
    /// 3530. Maximum Profit from Valid Topological Order in DAG
    /// https://leetcode.com/problems/maximum-profit-from-valid-topological-order-in-dag/description/
    /// 
    /// You are given a Directed Acyclic Graph (DAG) with n nodes labeled from 0 to n - 1,
    /// represented by a 2D array edges, where edges[i] = [ui, vi] indicates a directed edge
    /// from node ui to vi. Each node has an associated score given in an array score,
    /// where score[i] represents the score of node i.
    /// 
    /// You must process the nodes in a valid topological order.
    /// Each node is assigned a 1-based position in the processing order.
    /// The profit is calculated by summing up the product of each node's score and its position in the ordering.
    /// Return the maximum possible profit achievable with an optimal topological order.
    /// 
    /// A topological order of a DAG is a linear ordering of its nodes such that for every directed edge u → v,
    /// node u comes before v in the ordering.
    /// 
    ///
    /// 3530. 有向無環圖中合法拓撲排序的最大利潤
    /// https://leetcode.cn/problems/maximum-profit-from-valid-topological-order-in-dag/description/
    /// 
    /// 給定一張有 n 個節點的有向無環圖（DAG），節點編號從 0 到 n - 1。
    /// 此圖以二維陣列 edges 表示，其中 edges[i] = [ui, vi] 代表一條從節點 ui 指向節點 vi 的有向邊。
    /// 每個節點都有一個對應的分數，陣列 score 中的 score[i] 代表節點 i 的分數。
    /// 
    /// 你必須依照合法的拓撲順序處理所有節點。每個節點在處理順序中的位置從 1 開始編號。
    /// 將每個節點的分數乘以它在處理順序中的位置，再將所有乘積相加，即為總利潤。
    /// 請回傳採用最佳拓撲順序所能獲得的最大利潤。
    /// 
    /// 有向無環圖的拓撲排序是將所有節點排成一個線性序列，
    /// 使得對於每一條有向邊 u → v，節點 u 都排在節點 v 之前。
    /// 
    /// </summary>
    /// <param name="args"></param>
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }
}
