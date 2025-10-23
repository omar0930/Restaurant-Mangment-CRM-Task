using BusinessLogic.Layer.Dtos;
using Microsoft.Xrm.Sdk;
using Repository.Layer.Repositories.MenuItem;
using Repository.Layer.Repositories.Order;
using Repository.Layer.Repositories.OrdersItem;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogic.Layer.Services.OrderItems
{
    public class OrderItemsService : IOrderItemsService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrdersItemRepository _orderItemsRepository;
        private readonly IMenuItemRepository _menuItemRepository;

        public OrderItemsService(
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
                // ✅ Create a new order entity in Dynamics 365
                Entity newOrder = new Entity("new_order");

                // 🔹 Set order fields according to the entity names in your CRM form
                newOrder["new_name"] = order.CustomerName ?? "New Order"; // Order Name
                newOrder["ownerid"] = new EntityReference("systemuser", order.OwnerId); // Owner (System User)
                newOrder["new_mealtype"] = new OptionSetValue(order.MealType); // Meal Type (Lunch, Dinner, etc.)
                newOrder["new_discount"] = order.Discount; // Discount %
                newOrder["new_totalafterdiscount"] = new Money(order.TotalAfterDiscount); // Total After Discount
                newOrder["transactioncurrencyid"] = new EntityReference("transactioncurrency", order.CurrencyId); // Currency
                newOrder["new_subtotal_state"] = order.SubtotalState; // Subtotal (State)
                newOrder["new_subtotal_base"] = new Money(order.SubtotalBase); // Subtotal (Base)
                newOrder["statecode"] = new OptionSetValue(order.StateCode); // Status (Active/Inactive)
                newOrder["statuscode"] = new OptionSetValue(order.StatusCode); // Status Reason (Checked Out)
                newOrder["createdon"] = DateTime.UtcNow; // Created Date

                // ✅ Save the order entity
                _orderRepository.addOrder(newOrder);

                // Get the generated order ID
                var orderId = newOrder.Id;

                // ✅ Create related order items (child records)
                foreach (var item in order.OrderItems)
                {
                    Entity newOrderItem = new Entity("new_orderitem");

                    // Set order item attributes based on CRM schema
                    newOrderItem["new_related_order"] = new EntityReference("new_order", orderId); // Parent order reference
                    newOrderItem["new_menuitem"] = new EntityReference("new_menuitem", item.MenuItem.Id); // Menu item lookup
                    newOrderItem["new_quantity"] = item.Quantity; // Quantity
                    newOrderItem["new_totalprice"] = new Money(item.TotalPrice); // Total price for this item

                    // Save the order item
                    _orderItemsRepository.AddOrderItem(newOrderItem);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error while adding order: {ex.Message}");
            }
        }

        public void DeleteOrder(OrderDto order)
        {
            throw new NotImplementedException();
        }

        public List<OrderDto> GetAllOrders()
        {
            try
            {
                var orderEntities = _orderRepository.getOrders();
                List<OrderDto> orders = new List<OrderDto>();

                foreach (var orderEntity in orderEntities)
                {
                    OrderDto orderDto = new OrderDto
                    {
                        Id = orderEntity.Id,
                        CustomerName = orderEntity.Contains("new_name") ? orderEntity["new_name"].ToString() : string.Empty,
                        Discount = orderEntity.Contains("new_discount") ? Convert.ToDecimal(((Money)orderEntity["new_discount"]).Value) : 0,
                        TotalAfterDiscount = orderEntity.Contains("new_totalafterdiscount") ? ((Money)orderEntity["new_totalafterdiscount"]).Value : 0,
                        SubtotalBase = orderEntity.Contains("new_subtotal_base") ? ((Money)orderEntity["new_subtotal_base"]).Value : 0,
                        StateCode = orderEntity.Contains("statecode") ? ((OptionSetValue)orderEntity["statecode"]).Value : 0,
                        StatusCode = orderEntity.Contains("statuscode") ? ((OptionSetValue)orderEntity["statuscode"]).Value : 0,

                        OrderItems = new List<OrderItemDto>()
                    };

                    // ✅ Fetch related order items

                    var relatedItems = _orderItemsRepository.GetAllOrderItems().Where(item =>
                        item.Contains("new_related_order") &&
                        ((EntityReference)item["new_related_order"]).Id == orderEntity.Id);

                    foreach (var itemEntity in relatedItems)
                    {
                        OrderItemDto orderItem = new OrderItemDto
                        {
                            Id = itemEntity.Id,
                            Quantity = itemEntity.Contains("new_quantity") ? Convert.ToInt32(itemEntity["new_quantity"]) : 0,
                            TotalPrice = itemEntity.Contains("new_totalprice") ? ((Money)itemEntity["new_totalprice"]).Value : 0,
                            MenuItem = new MenuItemDto
                            {
                                Id = ((EntityReference)itemEntity["new_menuitem"]).Id,

                            }
                        };
                        orderDto.OrderItems.Add(orderItem);
                    }

                    orders.Add(orderDto);
                }

                return orders;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving orders: {ex.Message}");
            }
        }

        public OrderDto GetOrderById(Guid id)
        {
            throw new NotImplementedException();
        }

        public void UpdateOrder(OrderDto order)
        {
            throw new NotImplementedException();
        }
    }
}
