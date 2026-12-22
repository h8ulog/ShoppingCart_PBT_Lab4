using FsCheck;
using FsCheck.Fluent;
using Shopping_Cart_System.Domain;

namespace Shopping_Cart_System.Tests.Arbitraries
{
    public static class ShopArbitraries
    {
        private static Gen<string> NonEmptyAlphaString()
        {
            return Gen.Choose(1, 8).Select(n => $"P{n}");
        }

        public static Arbitrary<Product> Product()
        {
            var gen =
                from id in NonEmptyAlphaString()
                from name in Gen.Elements("Apple", "Milk", "Bread", "Coffee", "Cheese", "Tea", "Rice", "Pasta")
                from rawPrice in Gen.Choose(0, 100_000)
                let price = rawPrice < 5_000 ? 0m : (rawPrice - 4_999) / 100m
                select new Product(id, name, price);

            return Arb.From(gen);
        }

        public static Arbitrary<int> Quantity()
        {
            var gen =
                from n in Gen.Choose(1, 100)
                select n <= 10 ? 1 : n - 9;

            return Arb.From(gen);
        }

        public static Arbitrary<CartItem> CartItem()
        {
            var gen =
                from product in Product().Generator
                from quantity in Quantity().Generator
                select new CartItem(product, quantity);

            return Arb.From(gen);
        }
    }
}
