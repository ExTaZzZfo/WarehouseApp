using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WarehouseApp.Models;
using WarehouseApp.Services;
namespace WarehouseApp.Tests
{
 public class FakeProductRepository : IProductRepository
 {
  private readonly List<Product> _items=new List<Product>();
  public int Add(Product p) { p.Id=_items.Count==0?1:_items.Max(x=>x.Id)+1; _items.Add(p); return p.Id; }
  public Product GetById(int id) { return _items.FirstOrDefault(x=>x.Id==id); }
  public void UpdateQuantity(int id,int quantity) { var p=GetById(id); if(p==null) throw new InvalidOperationException("Товар не найден."); p.Quantity=quantity; }
  public int Count() { return _items.Count; }
 }
 [TestClass] public class ProductServiceTests
 {
  private FakeProductRepository _fake; private ProductService _service;
  [TestInitialize] public void Init() { _fake=new FakeProductRepository(); _service=new ProductService(_fake); }
  private int Seed(int quantity=10) { return _fake.Add(new Product { Name="Гвозди",Category="Крепёж",Price=5m,Quantity=quantity }); }
  [TestMethod] public void Sell_ValidQuantity_DecreasesStock() { int id=Seed(10); _service.Sell(id,3); Assert.AreEqual(7,_fake.GetById(id).Quantity); }
  [TestMethod] public void Sell_QuantityExceedsStock_ThrowsInvalidOperationException() { int id=Seed(2); Assert.ThrowsException<InvalidOperationException>(()=>_service.Sell(id,3)); }
  [TestMethod] public void Sell_ProductNotFound_ThrowsInvalidOperationException() { Assert.ThrowsException<InvalidOperationException>(()=>_service.Sell(999,1)); }
  [TestMethod] public void Sell_ZeroQuantity_ThrowsArgumentException() { int id=Seed(); Assert.ThrowsException<ArgumentException>(()=>_service.Sell(id,0)); }
 }
}
