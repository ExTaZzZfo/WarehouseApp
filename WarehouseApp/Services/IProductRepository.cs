using WarehouseApp.Models;
namespace WarehouseApp.Services
{
    public interface IProductRepository
    {
        int Add(Product product);
        Product GetById(int id);
        void UpdateQuantity(int id, int newQuantity);
        int Count();
    }
}
