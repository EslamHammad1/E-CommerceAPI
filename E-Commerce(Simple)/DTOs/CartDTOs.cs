namespace E_Commerce_Simple_.DTOs
{
   
        public class CartItemDTO
        {
            public int Id { get; set; }
            public int ProductId { get; set; }
            public ProductDTO Product { get; set; }
            public int Quantity { get; set; }
        }

        public class AddToCartRequest
        {
            public string UserId { get; set; }
            public int ProductId { get; set; }
            public int Quantity { get; set; }
        }
    }
