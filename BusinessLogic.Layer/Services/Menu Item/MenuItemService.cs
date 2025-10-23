using BusinessLogic.Layer.Dtos;
using Microsoft.Xrm.Sdk;
using Repository.Layer.Repositories.MenuItem;
using System;
using System.Collections.Generic;

namespace BusinessLogic.Layer.Services.Menu_Item
{
    public class MenuItemService : IMenuItemService
    {
        private readonly IMenuItemRepository _menuItemRepository;

        public MenuItemService(IMenuItemRepository menuItemRepository)
        {
            _menuItemRepository = menuItemRepository;
        }

        public void AddMenuItem(MenuItemDto menuItem)
        {
            Entity newMenuItem = new Entity("new_menuitem");
            newMenuItem["poula_name"] = menuItem.Description;
            newMenuItem["new_mealtype"] = menuItem.ItemName;
            newMenuItem["new_totalafterdiscount"] = new Money(menuItem.Price);
            newMenuItem["statuscode"] = new OptionSetValue(menuItem.ItemStatus ?? 1);
            _menuItemRepository.addMenuItem(newMenuItem);
        }

        public void DeleteMenuItem(MenuItemDto menuItem)
        {
            var menuItemEntity = _menuItemRepository.getMenuItemById(menuItem.Id);
            _menuItemRepository.deleteMenuItem(menuItemEntity);
        }

        public List<MenuItemDto> GetAllMenuItems()
        {
            var menuItems = _menuItemRepository.getAllMenuItems();
            var result = new List<MenuItemDto>();

            foreach (var item in menuItems)
            {
                result.Add(new MenuItemDto
                {
                    Id = item.Id,
                    Description = item.GetAttributeValue<string>("poula_name"),
                    ItemName = item.GetAttributeValue<string>("new_mealtype"),
                    ItemStatus = item.GetAttributeValue<OptionSetValue>("statuscode")?.Value,
                    Price = item.GetAttributeValue<Money>("new_totalafterdiscount")?.Value ?? 0
                });
            }

            return result;
        }

        public MenuItemDto GetMenuItemById(Guid id)
        {
            var menuItem = _menuItemRepository.getMenuItemById(id);
            return new MenuItemDto
            {
                Id = menuItem.Id,
                Description = menuItem.GetAttributeValue<string>("poula_name"),
                ItemName = menuItem.GetAttributeValue<string>("new_mealtype"),
                ItemStatus = menuItem.GetAttributeValue<OptionSetValue>("statuscode")?.Value,
                Price = menuItem.GetAttributeValue<Money>("new_totalafterdiscount")?.Value ?? 0
            };
        }

        public void UpdateMenuItem(MenuItemDto menuItem)
        {
            Entity entity = new Entity("new_menuitem")
            {
                Id = menuItem.Id
            };

            entity["poula_name"] = menuItem.Description;
            entity["new_mealtype"] = menuItem.ItemName;
            entity["new_totalafterdiscount"] = new Money(menuItem.Price);
            entity["statuscode"] = new OptionSetValue(menuItem.ItemStatus ?? 1);

            _menuItemRepository.updateMenuItem(entity);
        }
    }
}
