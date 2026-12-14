using System;
using UnityEngine;
using Сurrency;

namespace StrangeGame.Shop
{
    public sealed class CurrencyPurchaseGateway : MonoBehaviour, IPurchaseGateway
    {
        [SerializeField] private InventoryBootstrap _inventorySource;

        public PurchaseResult TryPurchase(ShopItemDefinition item)
        {
            if (item == null || !item.IsValid)
            {
                return PurchaseResult.InvalidItem;
            }

            if (!TryMapCurrency(item.ResourceId, out TypeCurrency currency))
            {
                return PurchaseResult.InvalidItem;
            }

            IInventory inventory = _inventorySource.Inventory;

            if (!inventory.CanAdd(item, 1))
            {
                return PurchaseResult.InventoryFull;
            }

            if (!S_SpendingCurrency.TrySpendCurrency(currency, item.Price))
            {
                return PurchaseResult.NotEnoughResources;
            }

            if (!inventory.TryAdd(item, 1, out _))
            {
                S_SpendingCurrency.AddCurrency(currency, item.Price);
                return PurchaseResult.InventoryFull;
            }

            return PurchaseResult.Success;
        }

        private static bool TryMapCurrency(string resourceId, out TypeCurrency currency)
        {
            if (string.Equals(resourceId, "gold", StringComparison.OrdinalIgnoreCase))
            {
                currency = TypeCurrency.Gold;
                return true;
            }

            if (string.Equals(resourceId, "diamond", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(resourceId, "diamonds", StringComparison.OrdinalIgnoreCase))
            {
                currency = TypeCurrency.Diamond;
                return true;
            }

            currency = default;
            return false;
        }
    }
}
