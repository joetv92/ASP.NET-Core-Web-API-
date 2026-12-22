using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace DTO
{ 
    public class PromotionProductDto
    {


        public int PromotionProductId { get; set; }

        public int PromotionId { get; set; }

        public int ProductId { get; set; }

        public double? DiscountPercentage { get; set; }

        public decimal? DiscountAmount { get; set; }
        public PromotionDto? Promotion { get; set; }
        public PromotionProductDto()
        {

        }
        public PromotionProductDto(PromotionProduct promotionProduct)
        {
            if (promotionProduct == null)
                return;

            PromotionProductId = promotionProduct.PromotionProductId;
            PromotionId = promotionProduct.PromotionId;
            ProductId = promotionProduct.ProductId;
            DiscountPercentage = promotionProduct.DiscountPercentage;
            DiscountAmount = promotionProduct.DiscountAmount;
            Promotion = (promotionProduct.Promotion != null) ? new PromotionDto(promotionProduct.Promotion,false) : null;
        }
        public PromotionProduct ToPromotionProduct()
        {
            return new PromotionProduct
            {
                PromotionId = PromotionId,
                ProductId = ProductId,
                DiscountPercentage = DiscountPercentage,
                DiscountAmount = DiscountAmount
            };
        }

    }
}
