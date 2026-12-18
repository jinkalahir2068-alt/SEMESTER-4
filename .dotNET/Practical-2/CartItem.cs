/*Implement a Shopping Cart system using List<CartItem> that supports adding items, 
removing items, viewing cart details, and calculating total amount with discount. */
namespace Practical_2
{
    internal class CartItem
    {
        public string ItemName { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }

        public CartItem(string itemName, double price, int quantity)
        {
            ItemName = itemName;
            Price = price;
            Quantity = quantity;
        }
    }
}