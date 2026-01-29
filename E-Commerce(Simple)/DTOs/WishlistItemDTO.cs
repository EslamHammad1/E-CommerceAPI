namespace E_Commerce_Simple_.DTOs
{
    public class WishlistItemDTO
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public ProductDTO Product { get; set; }
        public DateTime AddedAt { get; set; }
    }

    public class AddToWishlistRequest
    {
        public string UserId { get; set; }
        public int ProductId { get; set; }
    }
}
