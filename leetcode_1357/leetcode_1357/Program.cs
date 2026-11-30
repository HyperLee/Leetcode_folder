namespace leetcode_1357;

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
internal static class Program
{
    /// <summary>
    /// 用兩種收銀台依序比對官方範例、三商品範例與折扣邊界案例的實付金額。
    /// </summary>
    /// <returns>全部通過時回傳 0，任何一筆金額不符時回傳 1。</returns>
    private static int Main()
    {
        (string Name, int N, int Discount, int[] Products, int[] Prices,
            (int[] Product, int[] Amount, double Expected)[] Bills)[] cases =
        [
            (
                "官方範例",
                3, 50, [1, 2, 3, 4, 5, 6, 7], [100, 200, 300, 400, 300, 200, 100],
                [
                    ([1, 2], [1, 2], 500),
                    ([3, 7], [10, 10], 4000),
                    ([1, 2, 3, 4, 5, 6, 7], [1, 1, 1, 1, 1, 1, 1], 800),
                    ([4], [10], 4000),
                    ([7, 3], [10, 10], 4000),
                    ([7, 5, 3, 1, 6, 4, 2], [10, 10, 10, 9, 9, 9, 7], 7350),
                    ([2, 3, 5], [5, 3, 2], 2500)
                ]),
            (
                "三商品範例",
                3, 25, [200, 10, 42], [7, 30, 12],
                [
                    ([10, 200], [1, 2], 44),
                    ([10, 200], [1, 2], 44),
                    ([10, 200], [1, 2], 33),
                    ([10, 200], [1, 2], 44),
                    ([10, 200], [1, 2], 44),
                    ([10, 200], [1, 2], 33)
                ]),
            ("每筆折扣與小數", 1, 25, [200], [7], [([200], [1], 5.25), ([200], [2], 10.5)]),
            ("零折扣", 2, 0, [42], [13], [([42], [2], 26), ([42], [2], 26)]),
            ("全額折扣", 2, 100, [42], [13], [([42], [2], 26), ([42], [2], 0)])
        ];

        int passed = 0;
        int total = 0;
        foreach (var testCase in cases)
        {
            Cashier cashier = new Cashier(testCase.N, testCase.Discount, testCase.Products, testCase.Prices);
            CashierArray cashierArray = new CashierArray(
                testCase.N, testCase.Discount, testCase.Products, testCase.Prices);

            passed += RunBills($"字典版 {testCase.Name}", cashier.GetBill, testCase.Bills);
            passed += RunBills($"陣列版 {testCase.Name}", cashierArray.GetBill, testCase.Bills);
            total += 2 * testCase.Bills.Length;
        }

        Console.WriteLine($"通過 {passed}/{total} 筆帳單測試。");
        return passed == total ? 0 : 1;
    }

    /// <summary>
    /// 用同一個收銀台依序結算一組訂單，以絕對誤差 1e-5 比對金額，並列印每筆結果。
    /// </summary>
    /// <param name="name">顯示在結果中的案例名稱。</param>
    /// <param name="getBill">已依案例規則初始化的收銀台所提供的結帳方法。</param>
    /// <param name="bills">按結帳順序排列的商品編號、對應購買數量與預期實付金額。</param>
    /// <returns>金額符合預期的帳單筆數。</returns>
    private static int RunBills(
        string name,
        Func<int[], int[], double> getBill,
        (int[] Product, int[] Amount, double Expected)[] bills)
    {
        const double tolerance = 1e-5;
        int passed = 0;

        for (int i = 0; i < bills.Length; i++)
        {
            (int[] product, int[] amount, double expected) = bills[i];
            double actual = getBill(product, amount);
            bool matches = Math.Abs(actual - expected) <= tolerance;
            if (matches)
            {
                passed++;
            }

            string status = matches ? "PASS" : "FAIL";
            Console.WriteLine(FormattableString.Invariant(
                $"[{status}] {name}第 {i + 1} 筆，預期 {expected}，實際 {actual}"));
        }

        return passed;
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
    private readonly Dictionary<int, int> _pricesByProduct;
    private readonly int _discountInterval;
    private readonly int _discount;
    private int _orderNumber;

    /// <summary>
    /// 建立收銀台，將同位置的商品編號與單價配對成字典，並從零開始計算訂單筆數。
    /// </summary>
    /// <param name="n">折扣間隔，必須為正整數。</param>
    /// <param name="discount">符合條件時減免的百分比，範圍為 0 至 100。</param>
    /// <param name="products">價目表中的商品編號，編號各不相同。</param>
    /// <param name="prices">與 <paramref name="products"/> 等長且逐項對應的正整數單價。</param>
    public Cashier(int n, int discount, int[] products, int[] prices)
    {
        _discountInterval = n;
        _discount = discount;
        _pricesByProduct = new Dictionary<int, int>(products.Length);

        for (int i = 0; i < products.Length; i++)
        {
            // 價目表以陣列位置配對，結帳時則以商品編號查價。
            _pricesByProduct[products[i]] = prices[i];
        }
    }

    /// <summary>
    /// 結算一筆訂單並推進訂單序號，依商品編號查價、乘以數量後加總，
    /// 在序號為折扣間隔的倍數時按比例減免整筆小計。
    /// </summary>
    /// <param name="product">本筆購買的商品編號，須存在於價目表且彼此不同。</param>
    /// <param name="amount">與 <paramref name="product"/> 等長且逐項對應的正整數購買數量。</param>
    /// <returns>這筆訂單的實付金額，包含適用的折扣，保留小數。</returns>
    public double GetBill(int[] product, int[] amount)
    {
        // 每次呼叫算一筆訂單，所以第一筆的序號為 1。
        _orderNumber++;
        double subtotal = 0.0;

        for (int i = 0; i < product.Length; i++)
        {
            subtotal += _pricesByProduct[product[i]] * amount[i];
        }

        // 第 n、2n、3n 筆的餘數皆為 0，使用 100.0 保留小數比例。
        if (_orderNumber % _discountInterval == 0)
        {
            return subtotal * ((100 - _discount) / 100.0);
        }

        return subtotal;
    }
}

/// <summary>
/// 解法二。以商品編號作為陣列索引直接查價，並依訂單序號套用折扣。
/// </summary>
public class CashierArray
{
    private const int MaxProductId = 200;
    private readonly int[] _pricesByProduct;
    private readonly int _discountInterval;
    private readonly int _discount;
    private int _orderNumber;

    /// <summary>
    /// 建立收銀台，將各商品的單價存入以商品編號為索引的陣列。
    /// </summary>
    public CashierArray(int n, int discount, int[] products, int[] prices)
    {
        _discountInterval = n;
        _discount = discount;
        _pricesByProduct = new int[MaxProductId + 1];

        for (int i = 0; i < products.Length; i++)
        {
            _pricesByProduct[products[i]] = prices[i];
        }
    }

    /// <summary>
    /// 結算一筆訂單，並在序號為折扣間隔的倍數時對整筆小計打折。
    /// </summary>
    public double GetBill(int[] product, int[] amount)
    {
        _orderNumber++;
        double subtotal = 0.0;

        for (int i = 0; i < product.Length; i++)
        {
            subtotal += _pricesByProduct[product[i]] * amount[i];
        }

        if (_orderNumber % _discountInterval == 0)
        {
            return subtotal * ((100 - _discount) / 100.0);
        }

        return subtotal;
    }
}
