using System;
using FluentAssertions;
using FsCheck;
using FsCheck.Fluent;
using FsCheck.Xunit;
using Shopping_Cart_System.Domain;
using Shopping_Cart_System.Tests.Arbitraries;

namespace Shopping_Cart_System.Tests.Properties
{
    public class ItemProperties
    {
        // P1 · Туди й назад
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Increase_then_decrease_restores_quantity(CartItem item, int amount)
        {
            int initial = item.Quantity;

            item.Increase(amount);
            item.Decrease(amount);

            item.Quantity.Should().Be(initial);
        }

        // P2 · Інваріант
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public Property Decrease_keeps_quantity_at_least_one(CartItem item, int amount)
        {
            bool applicable = item.Quantity > amount;
            bool ok = true;
            if (applicable)
            {
                item.Decrease(amount);
                ok = item.Quantity >= 1;
            }
            return ok.When(applicable);
        }

        // P4 · Різні шляхи
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Increase_twice_equals_single_combined_increase(Product product, int qty, int a, int b)
        {
            var itemTwoSteps = new CartItem(product, qty);
            var itemOneStep = new CartItem(product, qty);

            itemTwoSteps.Increase(a);
            itemTwoSteps.Increase(b);
            itemOneStep.Increase(a + b);

            itemTwoSteps.Quantity.Should().Be(itemOneStep.Quantity);
        }

        // Виняток конструктора CartItem
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Constructor_with_non_positive_quantity_throws_ArgumentException(Product product, int qty)
        {
            int invalidQuantity = qty == 1 ? 0 : -qty;

            Action act = () => _ = new CartItem(product, invalidQuantity);

            act.Should().Throw<ArgumentException>();
        }

        // Виняток методу Decrease при зменшенні до 0 або нижче
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public Property Decrease_to_zero_or_below_throws_InvalidOperationException(CartItem item, int amount)
        {
            bool applicable = amount >= item.Quantity;
            if (applicable)
            {
                Action act = () => item.Decrease(amount);
                act.Should().Throw<InvalidOperationException>();
            }
            return true.When(applicable);
        }
    }
}
