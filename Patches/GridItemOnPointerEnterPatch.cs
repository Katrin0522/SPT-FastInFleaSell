using System.Reflection;
using EFT.UI.DragAndDrop;
using FastSellInFlea.Utils;
using SPTushonka.Reflection.Patching;

namespace FastSellInFlea.Patches
{
    internal class GridItemOnPointerEnterPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() => typeof(GridItemView).GetMethod(nameof(GridItemView.OnPointerEnter), BindingFlags.Instance | BindingFlags.Public);

        [PatchPrefix]
        static void Prefix(GridItemView __instance)
        {
            FastSellInFleaPlugin.HoveredItem = __instance.Item;
        }
    }
    
    internal class GridItemOnPointerExitPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() => typeof(GridItemView).GetMethod(nameof(GridItemView.OnPointerExit), BindingFlags.Instance | BindingFlags.Public);

        [PatchPrefix]
        static void Prefix(GridItemView __instance)
        {
            if (PlayerHelper.IsSameItem(FastSellInFleaPlugin.HoveredItem, __instance.Item))
                FastSellInFleaPlugin.HoveredItem = null;
        }
    }
}
