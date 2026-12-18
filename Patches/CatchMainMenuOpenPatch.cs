using System.Reflection;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace FastSellInFlea.Patches
{
    /// <summary>
    /// Patch for catching the main context menu object
    /// </summary>
    public class CatchMainMenuOpenPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ItemUiContext), nameof(ItemUiContext.ShowContextMenu));
        }

        [PatchPrefix]
        public static void Prefix(ItemUiContext __instance, ItemContext __0)
        {
            FastSellInFleaPlugin.ClearContextMenu();
            FastSellInFleaPlugin.MainContextMenu = __instance.ContextMenu;
            FastSellInFleaPlugin.LastCacheItem = __0?.Item;
        }
    }
}
