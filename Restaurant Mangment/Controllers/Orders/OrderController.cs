using BusinessLogic.Layer.Dtos;
using BusinessLogic.Layer.Services.Menu_Item;
using BusinessLogic.Layer.Services.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Restaurant_Mangment.Controllers.Orders
{
    public class OrderController : Controller
    {

        private readonly IOrderService _orderService;
        private readonly IMenuItemService _menuItemService;
        public OrderController(IOrderService orderService, IMenuItemService menuItemService)
        {
            _orderService = orderService;
            _menuItemService = menuItemService;
        }
        // GET: Order
        public ActionResult Index()
        {
            var order = _orderService.GetAllOrders();
            return View(order);
        }
        //  GET: Order/Create
        public ActionResult Create()
        {
            // Load menu items for dropdowns
            var menuItems = _menuItemService.GetAllMenuItems();
            ViewBag.MenuItems = new SelectList(menuItems, "Id", "Name");
            return View();
        }

        //  POST: Order/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(OrderDto order)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    order.OrderDate = DateTime.UtcNow;
                    _orderService.AddOrder(order);
                    TempData["Success"] = "Order created successfully!";
                    return RedirectToAction("Index");
                }

                ViewBag.MenuItems = new SelectList(_menuItemService.GetAllMenuItems(), "Id", "Name");
                return View(order);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error while creating order: {ex.Message}";
                ViewBag.MenuItems = new SelectList(_menuItemService.GetAllMenuItems(), "Id", "Name");
                return View(order);
            }
        }

        //  GET: Order/Details/{id}
        public ActionResult Details(Guid id)
        {
            var order = _orderService.GetOrderById(id);
            if (order == null)
                return HttpNotFound();

            return View(order);
        }

        //  POST: Order/Delete/{id}
        [HttpPost]
        public ActionResult Delete(Guid id)
        {
            try
            {
                _orderService.DeleteOrder(id);
                TempData["Success"] = "Order deleted successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error deleting order: {ex.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}