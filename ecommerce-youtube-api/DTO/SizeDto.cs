using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace DTO
{
    public class SizeDto 
    {


        public int SizeId { get; set; }

        public  string Name { get; set; } 
        public SizeDto()
        {

        }
        public SizeDto(Size size)
        {
            if (size == null)
                return;

            SizeId = size.SizeId;
            Name = size.Name;  
        }
        public Size ToSize()
        {
            return new Size
            {
                Name = Name
            };
        }

    }
}
