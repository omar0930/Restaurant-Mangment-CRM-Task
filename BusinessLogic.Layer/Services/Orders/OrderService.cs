using BusinessLogic.Layer.Dtos;
using Microsoft.Xrm.Sdk;
using Repository.Layer.Repositories.MenuItem;
using Repository.Layer.Repositories.Order;
using Repository.Layer.Repositories.OrdersItem;
using System;
using System.Collections.Generic;

namespace BusinessLogic.Layer.Services.Order
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrdersItemRepository _orderItemsRepository;
        private readonly IMenuItemRepository _menuItemRepository;

        public OrderService(
            IOrderRepository orderRepository,
            IOrdersItemRepository orderItemsRepository,
            IMenuItemRepository menuItemRepository)
        {
            _orderRepository = orderRepository;
            _orderItemsRepository = orderItemsRepository;
            _menuItemRepository = menuItemRepository;
        }

        public void AddOrder(OrderDto order)
        {
            try
            {
                Entity newOrder = new Entity("new_order");
                newOrder["new_name"] = order.CustomerName ?? "New Order";
                newOrder["ownerid"] = new EntityReference("systemuser", order.OwnerId);
                newOrder["new_mealtype"] = new OptionSetValue(order.MealType);
                newOrder["new_discount"] = order.Discount;
                newOrder["new_totalafterdiscount"] = new Money(order.TotalAfterDiscount);
                newOrder["transactioncurrencyid"] = new EntityReference("transactioncurrency", order.CurrencyId);
                newOrder["new_subtotal_state"] = order.SubtotalState;
                newOrder["new_subtotal_base"] = new Money(order.SubtotalBase);
                newOrder["statecode"] = new OptionSetValue(order.StateCode);
                newOrder["statuscode"] = new OptionSetValue(order.StatusCode);
                newOrder["createdon"] = order.OrderDate;

                _orderRepository.addOrder(newOrder);
                var orderId = newOrder.Id;

                // Create order items
                foreach (var item in order.OrderItems)
                {
                    Entity newOrderItem = new Entity("new_orderitem");
                    newOrderItem["new_related_order"] = new EntityReference("new_order", orderId);
                    newOrderItem["new_menuitem"] = new EntityReference("new_menuitem", item.MenuItem.Id);
                    newOrderItem["new_quantity"] = item.Quantity;
                    newOrderItem["new_totalprice"] = new Money(item.TotalPrice);
                    _orderItemsRepository.AddOrderItem(newOrderItem);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error while adding order: {ex.Message}");
            }
        }

        public void UpdateOrder(OrderDto order)
        {
            Entity updateEntity = new Entity("new_order")
            {
                Id = order.Id
            };

            updateEntity["new_discount"] = order.Discount;
            updateEntity["new_totalafterdiscount"] = new Money(order.TotalAfterDiscount);
            updateEntity["statuscode"] = new OptionSetValue(order.StatusCode);

            _orderRepository.updateOrder(updateEntity);
        }

        public void DeleteOrder(Guid orderId)
        {
            var order = _orderRepository.getOrderById(orderId);
            _orderRepository.deleteOrder(order);
        }

        public List<OrderDto> GetAllOrders()
        {
            var orders = _orderRepository.getOrders();
            var result = new List<OrderDto>();

            foreach (var item in orders)
            {
                result.Add(new OrderDto
                {
                    Id = item.Id,
                    Discount = item.GetAttributeValue<decimal>("new_discount"),
                    TotalAfterDiscount = item.GetAttributeValue<Money>("new_totalafterdiscount")?.Value ?? 0,
                    StatusCode = item.GetAttributeValue<OptionSetValue>("statuscode")?.Value ?? 0,
                    OrderDate = item.GetAttributeValue<DateTime>("createdon")
                });
            }

            return result;
        }

        public OrderDto GetOrderById(Guid id)
        {
            var order = _orderRepository.getOrderById(id);

            return new OrderDto
            {
                Id = order.Id,
                Discount = order.GetAttributeValue<decimal>("new_discount"),
                TotalAfterDiscount = order.GetAttributeValue<Money>("new_totalafterdiscount")?.Value ?? 0,
                StatusCode = order.GetAttributeValue<OptionSetValue>("statuscode")?.Value ?? 0,
                OrderDate = order.GetAttributeValue<DateTime>("createdon")
            };
        }
    }
}
