namespace leetcode_1357;

class Program
{
    /// <summary>
    /// 1357. Apply Discount Every n Orders
    /// https://leetcode.com/problems/apply-discount-every-n-orders/description/
    /// 
    /// There is a supermarket that is frequented by many customers. 
    /// The products sold at the supermarket are represented as two parallel integer arrays products and prices, 
    /// where the ith product has an ID of products[i] and a price of prices[i].
    /// When a customer is paying, their bill is represented as two parallel integer arrays product and amount, 
    /// where the jth product they purchased has an ID of product[j], and amount[j] is how much of the product they bought. 
    /// Their subtotal is calculated as the sum of each amount[j] * (price of the jth product).
    /// The supermarket decided to have a sale. Every nth customer paying for their groceries will be given a percentage discount. 
    /// The discount amount is given by discount, where they will be given discount percent off their subtotal. More formally, 
    /// if their subtotal is bill, then they would actually pay bill * ((100 - discount) / 100).
    /// 
    /// Implement the Cashier class:
    /// Cashier(int n, int discount, int[] products, int[] prices) Initializes the object with n, 
    /// the discount, and the products and their prices.
    /// double getBill(int[] product, int[] amount) Returns the final total of the bill with the discount applied (if any). 
    /// Answers within 10^-5 of the actual value will be accepted.
    /// 
    ///
    /// 1357. 每隔 n 位顧客給予折扣
    /// https://leetcode.cn/problems/apply-discount-every-n-orders/description/
    /// 
    /// 有一家超市有許多顧客光顧。超市販售的商品以兩個索引一一對應的整數陣列 products 和 prices 表示。
    /// 第 i 項商品的編號為 products[i]，價格為 prices[i]。
    /// 顧客結帳時，帳單以兩個索引一一對應的整數陣列 product 和 amount 表示。顧客購買的第 j 項商品編號為 product[j]，
    /// 購買數量為 amount[j]。帳單小計是將各項商品的 amount[j] * (第 j 項商品的單價) 相加。
    /// 超市決定舉辦促銷活動。每第 n 位結帳的顧客都可享有百分比折扣，也就是第 n、2n、3n 位，以此類推。折扣率由 discount 指定，
    /// 表示顧客可從小計減免 discount%。若小計為 bill，顧客實際應付 bill * ((100 - discount) / 100)。
    /// 
    /// 請實作 Cashier 類別：
    /// 
    /// Cashier(int n, int discount, int[] products, int[] prices) 使用 n、折扣率 discount、商品編號 products 和對應價格 prices 初始化物件。
    /// double getBill(int[] product, int[] amount) 回傳帳單的最終應付金額。
    /// 若顧客符合折扣條件，回傳折扣後的金額。答案與正確值的誤差在 10^-5 以內即可接受。
    /// 
    /// </summary>
    /// <param name="args"></param>
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }
}

/// <summary>
/// 方法一：模拟
/// 我们将所有的物品以及它们的价格存放进哈希映射（HashMap）中。
/// 对于哈希映射中的每个键值对，键表示物品的编号，值表示物品的价格，这样我们就可以方便快速地统计每一位顾客的消费金额了。
/// 为了判断每一位顾客是否可以得到折扣，我们还需要使用一个计数器表示当前顾客的序号，如果该序号是 n 的倍数，
/// 我们就按照discount 对顾客的消费金额进行打折。
/// </summary>
public class Cashier
{
    private Dictionary<int, int> price;
    private int n;
    private int discount;
    private int customId;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="n"></param>
    /// <param name="discount"></param>
    /// <param name="products"></param>
    /// <param name="prices"></param>
    public Cashier(int n, int discount, int[] products, int[] prices)
    {
        this.n = n;
        this.discount = discount;
        this.customId = 0;
        this.price = new Dictionary<int, int>();

        for(int i = 0; i < products.Length; i++)
        {
            price[products[i]] = price[i];
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="product"></param>
    /// <param name="amount"></param>
    /// <returns></returns>
    public double GetBill(int[] product, int[] amount)
    {
        customId++;
        double payment = 0.0;

        for(int i = 0; i < product.Length; i++)
        {
            payment += price[product[i] * amount[i]];
        }

        if(customId % n == 0)
        {
            payment -= payment * discount / 100.0;
        }
        return payment;
    }
}
