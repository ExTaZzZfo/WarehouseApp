using System.Configuration;
using System.Data.SqlClient;
using System.Transactions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WarehouseApp.Models;
using WarehouseApp.Services;
namespace WarehouseApp.Tests
{
 [TestClass] public class ProductRepositoryTests
 {
  private TransactionScope _scope; private SqlProductRepository _repository;
  [TestInitialize] public void Init() { _scope=new TransactionScope(); _repository=new SqlProductRepository(ConfigurationManager.ConnectionStrings["WarehouseDb"].ConnectionString); }
  [TestCleanup] public void Cleanup() { if(_scope!=null) _scope.Dispose(); }
  private Product NewProduct(decimal price=12.5m,int quantity=8) { return new Product { Name="Тестовый товар",Category="Тест",Price=price,Quantity=quantity }; }
  [TestMethod] public void Add_ValidProduct_ReturnsPositiveId() { int id=_repository.Add(NewProduct()); Assert.IsTrue(id>0); }
  [TestMethod] public void GetById_AfterAdd_ReturnsSavedProduct() { int id=_repository.Add(NewProduct(19.9m,3)); var p=_repository.GetById(id); Assert.IsNotNull(p); Assert.AreEqual("Тестовый товар",p.Name); Assert.AreEqual(19.9m,p.Price); Assert.AreEqual(3,p.Quantity); }
  [TestMethod] public void UpdateQuantity_ExistingProduct_UpdatesDatabaseValue() { int id=_repository.Add(NewProduct()); _repository.UpdateQuantity(id,14); Assert.AreEqual(14,_repository.GetById(id).Quantity); }
  [TestMethod] public void Add_ZeroPrice_ViolatesCheckConstraint() { Assert.ThrowsException<SqlException>(()=>_repository.Add(NewProduct(0m,2))); }
 }
}
