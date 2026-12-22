using System;
using FluentAssertions;
using FsCheck.Xunit;
using Shopping_Cart_System.Domain;
using Shopping_Cart_System.Tests.Arbitraries;

namespace Shopping_Cart_System.Tests.Properties
{
    public class CartProperties
    {
        // P2 · Інваріант
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void TotalPrice_is_never_negative_after_adding_products(Product[] products, int qty)
        {
            var cart = new ShoppingCart();

            foreach (var product in products)
            {
                cart.Add(product, qty);
            }

            cart.TotalPrice().Should().BeGreaterThanOrEqualTo(0m);
        }

        // P6 · Метаморфічна
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Doubling_quantity_doubles_total_price(Product product, int qty)
        {
            var singleCart = new ShoppingCart();
            var doubleCart = new ShoppingCart();

            singleCart.Add(product, qty);
            doubleCart.Add(product, qty * 2);

            doubleCart.TotalPrice().Should().Be(singleCart.TotalPrice() * 2m);
        }

        // P1 · Туди й назад
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Add_then_remove_leaves_cart_empty(Product product, int qty)
        {
            var cart = new ShoppingCart();

            cart.Add(product, qty);
            cart.Remove(product.Id);

            cart.Items.Should().BeEmpty();
        }

        // P8 · Без винятків
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Add_valid_product_and_quantity_does_not_throw(Product product, int qty)
        {
            var cart = new ShoppingCart();

            Action act = () => cart.Add(product, qty);

            act.Should().NotThrow();
        }

        // Виняток методу Remove для відсутнього товару
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Remove_missing_product_throws_InvalidOperationException(Product product)
        {
            var cart = new ShoppingCart();

            Action act = () => cart.Remove(product.Id);

            act.Should().Throw<InvalidOperationException>();
        }
    }
}
