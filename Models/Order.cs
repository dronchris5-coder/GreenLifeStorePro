using System;
using System.Collections.Generic;

namespace GreenLifeStore.Models
{
    /// <summary>
    /// Represents an order placed by a customer.
    /// Contains order header and a list of OrderItems.
    /// </summary>
    public class Order
    {
        // Order statuses as constants
        public const string STATUS_PENDING = "Pending";
        public const string STATUS_SHIPPED = "Shipped";
        public const string STATUS_DELIVERED = "Delivered";

        // Properties
        public int OrderID { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
        public List<OrderItem> Items { get; set; }

        public Order()
        {
            OrderDate = DateTime.Now;
            Status = STATUS_PENDING;
            Items = new List<OrderItem>();
        }

        public Order(int customerId)
        {
            CustomerID = customerId;
            OrderDate = DateTime.Now;
            Status = STATUS_PENDING;
            Items = new List<OrderItem>();
        }

        /// <summary>
        /// Calculates total amount from all order items.
        /// </summary>
        public decimal CalculateTotal()
        {
            decimal total = 0;
            foreach (var item in Items)
                total += item.Subtotal;
            TotalAmount = total;
            return total;
        }

        /// <summary>
        /// Returns true if the order can still be modified (only Pending).
        /// </summary>
        public bool CanModify()
        {
            return Status == STATUS_PENDING;
        }

        /// <summary>
        /// Returns color code for status display.
        /// </summary>
        public System.Drawing.Color GetStatusColor()
        {
            switch (Status)
            {
                case STATUS_PENDING:   return System.Drawing.Color.FromArgb(255, 165, 0);   // Orange
                case STATUS_SHIPPED:   return System.Drawing.Color.FromArgb(30, 144, 255);  // Blue
                case STATUS_DELIVERED: return System.Drawing.Color.FromArgb(34, 139, 34);   // Green
                default:               return System.Drawing.Color.Gray;
            }
        }

        public override string ToString()
        {
            return $"Order #{OrderID} | {CustomerName} | {Status} | ${TotalAmount:F2}";
        }
    }

    /// <summary>
    /// Represents a single product line within an Order.
    /// </summary>
    public class OrderItem
    {
        public int OrderItemID { get; set; }
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        // Computed subtotal
        public decimal Subtotal => Quantity * UnitPrice;

        public OrderItem() { }

        public OrderItem(int productId, string productName, int quantity, decimal unitPrice)
        {
            ProductID = productId;
            ProductName = productName;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }

        public override string ToString()
        {
            return $"{ProductName} x{Quantity} @ ${UnitPrice:F2} = ${Subtotal:F2}";
        }
    }
}
