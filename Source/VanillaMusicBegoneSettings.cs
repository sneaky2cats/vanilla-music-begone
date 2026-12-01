using Verse;

namespace VanillaMusicBegone
{
    public class VanillaMusicBegoneSettings : ModSettings
    {
        public bool silenceBaseGame = true;
        public bool silenceDlc = true;
        public bool silenceEventMusic = false;
        public bool silenceMenuAndCredits = true;
        public bool tensionForEveryThreat = true;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref silenceBaseGame, "VMB_SilenceBaseGame", true);
            Scribe_Values.Look(ref silenceDlc, "VMB_SilenceDlc", true);
            Scribe_Values.Look(ref silenceEventMusic, "VMB_SilenceEventMusic", false);
            Scribe_Values.Look(ref silenceMenuAndCredits, "VMB_SilenceMenuAndCredits", true);
            Scribe_Values.Look(ref tensionForEveryThreat, "VMB_TensionForEveryThreat", true);
        }
    }
}
