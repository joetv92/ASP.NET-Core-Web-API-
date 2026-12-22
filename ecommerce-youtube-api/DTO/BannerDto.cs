using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace DTO
{ 
    public class BannerDto
    {


        public int BannerId { get; set; }

        public string Title { get; set; }

        public string Subtitle { get; set; }

        public string ImageUrl { get; set; }

        public string ButtonText { get; set; }

        public string ButtonUrl { get; set; }

        public bool? IsActive { get; set; }

        public int? DisplayOrder { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
        public BannerDto()
        {

        }
        public BannerDto(Banner banner)
        {
            if (banner == null)
                return;

            BannerId = banner.BannerId;
            Title = banner.Title;
            Subtitle = banner.Subtitle;
            ButtonText = banner.ButtonText;
            ButtonUrl = banner.ButtonUrl;
            IsActive = banner.IsActive;
            DisplayOrder = banner.DisplayOrder;
            CreatedAt = banner.CreatedAt;
            UpdatedAt = banner.UpdatedAt;
        }
        public Banner ToBanner()
        {
            return new Banner
            {
                Title = Title,
                Subtitle = Subtitle,
                ImageUrl = ImageUrl,
                ButtonText = ButtonText,
                ButtonUrl = ButtonUrl,
                IsActive = IsActive,
                DisplayOrder = DisplayOrder,
                CreatedAt = CreatedAt,
                UpdatedAt = UpdatedAt
            };
        }

    }
}
