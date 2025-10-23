using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Layer.Repositories.OrdersItem
{
    public interface IOrdersItemRepository
    {
        void AddOrderItem(Entity orderItem);
        void UpdateOrderItem(Entity orderItem);
        void DeleteOrderItem(Entity orderItem);
        DataCollection<Entity> GetAllOrderItems();
        Entity GetOrderItemById(Guid id);
    }
}
