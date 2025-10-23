using BusinessLogic.Layer.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Layer.Services.OrderItems
{
    public interface IOrderItemsService
    {
        void AddOrder(OrderDto order);
        List<OrderDto> GetAllOrders();
        OrderDto GetOrderById(Guid id);
        void UpdateOrder(OrderDto order);
        void DeleteOrder(OrderDto order);
    }
}
