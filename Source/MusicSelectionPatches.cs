using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace VanillaMusicBegone
{
    internal static class MusicSelectionPatches
    {
        private static HashSet<SongDef> eventSongs;
        private static readonly MethodInfo MusicManagerEnabled =
            AccessTools.Method("MusicManager.SongDef_Extensions:Enabled");

        internal static bool IsEventSong(SongDef song)
        {
            if (eventSongs == null)
            {
                eventSongs = new HashSet<SongDef>();
                foreach (MusicSequenceDef sequence in DefDatabase<MusicSequenceDef>.AllDefs)
                {
                    if (sequence.song != null)
                        eventSongs.Add(sequence.song);
                    if (sequence.songs != null)
                        eventSongs.UnionWith(sequence.songs);
                }
            }
            return eventSongs.Contains(song);
        }

        private static bool CanPlay(SongDef song)
        {
            return song != null && !VanillaMusicBegoneMod.ShouldSkip(song)
                && (MusicManagerEnabled == null || (bool)MusicManagerEnabled.Invoke(null, new object[] { song }));
        }

        private static bool HasPlayableSong(MusicSequenceDef sequence)
        {
            return sequence == null || (sequence.song != null ? CanPlay(sequence.song)
                : sequence.songs != null && sequence.songs.Any(CanPlay));
        }

        [HarmonyPatch(typeof(MusicManagerPlay), "AppropriateNow")]
        private static class NormalEligibility
        {
            private static void Postfix(SongDef song, ref bool __result)
            {
                __result = __result && !VanillaMusicBegoneMod.ShouldSkip(song);
            }
        }

        [HarmonyPatch(typeof(MusicManagerPlay), "ChooseNextSong")]
        private static class EmptyPool
        {
            private static readonly Func<MusicManagerPlay, SongDef, bool> AppropriateNow =
                AccessTools.MethodDelegate<Func<MusicManagerPlay, SongDef, bool>>(
                    AccessTools.Method(typeof(MusicManagerPlay), "AppropriateNow"));

            [HarmonyPriority(Priority.First)]
            private static bool Prefix(MusicManagerPlay __instance, Queue<SongDef> ___recentSongs, ref SongDef __result)
            {
                while (___recentSongs.Count > 7)
                    ___recentSongs.Dequeue();

                if (HasCandidate(__instance))
                    return true;

                ___recentSongs.Clear();
                if (HasCandidate(__instance))
                    return true;

                __result = null;
                return false;
            }

            private static bool HasCandidate(MusicManagerPlay player)
            {
                return DefDatabase<SongDef>.AllDefs.Any(song => AppropriateNow(player, song));
            }
        }

        [HarmonyPatch]
        private static class SequenceTransition
        {
            private static IEnumerable<MethodBase> TargetMethods()
            {
                return AccessTools.GetTypesFromAssembly(typeof(MusicTransition).Assembly)
                    .Where(type => typeof(MusicTransition).IsAssignableFrom(type))
                    .Select(type => AccessTools.DeclaredMethod(type, nameof(MusicTransition.IsTransitionSatisfied)))
                    .Where(method => method != null && !method.IsAbstract);
            }

            private static void Postfix(MusicTransition __instance, ref bool __result)
            {
                __result = __result && HasPlayableSong(__instance.def.sequence);
            }
        }

        [HarmonyPatch(typeof(MusicManagerPlay), "StartSequence")]
        private static class StartSequence
        {
            private static bool Prefix(MusicManagerPlay __instance, MusicSequenceDef def)
            {
                if (HasPlayableSong(def))
                    return true;

                __instance.Stop();
                return false;
            }
        }

        [HarmonyPatch(typeof(MusicManagerPlay), "PlayNextSongInSequence")]
        private static class ContinueSequence
        {
            [HarmonyPriority(Priority.First)]
            private static bool Prefix(MusicManagerPlay __instance)
            {
                if (__instance.MusicSequenceWorker == null || HasPlayableSong(__instance.MusicSequenceWorker.def))
                    return true;

                __instance.Stop();
                return false;
            }
        }

        // UpdateFadeout sets Sequence after calling PlayNextSongInSequence.
        // Restore Normal if that call stopped an entirely blocked sequence.
        [HarmonyPatch(typeof(MusicManagerPlay), "UpdateFadeout")]
        private static class FinishSequenceFade
        {
            private static void Postfix(MusicManagerPlay __instance, ref MusicManagerPlay.MusicManagerState ___state)
            {
                if (___state == MusicManagerPlay.MusicManagerState.Sequence && __instance.MusicSequenceWorker == null)
                    ___state = MusicManagerPlay.MusicManagerState.Normal;
            }
        }

        [HarmonyPatch(typeof(MusicSequenceWorker), nameof(MusicSequenceWorker.SelectSong))]
        private static class SequenceSelection
        {
            private static void Postfix(MusicSequenceWorker __instance, ref SongDef __result)
            {
                if (!VanillaMusicBegoneMod.ShouldSkip(__result))
                    return;

                __result = __instance.def.songs?.Where(CanPlay).RandomElementWithFallback();
            }
        }

        [HarmonyPatch(typeof(MusicManagerPlay), "PlaySong")]
        private static class Playback
        {
            [HarmonyPriority(Priority.First)]
            private static bool Prefix(MusicManagerPlay __instance, SongDef song, bool forced)
            {
                if (song != null && !VanillaMusicBegoneMod.ShouldSkip(song))
                    return true;

                if (!forced)
                    __instance.ScheduleNewSong();

                return false;
            }
        }

        [HarmonyPatch(typeof(MusicManagerEntry), nameof(MusicManagerEntry.MusicManagerEntryUpdate))]
        private static class MenuPlayback
        {
            private static bool Prefix(AudioSource ___audioSource)
            {
                if (!VanillaMusicBegoneMod.ShouldSkip(SongDefOf.EntrySong))
                    return true;

                if (___audioSource != null && ___audioSource.isPlaying)
                    ___audioSource.Stop();

                return false;
            }
        }
    }
}
