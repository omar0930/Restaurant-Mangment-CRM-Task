using Repository.Layer.Repositories.Order;
using Repository.Layer.Repositories.MenuItem;
using Repository.Layer.Repositories.OrdersItem;
using System;

using Unity;
using BusinessLogic.Layer.Services.Order;
using BusinessLogic.Layer.Services.Menu_Item;
using BusinessLogic.Layer.Services.OrderItems;


namespace Restaurant_Mangment
{
    /// <summary>
    /// Specifies the Unity configuration for the main container.
    /// </summary>
    public static class UnityConfig
    {
        #region Unity Container
        private static Lazy<IUnityContainer> container =
          new Lazy<IUnityContainer>(() =>
          {
              var container = new UnityContainer();
              RegisterTypes(container);
              return container;
          });

        /// <summary>
        /// Configured Unity Container.
        /// </summary>
        public static IUnityContainer Container => container.Value;
        #endregion

        /// <summary>
        /// Registers the type mappings with the Unity container.
        /// </summary>
        /// <param name="container">The unity container to configure.</param>
        /// <remarks>
        /// There is no need to register concrete types such as controllers or
        /// API controllers (unless you want to change the defaults), as Unity
        /// allows resolving a concrete type even if it was not previously
        /// registered.
        /// </remarks>
        public static void RegisterTypes(IUnityContainer container)
        {
            // NOTE: To load from web.config uncomment the line below.
            // Make sure to add a Unity.Configuration to the using statements.
            // container.LoadConfiguration();

            // TODO: Register your type's mappings here.
            container.RegisterType<IOrderRepository, OrderRepository>();
            container.RegisterType<IMenuItemRepository, MenuItemRepository>();
            container.RegisterType<IOrdersItemRepository, OdersItemRepository>();
            // Business Logic Layer
            container.RegisterType<IOrderService, OrderService>();
            container.RegisterType<IMenuItemService, MenuItemService>();
            container.RegisterType<IOrderItemsService, OrderItemsService>();

        }
    }
}