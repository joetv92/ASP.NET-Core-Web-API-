using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using static System.Reflection.Metadata.BlobBuilder;

namespace DTO
{ 
    public class ProductDto
    {


        public int ProductId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string Sku { get; set; }

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public int CategoryId { get; set; }

        public int BrandId { get; set; }

        public bool IsFeatured { get; set; }

        public bool IsSale { get; set; }

        public bool IsNew { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
        public IList<ProductColorDto>? ProductColors { get; set; }
        public IList<ProductSizeDto>? ProductSizes { get; set; }
        public IList<PromotionProductDto>? PromotionProducts { get; set; }

        public ProductDto()
        {

        }
        public ProductDto(Product product)
        {
            if (product == null)
                return;

            ProductId = product.ProductId;
            Name = product.Name;
            Description = product.Description;
            Sku = product.Sku;
            Price = product.Price;
            StockQuantity = product.StockQuantity;
            CategoryId = product.CategoryId;
            BrandId = product.BrandId;
            IsFeatured = product.IsFeatured;
            IsSale = product.IsSale;
            IsNew = product.IsNew;
            CreatedAt = product.CreatedAt;
            UpdatedAt = product.UpdatedAt;
            ProductSizes = product.ProductSizes?.Select(o => new ProductSizeDto(o)).ToList();
            ProductColors = product.ProductColors?.Select(o => new ProductColorDto(o)).ToList();
            PromotionProducts = product.PromotionProducts?.Select(o => new PromotionProductDto(o)).ToList();
        }
        public Product ToProduct()
        {
            return new Product
            {
                Name = Name,
                Description = Description,
                Sku = Sku,
                Price = Price,
                StockQuantity = StockQuantity,
                CategoryId = CategoryId,
                BrandId = BrandId,
                IsFeatured = IsFeatured,
                IsSale = IsSale,
                IsNew = IsNew,
                CreatedAt = CreatedAt,
                UpdatedAt = UpdatedAt
            };
        }

    }
}
