/*Implement a Shopping Cart system using List<CartItem> that supports adding items, 
removing items, viewing cart details, and calculating total amount with discount. */
using System;
using System.Collections.Generic;
using System.Text;

namespace Practical_2
{
    internal class shopping_cart
    {
        List<CartItem> cartItems;
        public shopping_cart()
        {
            cartItems = new List<CartItem>();
        }
        public void AddItem(CartItem item)
        {
            cartItems.Add(item);
            Console.WriteLine("Item added to cart.");
        }
        public void RemoveItem(string itemName)
        {
            CartItem itemToRemove = cartItems.Find(item => item.ItemName == itemName);
            if (itemToRemove != null)
            {
                cartItems.Remove(itemToRemove);
                Console.WriteLine("Item removed from cart.");
            }
            else
            {
                Console.WriteLine("Item not found in cart.");
            }
        }
        public void ViewCartDetails()
        {
            Console.WriteLine("Cart Details:");
            foreach (var item in cartItems)
            {
                Console.WriteLine($"Item: {item.ItemName}, Price: {item.Price}, Quantity: {item.Quantity}");
            }
        }
        public double CalculateTotalAmount(double discountPercentage)
        {
            double totalAmount = 0;
            foreach (var item in cartItems)
            {
                totalAmount += item.Price * item.Quantity;
            }
            double discountAmount = totalAmount * (discountPercentage / 100);
            return totalAmount - discountAmount;
        }
    }
}
