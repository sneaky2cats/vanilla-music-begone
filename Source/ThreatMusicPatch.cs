using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaMusicBegone
{
    [HarmonyPatch(typeof(MusicManagerPlay), "get_DangerMusicMode")]
    public static class ThreatMusicPatch
    {
        private static Game cachedGame;
        private static int lastCheckTick = -1;
        private static bool hasThreat;

        [HarmonyPostfix]
        public static void Postfix(ref bool __result)
        {
            // Preserve vanilla danger, the debug override and other mods' positive results.
            if (__result || VanillaMusicBegoneMod.Settings?.tensionForEveryThreat != true
                || Current.Game == null || Find.TickManager == null)
                return;

            int tick = Find.TickManager.TicksGame;
            if (cachedGame != Current.Game || tick < lastCheckTick || tick >= lastCheckTick + 60)
            {
                cachedGame = Current.Game;
                lastCheckTick = tick;
                hasThreat = false;
                // Match vanilla's scope: danger on any loaded map affects music globally.
                foreach (Map map in Find.Maps)
                {
                    if (GenHostility.AnyHostileActiveThreatToPlayer(map))
                    {
                        hasThreat = true;
                        break;
                    }
                }
            }
            __result = hasThreat;
        }
    }
}
