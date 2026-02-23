using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Play.Common;
using Play.Inventory.Srevice.Clients;
using Play.Inventory.Srevice.Dtos;
using Play.Inventory.Srevice.Entities;

namespace Play.Inventory.Srevice.Controllers
{
    [ApiController]
    [Route("items")]
    public class ItemsControllers : ControllerBase
    {
        private readonly IRepository<InventoryItem> iventoryItemsRepository;
        private readonly IRepository<CatalogItem> catalogItemsRepository;
        public ItemsControllers(IRepository<InventoryItem> iventoryItemsRepository,   IRepository<CatalogItem> catalogItemsRepository)
        {
            this.iventoryItemsRepository = iventoryItemsRepository;
            this.catalogItemsRepository = catalogItemsRepository;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InventoryItemDto>>> GetAsync(Guid userId)
        {
            if (userId == Guid.Empty)
            {
                return BadRequest();
            }

           
            var inventoryItemEntities = await iventoryItemsRepository.GetAllAsync(item => item.UserId == userId);
            var itemIds= inventoryItemEntities.Select(item => item.CatalogItemId);
            var catalogItemEntites= await catalogItemsRepository.GetAllAsync(item => itemIds.Contains(item.Id));

            var InventoryItemDtos = inventoryItemEntities.Select(inventoryItem =>
            {
                var catalogItem = catalogItemEntites.Single(catalogItem => catalogItem.Id == inventoryItem.CatalogItemId);
                return inventoryItem.AsDto(catalogItem.Name, catalogItem.Description);

            });
            return Ok(InventoryItemDtos);
        }
        [HttpPost]
        public async Task<ActionResult> PostAsync(GrantItemsDto grantItemsDto)
        {
            var InventoryItem = await iventoryItemsRepository.GetAsync(
                item => item.UserId == grantItemsDto.UserId && item.CatalogItemId == grantItemsDto.CatalogItemId);

            if (InventoryItem == null)
            {
                InventoryItem = new InventoryItem
                {
                    CatalogItemId = grantItemsDto.CatalogItemId,
                    UserId = grantItemsDto.UserId,
                    Quantity = grantItemsDto.Quantity,
                    AcquiredDate = DateTimeOffset.UtcNow
                };
                await iventoryItemsRepository.CreateAsync(InventoryItem);
            }
            else
            {
                InventoryItem.Quantity += grantItemsDto.Quantity;
                await iventoryItemsRepository.UpdateAsync(InventoryItem);
            }
            return Ok();
        }
    }
}