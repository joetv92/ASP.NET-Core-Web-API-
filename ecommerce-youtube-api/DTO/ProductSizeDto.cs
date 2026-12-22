using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace DTO
{
    public class ProductSizeDto
    {


        public int ProductSizeId { get; set; }

        public int ProductId { get; set; }

        public int SizeId { get; set; }
        public SizeDto? Size { get; set; }
        public ProductSizeDto()
        {

        }
        public ProductSizeDto(ProductSize productSize)
        {
            if (productSize == null)
                return;

            ProductSizeId = productSize.ProductSizeId;
            ProductId = productSize.ProductId;
            SizeId = productSize.SizeId;
            Size = (productSize.Size != null) ? new SizeDto(productSize.Size) : null;
        }
        public ProductSize ToProductSize()
        {
            return new ProductSize
            {
                ProductSizeId = ProductSizeId,
                ProductId = ProductId,
                SizeId = SizeId,
            };
        }

    }
}
