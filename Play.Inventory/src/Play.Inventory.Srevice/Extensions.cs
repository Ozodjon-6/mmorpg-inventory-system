using Play.Inventory.Srevice.Dtos;
using Play.Inventory.Srevice.Entities;

namespace Play.Inventory.Srevice
{
    public static class Extensions
    {
        public static InventoryItemDto AsDto(this InventoryItem item,string name, string description)
        {
            return  new InventoryItemDto(item.CatalogItemId,name, description, item.Quantity, item.AcquiredDate);
        }
    }
}