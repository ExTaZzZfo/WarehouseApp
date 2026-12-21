using System;
using WarehouseApp.Models;
namespace WarehouseApp.Services
{
    public class ProductService
    {
        private readonly IProductRepository _repository;
        public ProductService(IProductRepository repository) { _repository = repository ?? throw new ArgumentNullException(nameof(repository)); }
        public int Add(Product product)
        {
            if (product == null) throw new ArgumentNullException(nameof(product));
            if (string.IsNullOrWhiteSpace(product.Name)) throw new ArgumentException("Название товара обязательно.");
            if (string.IsNullOrWhiteSpace(product.Category)) throw new ArgumentException("Категория обязательна.");
            ProductCalculator.CalculateTotal(product.Price, product.Quantity);
            return _repository.Add(product);
        }
        public void Sell(int id, int qty)
        {
            if (qty <= 0) throw new ArgumentException("Количество для продажи должно быть больше нуля.", nameof(qty));
            var product = _repository.GetById(id);
            if (product == null) throw new InvalidOperationException("Товар не найден.");
            if (product.Quantity < qty) throw new InvalidOperationException("Недостаточно товара на складе.");
            _repository.UpdateQuantity(id, product.Quantity - qty);
        }
    }
}
