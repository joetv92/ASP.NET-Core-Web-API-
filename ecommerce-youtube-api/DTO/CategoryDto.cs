using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace DTO
{
    public class CategoryDto
    {
        public int CategoryId { get; set; }

        public string Name { get; set; }

        public CategoryDto()
        {

        }
        public CategoryDto(Category category)
        {
            if (category == null)
                return;

            CategoryId = category.CategoryId;
            Name = category.Name;
        }
        public Category ToCategory()
        {
            return new Category
            {
                Name = Name
            };
        }
    }
}
