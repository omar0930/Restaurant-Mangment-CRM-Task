using BusinessLogic.Layer.Services.Menu_Item;
using BusinessLogic.Layer.Services.Order;
using BusinessLogic.Layer.Services.OrderItems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Restaurant_Mangment.Controllers.Orders
{
    public class OrderItemContoller : Controller
    {
        private readonly IMenuItemService _menuItemService;
        private readonly IOrderItemsService _orderItemsService;
        private readonly IOrderService _orderService;
        public OrderItemContoller(IMenuItemService menuItemService, IOrderService orderService, IOrderItemsService orderItemsService)
        {
            _menuItemService = menuItemService;
            _orderService = orderService;
            _orderItemsService = orderItemsService;
        }
        // GET: OrderItemContoller
        public ActionResult Index()
        {
            var allOrdersItems = _orderItemsService.GetAllOrders();
            return View(allOrdersItems);
        }

        // ✅ GET: OrderItem/Details/{id}
        public ActionResult Details(Guid id)
        {
            var order = _orderItemsService.GetOrderById(id);
            if (order == null)
                return HttpNotFound();

            return View(order);
        }

        // ✅  Delete
        [HttpPost]
        public ActionResult Delete(Guid id)
        {
            try
            {
                var order = _orderItemsService.GetOrderById(id);
                if (order != null)
                {
                    _orderItemsService.DeleteOrder(order);
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error deleting order: {ex.Message}";
                return View("Error");
            }
        }


    }
}