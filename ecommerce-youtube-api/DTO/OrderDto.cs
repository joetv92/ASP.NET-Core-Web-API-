using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace DTO
{
    public class OrderDto
    {

        public int OrderId { get; set; }

        public int? UserId { get; set; } 

        public decimal Subtotal { get; set; }

        public decimal? ShippingCost { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; }

        public DateTime? OrderDate { get; set; } 
        public IList<OrderItemDto> OrderItems { get; set; }
        public UserDto User { get; set; }
        public OrderDto()
        {

        }
        public OrderDto(Order order)
        {
            if (order == null)
                return;

            OrderId = order.OrderId;
            UserId = order.UserId;
            Subtotal = order.Subtotal;
            ShippingCost = order.ShippingCost;
            TotalAmount = order.TotalAmount;
            Status = order.Status;
            OrderDate = order.OrderDate;
            User = (order.User != null) ? new UserDto(order.User) : null;
            OrderItems = order.OrderItems?.Select(o => new OrderItemDto(o)).ToList();
        }
        public Order ToOrder()
        {
            return new Order
            {
                UserId = UserId,
                Subtotal = Subtotal,
                ShippingCost = ShippingCost,
                TotalAmount = TotalAmount,
                Status = Status,
                OrderDate = OrderDate
            };
        }

    }
}
