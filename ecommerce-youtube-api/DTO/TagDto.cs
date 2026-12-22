using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace DTO
{
    public class TagDto
    {


        public int TagId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string CssClass { get; set; }

        public bool? IsActive { get; set; }
        public TagDto()
        {

        }
        public TagDto(Tag tag)
        {
            if (tag == null)
                return;

            TagId = tag.TagId;
            Name = tag.Name;
            Description = tag.Description;
            CssClass = tag.CssClass;
            IsActive = tag.IsActive;
        }
        public Tag ToTag()
        {
            return new Tag
            {
                Name = Name,
                Description = Description,
                CssClass = CssClass,
                IsActive = IsActive
            };
        }

    }
}
