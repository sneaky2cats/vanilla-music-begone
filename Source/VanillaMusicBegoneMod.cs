using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace VanillaMusicBegone
{
    public class VanillaMusicBegoneMod : Mod
    {
        private const string SilentClipPath = "Songs/Silence/Silence";

        public static VanillaMusicBegoneMod Instance { get; private set; }
        public static VanillaMusicBegoneSettings Settings { get; private set; }

        // Only songs we have actually silenced are in here. Leaving other defs untouched
        // keeps us from fighting other music mods that swap clips on their own.
        private static readonly Dictionary<SongDef, AudioClip> originalClips =
            new Dictionary<SongDef, AudioClip>();

        public VanillaMusicBegoneMod(ModContentPack content) : base(content)
        {
            Instance = this;
            Settings = GetSettings<VanillaMusicBegoneSettings>();
            new Harmony("zzz.removevanillamusic").PatchAll();

            // SongDef.clip is resolved by SongDef.ResolveReferences through LongEventHandler.
            // Defer once so our Apply runs after those queued resolves.
            LongEventHandler.ExecuteWhenFinished(
                () => LongEventHandler.ExecuteWhenFinished(Apply));
        }

        public override string SettingsCategory()
        {
            return "Vanilla Music Begone";
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            listing.Label("Selected vanilla songs are replaced with a silent audio clip. The songs themselves are left in place.");
            listing.Gap();

            bool changed = false;

            bool before = Settings.silenceBaseGame;
            listing.CheckboxLabeled("Silence base game music", ref Settings.silenceBaseGame,
                "Random-pool songs from the base game.");
            changed |= before != Settings.silenceBaseGame;

            before = Settings.silenceDlc;
            listing.CheckboxLabeled("Silence DLC music", ref Settings.silenceDlc,
                "Random-pool songs from Royalty, Ideology, Biotech, Anomaly and Odyssey.");
            changed |= before != Settings.silenceDlc;

            before = Settings.silenceEventMusic;
            listing.CheckboxLabeled("Silence event music", ref Settings.silenceEventMusic,
                "Anomaly and Odyssey songs played by event/cue sequences.");
            changed |= before != Settings.silenceEventMusic;

            before = Settings.silenceMenuAndCredits;
            listing.CheckboxLabeled("Silence menu and credits music", ref Settings.silenceMenuAndCredits,
                "Main menu and end-credits songs. Turn off if another music mod should provide the menu song.");
            changed |= before != Settings.silenceMenuAndCredits;

            listing.Gap();
            before = Settings.tensionForEveryThreat;
            listing.CheckboxLabeled("Play tension songs in every threat", ref Settings.tensionForEveryThreat,
                "Use tension music whenever RimWorld detects an active hostile threat, including small raids and mad animals. Does not change the storyteller danger rating. Dormant or disabled threats do not count.");
            changed |= before != Settings.tensionForEveryThreat;

            listing.End();

            if (changed)
            {
                Settings.Write();
                Apply();
            }
        }

        public static void Apply()
        {
            if (Settings == null)
                return;

            AudioClip silent = ContentFinder<AudioClip>.Get(SilentClipPath, false);
            if (silent == null)
            {
                Log.Warning("[Vanilla Music Begone] Silent clip not found at " + SilentClipPath + ". Music was not changed.");
                return;
            }

            foreach (SongDef song in DefDatabase<SongDef>.AllDefs)
            {
                if (song == null)
                    continue;

                if (ShouldSilence(song))
                {
                    if (!originalClips.ContainsKey(song))
                    {
                        AudioClip original = song.clip;
                        if (original == null)
                            original = ContentFinder<AudioClip>.Get(song.clipPath, false);
                        originalClips[song] = original;
                    }
                    song.clip = silent;
                }
                else if (originalClips.TryGetValue(song, out AudioClip original))
                {
                    song.clip = original;
                    originalClips.Remove(song);
                }
            }

            // Find.MusicManagerPlay casts Current.Root to Root_Play, which throws on the
            // entry screen. Only touch the manager when a play session is actually active.
            Root_Play rootPlay = Current.Root as Root_Play;
            if (rootPlay != null)
            {
                MusicManagerPlay manager = rootPlay.musicManagerPlay;
                if (manager != null && manager.CurrentSong != null && ShouldSilence(manager.CurrentSong))
                    manager.ForceFadeoutAndSilenceFor(1f, 1f, true);
            }
        }

        private static bool ShouldSilence(SongDef song)
        {
            if (Settings == null || song == null)
                return false;

            if (!song.playOnMap)
                return Settings.silenceMenuAndCredits;

            string packageId = song.modContentPack != null ? song.modContentPack.PackageId : null;

            // Event/cue songs are the commonality=0 songs referenced by MusicSequenceDefs.
            if (song.commonality <= 0f)
                return IsOfficialDlc(packageId) && Settings.silenceEventMusic;

            // Random-pool music from the base game or from official DLCs.
            if (packageId == ModContentPack.CoreModPackageId)
                return Settings.silenceBaseGame;
            if (IsOfficialDlc(packageId))
                return Settings.silenceDlc;

            return false;
        }

        private static bool IsOfficialDlc(string packageId)
        {
            return packageId == ModContentPack.RoyaltyModPackageId
                || packageId == ModContentPack.IdeologyModPackageId
                || packageId == ModContentPack.BiotechModPackageId
                || packageId == ModContentPack.AnomalyModPackageId
                || packageId == ModContentPack.OdysseyModPackageId;
        }
    }
}
