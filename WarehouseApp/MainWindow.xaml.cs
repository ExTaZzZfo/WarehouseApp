using System;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WarehouseApp.Models;
using WarehouseApp.Services;
namespace WarehouseApp
{
    public partial class MainWindow : Window
    {
        private readonly SqlProductRepository _repository;
        private readonly ProductService _service;
        private readonly ObservableCollection<Product> _products = new ObservableCollection<Product>();
        public MainWindow()
        {
            InitializeComponent();
            var cs = ConfigurationManager.ConnectionStrings["WarehouseDb"].ConnectionString;
            _repository = new SqlProductRepository(cs); _service = new ProductService(_repository);
            ProductsGrid.ItemsSource = _products;
            try { RefreshProducts(); } catch (Exception ex) { SetStatus("Не удалось подключиться к БД: " + ex.Message); }
        }
        private decimal ReadPrice() { return decimal.Parse(PriceBox.Text, CultureInfo.CurrentCulture); }
        private int ReadQuantity() { return int.Parse(QuantityBox.Text); }
        private int ReadId() { return int.Parse(IdBox.Text); }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            try { var p = new Product { Name=NameBox.Text.Trim(), Category=CategoryBox.Text.Trim(), Price=ReadPrice(), Quantity=ReadQuantity() }; _service.Add(p); RefreshProducts(); SetStatus("Товар добавлен."); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning); }
        }
        private void Update_Click(object sender, RoutedEventArgs e)
        {
            try { _repository.UpdateQuantity(ReadId(), ReadQuantity()); RefreshProducts(); SetStatus("Остаток обновлён."); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning); }
        }
        private void Sell_Click(object sender, RoutedEventArgs e)
        {
            try { _service.Sell(ReadId(), ReadQuantity()); RefreshProducts(); SetStatus("Продажа выполнена."); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning); }
        }
        private void Refresh_Click(object sender, RoutedEventArgs e) { try { RefreshProducts(); SetStatus("Список обновлён."); } catch (Exception ex) { SetStatus(ex.Message); } }
        private void ProductsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var p = ProductsGrid.SelectedItem as Product; if (p == null) return;
            IdBox.Text = p.Id.ToString(); NameBox.Text = p.Name; CategoryBox.Text = p.Category; PriceBox.Text = p.Price.ToString(CultureInfo.CurrentCulture); QuantityBox.Text = p.Quantity.ToString();
        }
        private void RefreshProducts()
        {
            _products.Clear();
            foreach (var product in _repository.GetAll()) _products.Add(product);
            SummaryText.Text = "Товаров: " + _products.Count + "    Общая стоимость остатков: " + _products.Sum(x => x.TotalValue).ToString("N2");
        }
        private void SetStatus(string message) { StatusText.Text = message; }
    }
}
