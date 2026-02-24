namespace shopping_TTDN.Models
{
    public class CartItemModel
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        
        public int CategoryId { get; set; }
        public int PublisherId { get; set; }
    }
}
