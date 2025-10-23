using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Layer.Repositories.OrdersItem
{
    public class OdersItemRepository : IOrdersItemRepository
    {
        private readonly IOrganizationService _Service;

        public OdersItemRepository()
        {
            _Service = OrganizationServiceFactory.GetCrmService();
        }
        public void AddOrderItem(Entity orderItem)
        {
            _Service.Create(orderItem);
        }

        public void DeleteOrderItem(Entity orderItem)
        {
            _Service.Delete(orderItem.LogicalName, orderItem.Id);
        }

        public DataCollection<Entity> GetAllOrderItems()
        {
            string fetchXml = @"
        <fetch>
          <entity name='new_ordersline'>
            <attribute name='new_orderslineid' />
            <attribute name='transactioncurrencyid' />
            <attribute name='modifiedon' />
            <attribute name='ownerid' />
            <attribute name='modifiedonbehalfby' />
            <attribute name='new_unitprice' />
            <attribute name='importsequencenumber' />
            <attribute name='timezoneruleversionnumber' />
            <attribute name='new_name' />
            <attribute name='statecode' />
            <attribute name='createdon' />
            <attribute name='createdby' />
            <attribute name='new_menuitem' />
            <attribute name='new_order' />
            <attribute name='overriddencreatedon' />
            <attribute name='exchangerate' />
            <attribute name='owningbusinessunit' />
            <attribute name='modifiedby' />
            <attribute name='createdonbehalfby' />
            <attribute name='statuscode' />
            <attribute name='new_lineamount' />
            <attribute name='new_quantity' />
          </entity>
        </fetch>";

            return _Service.FetchMultiple(fetchXml);
        }

        public Entity GetOrderItemById(Guid orderItemId)
        {
            string fetchXml = $@"
        <fetch top='1'>
          <entity name='new_ordersline'>
            <attribute name='new_orderslineid' />
            <attribute name='transactioncurrencyid' />
            <attribute name='modifiedon' />
            <attribute name='ownerid' />
            <attribute name='modifiedonbehalfby' />
            <attribute name='new_unitprice' />
            <attribute name='importsequencenumber' />
            <attribute name='timezoneruleversionnumber' />
            <attribute name='new_name' />
            <attribute name='statecode' />
            <attribute name='createdon' />
            <attribute name='createdby' />
            <attribute name='new_menuitem' />
            <attribute name='new_order' />
            <attribute name='overriddencreatedon' />
            <attribute name='exchangerate' />
            <attribute name='owningbusinessunit' />
            <attribute name='modifiedby' />
            <attribute name='createdonbehalfby' />
            <attribute name='statuscode' />
            <attribute name='new_lineamount' />
            <attribute name='new_quantity' />
            <filter>
              <condition attribute='new_orderslineid' operator='eq' value='{orderItemId}' />
            </filter>
          </entity>
        </fetch>";

            return _Service.FetchSingle(fetchXml);
        }


        public void UpdateOrderItem(Entity orderItem)
        {
            _Service.Update(orderItem);
        }
    }
}
