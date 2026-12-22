using System.Linq;
using FluentAssertions;
using FsCheck.Xunit;
using Shopping_Cart_System.Domain;
using Shopping_Cart_System.Tests.Arbitraries;

namespace Shopping_Cart_System.Tests.Properties
{
    public class RepositoryProperties
    {
        // P5 · Оракул
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void CartService_save_matches_repository_save(Product product, int qty)
        {
            var directRepo = new InMemoryCartRepository();
            var serviceRepo = new InMemoryCartRepository();
            var service = new CartService(serviceRepo);

            var directCart = new ShoppingCart();
            directCart.Add(product, qty);

            var serviceCart = new ShoppingCart();
            serviceCart.Add(product, qty);

            directRepo.Save(directCart);
            service.SaveCart(serviceCart);

            serviceRepo.All().Count.Should().Be(directRepo.All().Count);
            serviceRepo.All().First().TotalPrice().Should().Be(directRepo.All().First().TotalPrice());
        }

        // P2 · Інваріант
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Repository_count_equals_number_of_saved_carts(Product[] products, int qty)
        {
            var repo = new InMemoryCartRepository();

            foreach (var product in products)
            {
                var cart = new ShoppingCart();
                cart.Add(product, qty);
                repo.Save(cart);
            }

            repo.All().Count.Should().Be(products.Length);
        }
    }
}
