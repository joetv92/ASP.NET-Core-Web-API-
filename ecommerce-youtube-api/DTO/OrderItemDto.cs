using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using static Azure.Core.HttpHeader;

namespace DTO
{
    public class OrderItemDto
    {
        public int OrderItemId { get; set; }

        public int OrderId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public decimal Price { get; set; }

        public decimal? DiscountAmount { get; set; }

        public string Size { get; set; }

        public string Color { get; set; }

        public OrderItemDto()
        {

        }
        public OrderItemDto(OrderItem orderItem)
        {
            if (orderItem == null)
                return;

            OrderItemId = orderItem.OrderItemId; 
            OrderId = orderItem.OrderId;
            ProductId = orderItem.ProductId;
            Quantity = orderItem.Quantity;
            Price = orderItem.Price;
            DiscountAmount = orderItem.DiscountAmount;
            Size = orderItem.Size;
            Color = orderItem.Color;  
        }
        public OrderItem ToOrderItem()
        {
            return new OrderItem
            {
                OrderId = OrderId,
                ProductId = ProductId,
                Quantity = Quantity,
                Price = Price,
                DiscountAmount = DiscountAmount,
                Size = Size,
                Color = Color
            };
        }
    }
}
