using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace DTO
{
    public class ColorDto
    {


        public int ColorId { get; set; }

        public string Name { get; set; }

        public string HexCode { get; set; }
        public string CssClass { get; set; }
        public ColorDto()
        {

        }
        public ColorDto(Color color)
        {
            if (color == null)
                return;

            ColorId = color.ColorId;
            Name = color.Name;
            HexCode = color.HexCode;
            CssClass = color.CssClass;
        }
        public Color ToColor()
        {
            return new Color
            {
                Name = Name,
                CssClass = CssClass,
                HexCode = HexCode
            };
        }

    }
}
