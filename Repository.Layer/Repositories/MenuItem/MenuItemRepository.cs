using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Layer.Repositories.MenuItem
{
    public class MenuItemRepository : IMenuItemRepository
    {
        private readonly IOrganizationService _Service;

        public MenuItemRepository()
        {
            _Service = OrganizationServiceFactory.GetCrmService();
        }
        public void addMenuItem(Entity entity)
        {
            _Service.Create(entity);
        }

        public void deleteMenuItem(Entity entity)
        {
            _Service.Delete(entity.LogicalName, entity.Id);
        }



        public DataCollection<Entity> getAllMenuItems()
        {
            string fetchXml = @"
        <fetch>
          <entity name='new_menuitems'>
            <attribute name='new_isavailable' />
            <attribute name='new_namee' />
            <attribute name='new_menuitems' />
            <attribute name='statuscode' />
            <attribute name='ownerid' />
            <attribute name='transactioncurrencyid' />
            <attribute name='overriddencreatedon' />
            <attribute name='modifiedon' />
            <attribute name='new_price' />
            <attribute name='statecode' />
            <attribute name='importsequencenumber' />
            <attribute name='owningbusinessunit' />
            <attribute name='createdon' />
            <attribute name='createdonbehalfby' />
            <attribute name='modifiedby' />
            <attribute name='new_name' />
            <attribute name='modifiedonbehalfby' />
            <attribute name='new_menuitemsid' />
            <attribute name='createdby' />
            <attribute name='exchangerate' />
          </entity>
        </fetch>";

            return _Service.FetchMultiple(fetchXml);
        }



        public Entity getMenuItemById(Guid menuItemId)
        {
            string fetchXml = $@"
        <fetch top='1'>
          <entity name='new_menuitems'>
            <attribute name='new_isavailable' />
            <attribute name='new_namee' />
            <attribute name='new_menuitems' />
            <attribute name='statuscode' />
            <attribute name='ownerid' />
            <attribute name='transactioncurrencyid' />
            <attribute name='overriddencreatedon' />
            <attribute name='modifiedon' />
            <attribute name='new_price' />
            <attribute name='statecode' />
            <attribute name='importsequencenumber' />
            <attribute name='owningbusinessunit' />
            <attribute name='createdon' />
            <attribute name='createdonbehalfby' />
            <attribute name='modifiedby' />
            <attribute name='new_name' />
            <attribute name='modifiedonbehalfby' />
            <attribute name='new_menuitemsid' />
            <attribute name='createdby' />
            <attribute name='exchangerate' />
            <filter>
              <condition attribute='new_menuitemsid' operator='eq' value='{menuItemId}' />
            </filter>
          </entity>
        </fetch>";

            return _Service.FetchSingle(fetchXml);
        }

        public void updateMenuItem(Entity entity)
        {
            _Service.Update(entity);
        }
    }
}
