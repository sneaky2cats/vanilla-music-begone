using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace VanillaMusicBegone
{
    public class VanillaMusicBegoneMod : Mod
    {
        public static VanillaMusicBegoneSettings Settings { get; private set; }

        public VanillaMusicBegoneMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<VanillaMusicBegoneSettings>();
            new Harmony("zzz.removevanillamusic").PatchAll();
        }

        public override string SettingsCategory()
        {
            return "Vanilla Music Begone";
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            listing.Label("Choose which music to disable.");
            listing.Gap();

            bool changed = false;

            bool before = Settings.silenceBaseGame;
            listing.CheckboxLabeled("Disable base game music", ref Settings.silenceBaseGame,
                "Random-pool songs from the base game.");
            changed |= before != Settings.silenceBaseGame;

            before = Settings.silenceDlc;
            listing.CheckboxLabeled("Disable DLC music", ref Settings.silenceDlc,
                "Random-pool songs from Royalty, Ideology, Biotech, Anomaly and Odyssey.");
            changed |= before != Settings.silenceDlc;

            before = Settings.silenceEventMusic;
            listing.CheckboxLabeled("Disable event music", ref Settings.silenceEventMusic,
                "Anomaly and Odyssey songs played by event/cue sequences.");
            changed |= before != Settings.silenceEventMusic;

            before = Settings.silenceMenuAndCredits;
            listing.CheckboxLabeled("Disable menu and credits music", ref Settings.silenceMenuAndCredits,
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
                if (Current.Root is Root_Play root && ShouldSkip(root.musicManagerPlay?.CurrentSong))
                    root.musicManagerPlay.Stop();
            }
        }

        internal static bool ShouldSkip(SongDef song)
        {
            if (Settings == null || song == null)
                return false;

            string packageId = song.modContentPack != null ? song.modContentPack.PackageId : null;

            if (!song.playOnMap)
                return Settings.silenceMenuAndCredits;

            // Event and cue tracks are identified by their music sequence references.
            if (MusicSelectionPatches.IsEventSong(song))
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
