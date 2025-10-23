using BusinessLogic.Layer.Dtos;
using System;
using System.Collections.Generic;

namespace BusinessLogic.Layer.Services.Menu_Item
{
    public interface IMenuItemService
    {
        void AddMenuItem(MenuItemDto menuItem);
        void UpdateMenuItem(MenuItemDto menuItem);
        void DeleteMenuItem(MenuItemDto menuItem);
        List<MenuItemDto> GetAllMenuItems();
        MenuItemDto GetMenuItemById(Guid id);
    }
}
