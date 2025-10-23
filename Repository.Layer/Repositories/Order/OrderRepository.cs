using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc.Html;
using System.Web.Services.Description;

namespace Repository.Layer.Repositories.Order
{
    public class OrderRepository : IOrderRepository
    {
        private readonly IOrganizationService _Service;

        public OrderRepository()
        {
            _Service = OrganizationServiceFactory.GetCrmService();
        }
        public void addOrder(Entity entity)
        {
            _Service.Create(entity);
        }

        public void deleteOrder(Entity entity)
        {
            _Service.Delete(entity.LogicalName, entity.Id);
        }



        public Entity getOrderById(Guid orderId)
        {
            string fetchXml = $@"
                <fetch>
                  <entity name='poula_order'>
                    <attribute name='new_totalbeforediscount' />
                    <attribute name='modifiedonbehalfby' />
                    <attribute name='statecode' />
                    <attribute name='new_totalafterdiscount' />
                    <attribute name='new_discountamount' />
                    <attribute name='createdonbehalfby' />
                    <attribute name='transactioncurrencyid' />
                    <attribute name='new_subtotal_date' />
                    <attribute name='new_subtotal' />
                    <attribute name='importsequencenumber' />
                    <attribute name='new_subtotal_state' />
                    <attribute name='owningbusinessunit' />
                    <attribute name='modifiedby' />
                    <attribute name='createdby' />
                    <attribute name='modifiedon' />
                    <attribute name='poula_orderid' />
                    <attribute name='exchangerate' />
                    <attribute name='statuscode' />
                    <attribute name='createdon' />
                    <attribute name='poula_customer' />
                    <attribute name='new_totalquantity' />
                    <attribute name='new_mealtype' />
                    <attribute name='poula_name' />
                    <attribute name='new_discount' />
                    <attribute name='ownerid' />
                    <attribute name='overriddencreatedon' />
                    <filter>
                      <condition attribute='poula_orderid' operator='eq' value='{orderId}' />
                    </filter>
                    <link-entity name='poula_customer' from='poula_customerid' to='poula_customer' link-type='outer' alias='cust_order'>
                      <attribute name='poula_phonenumber' />
                      <attribute name='poula_customerid' />
                      <attribute name='poula_name' />
                    </link-entity>
                  </entity>
                </fetch>";

            return _Service.FetchSingle(fetchXml);
        }

        public DataCollection<Entity> getOrders()
        {
            string fetchXml = @"
                <fetch>
                  <entity name='poula_order'>
                    <attribute name='new_totalbeforediscount' />
                    <attribute name='modifiedonbehalfby' />
                    <attribute name='statecode' />
                    <attribute name='new_totalafterdiscount' />
                    <attribute name='new_discountamount' />
                    <attribute name='createdonbehalfby' />
                    <attribute name='transactioncurrencyid' />
                    <attribute name='new_subtotal_date' />
                    <attribute name='new_subtotal' />
                    <attribute name='importsequencenumber' />
                    <attribute name='new_subtotal_state' />
                    <attribute name='owningbusinessunit' />
                    <attribute name='modifiedby' />
                    <attribute name='createdby' />
                    <attribute name='modifiedon' />
                    <attribute name='poula_orderid' />
                    <attribute name='exchangerate' />
                    <attribute name='statuscode' />
                    <attribute name='createdon' />
                    <attribute name='poula_customer' />
                    <attribute name='new_totalquantity' />
                    <attribute name='new_mealtype' />
                    <attribute name='poula_name' />
                    <attribute name='new_discount' />
                    <attribute name='ownerid' />
                    <attribute name='overriddencreatedon' />
                    
                    <link-entity name='poula_customer' from='poula_customerid' to='poula_customer' link-type='outer' alias='cust_order'>
                      <attribute name='poula_phonenumber' />
                      <attribute name='poula_customerid' />
                      <attribute name='poula_name' />
                    </link-entity>
                  </entity>
                </fetch>";

            return _Service.FetchMultiple(fetchXml);
        }

        public void updateOrder(Entity entity)
        {
            _Service.Update(entity);
        }


    }
}
