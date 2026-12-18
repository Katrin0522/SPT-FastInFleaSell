using System.Reflection;
using System.Linq;
using EFT.InventoryLogic;
using EFT.UI;
using FastSellInFlea.Utils;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UIFixesInterop;

namespace FastSellInFlea.Patches
{
    /// <summary>
    /// Patch for redirects while clicking on Add Offer.
    /// If the keybind from config is clicked - it will add quickly offer.
    /// If not, it will show the Add Offer screen.
    /// </summary>
    internal class CatchAddOfferClickPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ItemUiContext), nameof(ItemUiContext.ShowAddOfferWindow), new[] { typeof(Item) });
        }

        [PatchPrefix]
        static bool Prefix(Item __0)
        {
            if (FastSellInFleaPlugin.IsKeySellModeHold)
            {
                var item = __0;
                if (!PlayerHelper.IsSameItem(FastSellInFleaPlugin.LastCacheItem, item) ||
                    !PlayerHelper.CanBeSelectedAtRagfair(item))
                {
                    return true;
                }

                if (FastSellInFleaPlugin.LastCachePrice <= 0)
                {
                    return true;
                }

                if (MultiSelect.Count > 1)
                {
                    var myOffersCountNow = PlayerHelper.Session.RagFair.MyOffersCount;
                    var maxOffersCountNow = PlayerHelper.Session.RagFair.MaxOffersCount;
                    
                    int offersAdded = 0;
                    int offerLimit = maxOffersCountNow - myOffersCountNow;
                    
                    var itemsGrouped = FleaUtils.GroupSimilarItems(MultiSelect.Items);

                    foreach (var itemGrouped in itemsGrouped)
                    {
                        if (offersAdded >= offerLimit)
                            break;
                        
                        if (itemGrouped.All(PlayerHelper.CanBeSelectedAtRagfair))
                        {
                            FleaUtils.TryGetPrice(itemGrouped[0], price =>
                            {
                                if (price <= 0 || offersAdded >= offerLimit ||
                                    !itemGrouped.All(PlayerHelper.CanBeSelectedAtRagfair))
                                    return;
                                
                                offersAdded++;
                                FleaUtils.TryAddOfferToFlea(itemGrouped, price);
                            });
                        }
                    }
                    
                    FastSellInFleaPlugin.ClearContextMenu();
                    return false;
                }
                
                
                FleaUtils.TryAddOfferToFlea(item,
                    FastSellInFleaPlugin.LastCachePrice);
                return false;
            }

            return true;
        }
    }
}
