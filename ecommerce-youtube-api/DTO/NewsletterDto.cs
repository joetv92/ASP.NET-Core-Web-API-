using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace DTO
{
    public class NewsletterDto
    {


        public int SubscriberId { get; set; }

        public string Email { get; set; }

        public DateTime? SubscribedAt { get; set; }

        public bool? IsActive { get; set; }

        public NewsletterDto()
        {

        }
        public NewsletterDto(NewsletterSubscriber newsletter)
        {
            if (newsletter == null)
                return;

            SubscriberId = newsletter.SubscriberId;
            Email = newsletter.Email;
            SubscribedAt = newsletter.SubscribedAt;
            IsActive = newsletter.IsActive; 
        }
        public NewsletterSubscriber ToNewsletter()
        {
            return new NewsletterSubscriber
            {
                Email = Email,
                SubscribedAt = SubscribedAt,
                IsActive = IsActive
            };
        }

    }
}
