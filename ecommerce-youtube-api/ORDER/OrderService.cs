using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using COMMON.ENUMS;
using COMMON.HELPERS;
using DAL;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace ORDER
{
    public class OrderService : IOrderService
    {
        private readonly EcommerceYoutubeContext _context;

        public OrderService(EcommerceYoutubeContext context)
        {
            _context = context;
        }
        private async Task<DAL.Order> FindOrderDb(int id)
        {
            DAL.Order order = await _context.Orders.Where(x => x.OrderId == id).FirstOrDefaultAsync();
            return order;
        }
        private async Task<DAL.User> FindUserDb(string email)
        {
            DAL.User user = await _context.Users.Where(x => x.Email == email).FirstOrDefaultAsync();
            return user;
        }
        public async Task<ApiResponse<IEnumerable<OrderDto>>> GetAllOrdersAsync(int page,int take)
        {
            try
            {
                int from = (page - 1) * take;
                var query = _context.Orders
                    .Include(o => o.OrderItems)
                    .Include(o => o.User)
                    .AsQueryable();
                int count = await query.CountAsync();
                var orders = await query
                    .Skip(from).Take(take)
                    .AsNoTracking()
                    .ToListAsync();
                if (!orders.Any())
                    return new ApiResponse<IEnumerable<OrderDto>>(null, ResponseStatusCode.NoContent, "");
                var result = orders.Select(x => new OrderDto(x)).ToList();
                return new ApiResponse<IEnumerable<OrderDto>>(result, ResponseStatusCode.Success, count, "Orders retrieved successfully");
                //return new ApiResponse<IEnumerable<OrderDto>>(result , 200, 5, "Orders retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<OrderDto>>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }
        public async Task<ApiResponse<OrderDto>> GetOrderByIdAsync(int id)
        {
            if (id <= 0)
                return new ApiResponse<OrderDto>(null, ResponseStatusCode.BadRequest, "");
            var order = await _context.Orders.Include(o => o.OrderItems).Where(o => o.OrderId == id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (order == null)
                return new ApiResponse<OrderDto>(null, ResponseStatusCode.NoContent, "Order not found");
            return new ApiResponse<OrderDto>(new OrderDto(order), ResponseStatusCode.Success, "Order retrieved successfully");
        }

        public async Task<ApiResponse<OrderDto>> CreateOrderAsync(OrderDto orderDto)
        {
            if (orderDto is null)
                return new ApiResponse<OrderDto>(null, ResponseStatusCode.BadRequest, "Order data cannot be null");
            if (orderDto.OrderItems == null || !orderDto.OrderItems.Any())
                return new ApiResponse<OrderDto>(null, ResponseStatusCode.BadRequest, "Order must contain at least one item");
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var user = orderDto.User.ToUser();
                if (user != null)
                {
                    var userToAdd = await FindUserDb(user.Email);
                    if (userToAdd is null)
                    {
                        _context.Users.Add(user);
                        await _context.SaveChangesAsync();

                    }
                    else
                    {
                        user = userToAdd;
                    }
                }
                var orderToAdd = orderDto.ToOrder();
                orderToAdd.UserId = user.UserId;
                _context.Orders.Add(orderToAdd);
                await _context.SaveChangesAsync();
                // Ajouter des OrderItems
                if (orderDto.OrderItems != null)
                {
                    foreach (var item in orderDto.OrderItems)
                    {
                        var orderItem = new OrderItem
                        { 

                            OrderId = orderToAdd.OrderId,
                            ProductId = item.ProductId,
                            Quantity = item.Quantity,
                            Price = item.Price,
                            DiscountAmount = item.DiscountAmount,
                            Size = item.Size,
                            Color = item.Color
                        };
                        await _context.OrderItems.AddAsync(orderItem);
                    }
                }
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return new ApiResponse<OrderDto>(new OrderDto(orderToAdd), ResponseStatusCode.Success, "Order created successfully");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<OrderDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
            
        }

        public async Task<ApiResponse<OrderDto>> DeleteOrderAsync(int id)
        {
            if (id <= 0)
                return new ApiResponse<OrderDto>(null, ResponseStatusCode.BadRequest, "");
            var orderToDelete = await FindOrderDb(id);
            if (orderToDelete == null)
                return new ApiResponse<OrderDto>(null, ResponseStatusCode.BadRequest, "");
            _context.Entry(orderToDelete).State = EntityState.Deleted;
            await _context.SaveChangesAsync();
            return new ApiResponse<OrderDto>(null, ResponseStatusCode.Success, "Order deleted successfully");
        }
    }
}
