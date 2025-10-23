using BusinessLogic.Layer.Dtos;
using System;
using System.Collections.Generic;

namespace BusinessLogic.Layer.Services.Order
{
    public interface IOrderService
    {
        void AddOrder(OrderDto order);
        void UpdateOrder(OrderDto order);
        void DeleteOrder(Guid orderId);
        List<OrderDto> GetAllOrders();
        OrderDto GetOrderById(Guid id);
    }
}
