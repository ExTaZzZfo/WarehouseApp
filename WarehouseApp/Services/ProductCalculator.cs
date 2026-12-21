using System;

namespace WarehouseApp.Services
{
    public static class ProductCalculator
    {
        public static decimal CalculateTotal(decimal price, int quantity)
        {
            if (price <= 0)
                throw new ArgumentException("Цена должна быть больше нуля.", nameof(price));
            if (quantity < 0)
                throw new ArgumentException("Количество не может быть отрицательным.", nameof(quantity));

            return decimal.Round(price * quantity, 2, MidpointRounding.AwayFromZero);
        }

        public static decimal ApplyDiscount(decimal price, int percent)
        {
            if (price <= 0)
                throw new ArgumentException("Цена должна быть больше нуля.", nameof(price));
            if (percent < 0 || percent > 100)
                throw new ArgumentOutOfRangeException(nameof(percent), "Скидка должна быть от 0 до 100 процентов.");

            return decimal.Round(price * (100 - percent) / 100m, 2, MidpointRounding.AwayFromZero);
        }

        public static int GetDiscountPercentByQuantity(int quantity)
        {
            if (quantity < 0)
                throw new ArgumentOutOfRangeException(nameof(quantity));

            if (quantity >= 50) return 10;
            if (quantity >= 10) return 5;
            return 0;
        }

        public static bool IsLowStock(int quantity)
        {
            if (quantity < 0)
                throw new ArgumentOutOfRangeException(nameof(quantity));

            return quantity >= 1 && quantity <= 5;
        }

        public static string GetStockStatus(int quantity)
        {
            if (quantity < 0)
                throw new ArgumentException("Количество не может быть отрицательным.", nameof(quantity));
            if (quantity == 0) return "Нет в наличии";
            if (quantity <= 5) return "Мало";
            return "В наличии";
        }
    }
}
