using System;
using Sound = SoundEnviorementManager.DefaultSounds;

namespace RideSafe.Module01
{
    /// <summary>
    /// Adaptador de <see cref="ISfxPlayer"/> al <see cref="SoundEnviorementManager"/> del proyecto
    /// (plan de la revisión del 24-11, T6c): sin manager nuevo. Cada cue es una entrada de
    /// <see cref="SoundEnviorementManager.DefaultSounds"/>, y su clip y volumen viven en un
    /// <c>SO_DataSound_M1_*</c> de Resources.
    /// </summary>
    public sealed class SoundSystemSfxPlayer : ISfxPlayer
    {
        public static Sound SoundFor(Module01Cue cue)
        {
            switch (cue)
            {
                case Module01Cue.UiSelect: return Sound.M1_UiSelect;
                case Module01Cue.FocusStable: return Sound.M1_FocusStable;
                case Module01Cue.InspectionOpen: return Sound.M1_InspectionOpen;
                case Module01Cue.Registered: return Sound.M1_Registered;
                case Module01Cue.ItemAdded: return Sound.M1_ItemAdded;
                case Module01Cue.ItemRemoved: return Sound.M1_ItemRemoved;
                case Module01Cue.SectionTransition: return Sound.M1_SectionTransition;
                case Module01Cue.ModuleComplete: return Sound.M1_ModuleComplete;
                default: throw new ArgumentOutOfRangeException(nameof(cue), cue, null);
            }
        }

        public void Play(Module01Cue cue) => SoundEnviorementManager.PlayAudio(SoundFor(cue));
    }
}
