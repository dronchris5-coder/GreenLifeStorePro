using System;
using System.Collections.Generic;
using GreenLifeStore.Models;

namespace GreenLifeStore.Helpers
{
    /// <summary>
    /// Provides search and sorting algorithms for product lookup.
    /// Implements both linear search (unsorted) and binary search (sorted).
    /// </summary>
    public static class SearchHelper
    {
        // ─── Linear Search ───────────────────────────────────────────────

        /// <summary>
        /// LINEAR SEARCH: Searches products by name substring.
        /// Time complexity: O(n) — checks every element.
        /// Best for: unsorted or small lists.
        /// </summary>
        public static List<Product> LinearSearchByName(List<Product> products, string keyword)
        {
            List<Product> results = new List<Product>();
            string lower = keyword.ToLower();

            foreach (Product p in products)
            {
                // Compare each product name with keyword (case-insensitive)
                if (p.ProductName.ToLower().Contains(lower))
                    results.Add(p);
            }

            return results;
        }

        /// <summary>
        /// LINEAR SEARCH: Filters products by category ID.
        /// Time complexity: O(n).
        /// </summary>
        public static List<Product> LinearSearchByCategory(List<Product> products, int categoryId)
        {
            List<Product> results = new List<Product>();

            foreach (Product p in products)
            {
                if (p.CategoryID == categoryId)
                    results.Add(p);
            }

            return results;
        }

        /// <summary>
        /// LINEAR SEARCH: Filters products within a price range.
        /// Time complexity: O(n).
        /// </summary>
        public static List<Product> LinearSearchByPriceRange(
            List<Product> products, decimal minPrice, decimal maxPrice)
        {
            List<Product> results = new List<Product>();

            foreach (Product p in products)
            {
                decimal finalPrice = p.GetDiscountedPrice();
                if (finalPrice >= minPrice && finalPrice <= maxPrice)
                    results.Add(p);
            }

            return results;
        }

        // ─── Sorting ─────────────────────────────────────────────────────

        /// <summary>
        /// Sorts a product list by name ascending using built-in sort.
        /// Prerequisite for binary search.
        /// </summary>
        public static List<Product> SortByName(List<Product> products)
        {
            List<Product> sorted = new List<Product>(products);
            sorted.Sort((a, b) =>
                string.Compare(a.ProductName, b.ProductName, StringComparison.OrdinalIgnoreCase));
            return sorted;
        }

        // ─── Binary Search ───────────────────────────────────────────────

        /// <summary>
        /// BINARY SEARCH: Finds a product by exact name match in a SORTED list.
        /// Time complexity: O(log n) — much faster than linear for large lists.
        /// Requirement: products list must be sorted by ProductName first.
        /// </summary>
        public static Product BinarySearchByName(List<Product> sortedProducts, string targetName)
        {
            int left = 0;
            int right = sortedProducts.Count - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                int comparison = string.Compare(
                    sortedProducts[mid].ProductName, targetName,
                    StringComparison.OrdinalIgnoreCase);

                if (comparison == 0)
                    return sortedProducts[mid];          // Found exact match
                else if (comparison < 0)
                    left = mid + 1;                      // Search right half
                else
                    right = mid - 1;                     // Search left half
            }

            return null; // Not found
        }

        // ─── Combined Search ─────────────────────────────────────────────

        /// <summary>
        /// COMBINED SEARCH: Applies name, category, and price filters together.
        /// Uses linear search for all filters (works on unsorted data).
        /// </summary>
        public static List<Product> AdvancedSearch(
            List<Product> products,
            string nameKeyword = "",
            int categoryId = -1,
            decimal minPrice = 0,
            decimal maxPrice = decimal.MaxValue)
        {
            List<Product> results = new List<Product>(products);

            // Filter by name
            if (!string.IsNullOrWhiteSpace(nameKeyword))
                results = LinearSearchByName(results, nameKeyword);

            // Filter by category
            if (categoryId > 0)
                results = LinearSearchByCategory(results, categoryId);

            // Filter by price range
            if (minPrice > 0 || maxPrice < decimal.MaxValue)
                results = LinearSearchByPriceRange(results, minPrice, maxPrice);

            return results;
        }

        /// <summary>
        /// Validates price range input. Returns true if valid.
        /// </summary>
        public static bool ValidatePriceRange(string minStr, string maxStr,
            out decimal min, out decimal max, out string error)
        {
            min = 0; max = decimal.MaxValue; error = "";

            if (!string.IsNullOrWhiteSpace(minStr) && !decimal.TryParse(minStr, out min))
            { error = "Invalid minimum price."; return false; }

            if (!string.IsNullOrWhiteSpace(maxStr) && !decimal.TryParse(maxStr, out max))
            { error = "Invalid maximum price."; return false; }

            if (min > max)
            { error = "Minimum price cannot exceed maximum price."; return false; }

            return true;
        }
    }
}
