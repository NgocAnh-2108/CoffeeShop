using CoffeShop.Models;

namespace CoffeShop.Models.Interfaces
{
    public interface IOrderRepository
    {
        void PlaceOrder(Orders order);
    }
}