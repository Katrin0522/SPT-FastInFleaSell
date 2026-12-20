using BepInEx;
using BepInEx.Unity.IL2CPP;
using EFT.InventoryLogic;
using EFT.UI;
using FastSellInFlea.Models;
using FastSellInFlea.Patches;
using FastSellInFlea.Utils;
using TMPro;
using UnityEngine;


namespace FastSellInFlea
{
    [BepInPlugin("katrin0522.FastSellInFlea", "Kat.FastSellInFlea", "1.4.0")]
    [BepInDependency("com.sptushonka.core")]
    [BepInDependency("com.tyfon.uifixes", BepInDependency.DependencyFlags.SoftDependency)]
    public class FastSellInFleaPlugin : BasePlugin
    {
        public static bool IsKeySellModeHold;
        public static bool IsKeySellPress;
        
        public static double LastCachePrice;
        public static Item LastCacheItem;
        public static string CachedOriginalText = "";
        public static string CachedNewText = "";
        
        public static TextMeshProUGUI CachedTextButton = null;
        public static SimpleContextMenu MainContextMenu;
        public static Item HoveredItem;
        
        public override void Load()
        {
            SettingsModel.Create(Config);
            LocalizationModel.Create();
            
            new CatchAddOfferClickPatch().Enable();
            new ContextMenuAddOfferViewPatch().Enable();
            new ContextMenuClosePatch().Enable();
            new CatchMainMenuOpenPatch().Enable();
            new GridItemOnPointerEnterPatch().Enable();
            new GridItemOnPointerExitPatch().Enable();
            
            AddComponent<FastSellInput>();
            Log.LogInfo("FastSellInFlea loaded.");
        }

        internal static void ClearContextMenu()
        {
            CachedTextButton = null;
            CachedOriginalText = "";
            CachedNewText = "";
            LastCacheItem = null;
            LastCachePrice = 0;
            MainContextMenu = null;
        }
        
        internal static void UpdateInput()
        {
            IsKeySellModeHold = SettingsModel.Instance.KeyBind.Value.IsPressed();
            IsKeySellPress = SettingsModel.Instance.KeyBindHover.Value.IsDown();
            
            //Updating view for button if it != null
            if (CachedTextButton)
            {
                if (PlayerHelper.FleaIsAvailable())
                {
                    if (IsKeySellModeHold && LastCachePrice > 0)
                    {
                        CachedTextButton.text = $"{CachedNewText} {FleaUtils.FormatPrice(LastCachePrice)}".ToUpper();
                    }
                    else
                    {
                        CachedTextButton.text = CachedOriginalText.ToUpper();
                    }
                }
            }

            //Add offer when hover on item
            if (IsKeySellPress && HoveredItem != null && MainContextMenu == null && PlayerHelper.FleaIsAvailable())
            {
                var item = HoveredItem;
                if (PlayerHelper.Session?.Profile?.Examined(item) == true &&
                    !PlayerHelper.HasRaidStarted() && PlayerHelper.CanBeSelectedAtRagfair(item))
                {
                    FleaUtils.TryGetPrice(item, price =>
                    {
                        if (price > 0 && MainContextMenu == null && PlayerHelper.IsSameItem(HoveredItem, item) &&
                            !PlayerHelper.HasRaidStarted() && PlayerHelper.CanBeSelectedAtRagfair(item))
                        {
                            FleaUtils.TryAddOfferToFlea(item, price);
                        }
                    });
                }
            }
        }
        
    }

    public sealed class FastSellInput : MonoBehaviour
    {
        public FastSellInput(System.IntPtr pointer) : base(pointer) { }

        private void Update() => FastSellInFleaPlugin.UpdateInput();
    }

    /// <summary>
    /// Presets for get and adjust price
    /// </summary>
    public enum AutoFleaPrice
    {
        Minimum,
        Average,
        Maximum
    }
    
    /// <summary>
    /// Types math for adjust price
    /// </summary>
    public enum TypeMathPrice
    {
        Value,
        Percent
    }
}
