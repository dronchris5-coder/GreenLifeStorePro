using System;

namespace GreenLifeStore.Models
{
    /// <summary>
    /// Represents a product in the GreenLife Organic Store.
    /// Contains all product properties and business logic methods.
    /// </summary>
    public class Product
    {
        // Properties
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string Description { get; set; }
        public decimal Discount { get; set; }   // percentage
        public bool IsActive { get; set; }

        // Constructor
        public Product()
        {
            IsActive = true;
            Discount = 0;
        }

        public Product(int id, string name, int categoryId, decimal price,
                       int stock, int supplierId, string description, decimal discount)
        {
            ProductID = id;
            ProductName = name;
            CategoryID = categoryId;
            Price = price;
            Stock = stock;
            SupplierID = supplierId;
            Description = description;
            Discount = discount;
            IsActive = true;
        }

        /// <summary>
        /// Returns the final price after applying discount.
        /// </summary>
        public decimal GetDiscountedPrice()
        {
            if (Discount <= 0) return Price;
            return Price - (Price * Discount / 100);
        }

        /// <summary>
        /// Returns true if product stock is below 10 (low-stock alert).
        /// </summary>
        public bool IsLowStock()
        {
            return Stock < 10;
        }

        /// <summary>
        /// Returns true if product is available for purchase.
        /// </summary>
        public bool IsAvailable()
        {
            return IsActive && Stock > 0;
        }

        /// <summary>
        /// Reduces stock by given quantity. Returns false if insufficient stock.
        /// </summary>
        public bool ReduceStock(int quantity)
        {
            if (quantity > Stock) return false;
            Stock -= quantity;
            return true;
        }

        public override string ToString()
        {
            return $"{ProductName} - ${GetDiscountedPrice():F2} (Stock: {Stock})";
        }
    }
}
