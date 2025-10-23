using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Repository.Layer.Repositories.Order
{
    public interface IOrderRepository
    {
        Entity getOrderById(Guid orderId);
        void addOrder(Entity entity);

        void updateOrder(Entity entity);

        void deleteOrder(Entity entity);

        DataCollection<Entity> getOrders();
    }
}
