namespace E_Commerce_Simple_.DTOs
{
   
        public class ProductDTO
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public decimal Price { get; set; }
            public decimal? OldPrice { get; set; }
            public string ImageUrl { get; set; }
            public string Category { get; set; }
            public int Stock { get; set; }
            public string Badge { get; set; }
            public int Rating { get; set; }
        }

        public class CreateProductRequest
        {
            public string Name { get; set; }
            public string Description { get; set; }
            public decimal Price { get; set; }
            public decimal? OldPrice { get; set; }
            public string ImageUrl { get; set; }
            public string Category { get; set; }
            public int Stock { get; set; }
            public string Badge { get; set; }
            public int Rating { get; set; }
        }

        public class UpdateProductRequest
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public decimal Price { get; set; }
            public decimal? OldPrice { get; set; }
            public string ImageUrl { get; set; }
            public string Category { get; set; }
            public int Stock { get; set; }
            public string Badge { get; set; }
            public int Rating { get; set; }
        }
    }