using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace DTO
{
    public class BrandDto
    {
        public int BrandId { get; set; }

        public string Name { get; set; }
        public BrandDto()
        {

        }
        public BrandDto(Brand brand)
        {
            if (brand == null)
                return;

            BrandId = brand.BrandId;
            Name = brand.Name;
        }
        public Brand ToBrand()
        {
            return new Brand
            {
                Name = Name
            };
        }
    }
}
