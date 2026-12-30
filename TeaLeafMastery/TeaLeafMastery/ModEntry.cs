using HarmonyLib;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using SObject = StardewValley.Object;
using StardewValley.TerrainFeatures;
using StardewValley.GameData.Powers;
using System.Collections.Generic;
using System.Linq;





namespace TeaLeafMastery
{
    /// <summary>The mod entry point.</summary>
    internal sealed class ModEntry : Mod
    {

        private IModHelper helper;
        internal static ICustomBushApi? customBushApi { get; private set; }

        /// <summary>The mod entry point, called after the mod is first loaded.</summary>
        /// <param name="helper">Provides simplified APIs for writing mods.</param>
        public override void Entry(IModHelper helper)
        {
            this.helper = helper;

            var harmony = new Harmony(ModManifest.UniqueID);

            harmony.Patch(
                original: AccessTools.Method(typeof(Bush), "inBloom"),
                postfix: new HarmonyMethod(typeof(ModEntry), nameof(inBloom_Postfix))
            );

            helper.Events.GameLoop.GameLaunched += this.OnGameLaunched;
        }

        public static bool hasTeaPowerAny()
        {
            var powersData = Game1.content.Load<Dictionary<string, PowersData>>("Data/Powers");
            if (powersData.TryGetValue("Poplinp.TeaLeafMastery_TeaLeafMastery", out PowersData power))
            {
                var farmers = Game1.getAllFarmers().ToList();
                foreach (var farmer in farmers)
                {
                    if (GameStateQuery.CheckConditions(power.UnlockedCondition, null, farmer)) return true;
                }
                return false;
            }
            return false;
        }

        private static bool inBloom_Postfix(
            bool __result,
            Bush __instance
            )
        {
            
            if (customBushApi?.IsCustomBush(__instance) == true) return __result;

            if (__instance.size.Value != 3 || __result || !hasTeaPowerAny()) return __result;

            Season season = __instance.Location.GetSeason();
            int dayOfMonth = Game1.dayOfMonth;
            bool inBloom = __instance.getAge() >= 20 && dayOfMonth >= 15 && (season != Season.Winter || __instance.IsSheltered());

            if (inBloom && __instance.Location != null && __instance.Location.IsFarm)
            {
                foreach (Farmer allFarmer in Game1.getAllFarmers())
                {
                    allFarmer.autoGenerateActiveDialogueEvent("cropMatured_815");
                }
            }
            return inBloom;
        }

        private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
        {
            customBushApi = helper.ModRegistry.GetApi<ICustomBushApi>("furyx639.CustomBush");
        }




    }
}

