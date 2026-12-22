using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace DTO
{
    public class PromotionDto
    {


        public int PromotionId { get; set; }

        public string Name { get; set; }

        public decimal? DiscountValue { get; set; }

        public bool? IsActive { get; set; }
        public IList<PromotionProductDto> PromotionProducts { get; set; }
        public PromotionDto()
        {

        }
        public PromotionDto(Promotion promotion, bool loadChildren = true)
        {
            if (promotion == null)
                return;

            PromotionId = promotion.PromotionId;
            Name = promotion.Name;
            DiscountValue = promotion.DiscountValue;
            IsActive = promotion.IsActive;
            if (loadChildren)
            {
                PromotionProducts = promotion.PromotionProducts?.Select(o => new PromotionProductDto(o)).ToList();
            }
            
        }
        public Promotion ToPromotion()
        {
            return new Promotion
            {
                Name = Name,
                DiscountValue = DiscountValue,
                IsActive = IsActive 
            };
        }

    }
}
