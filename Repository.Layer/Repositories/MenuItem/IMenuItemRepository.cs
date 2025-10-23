using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Layer.Repositories.MenuItem
{
    public interface IMenuItemRepository
    {
        DataCollection<Entity> getAllMenuItems();

        Entity getMenuItemById(Guid menuItemId);

        void addMenuItem(Entity entity);

        void updateMenuItem(Entity entity);

        void deleteMenuItem(Entity entity);
    }
}
