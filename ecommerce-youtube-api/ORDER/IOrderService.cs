using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using COMMON.HELPERS;
using DTO;

namespace ORDER
{
    public interface IOrderService
    {
        public Task<ApiResponse<IEnumerable<OrderDto>>> GetAllOrdersAsync(int page,int take);
        public Task<ApiResponse<OrderDto>> GetOrderByIdAsync(int id);
        public Task<ApiResponse<OrderDto>> CreateOrderAsync(OrderDto order); 
        public Task<ApiResponse<OrderDto>> DeleteOrderAsync(int id);
    }
}
