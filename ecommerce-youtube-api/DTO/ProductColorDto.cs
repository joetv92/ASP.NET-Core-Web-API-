using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace DTO
{
    public class ProductColorDto
    {


        public int ProductColorId { get; set; }

        public int ProductId { get; set; }

        public int ColorId { get; set; } 
        public ColorDto? Color { get; set; }
        public ProductColorDto()
        {

        }
        public ProductColorDto(ProductColor productColor)
        {
            if (productColor == null)
                return;

            ProductColorId = productColor.ProductColorId;
            ProductId = productColor.ProductId;
            ColorId = productColor.ColorId;
            Color = (productColor.Color != null) ? new ColorDto(productColor.Color) : null;
        }
        public ProductColor ToProductColor()
        {
            return new ProductColor
            {
                ProductColorId = ProductColorId,
                ProductId = ProductId, 
                ColorId = ColorId
            };
        }

    }
}
