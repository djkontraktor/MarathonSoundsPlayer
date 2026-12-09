using MarathonFileUtils.Sounds.DataStructures;
using MarathonSoundsPlayer.EffectsExtended;
using System.Collections.ObjectModel;

namespace MarathonSoundsPlayer.SoundProperties
{
    public class RandomSoundProperties : AmbientSoundProperties
    {

        public float Period { get; set; }
        public float DeltaPeriod { get; set; }
        public float DeltaPeriodOffset { get; set; }

        public RandomSoundProperties(SoundEngine soundEngine, SoundSlot soundSlot,
            float volume, float deltaVolume, float deltaVolumeOffset,
            float pitch, float deltaPitch, float deltaPitchOffset,
            float pan, float deltaPan, float deltaPanOffset,
            float period, float deltaPeriod, float deltaPeriodOffset,
            ObservableCollection<ObservableAudioEffect> effects) :
            base(soundEngine, soundSlot,
                volume, deltaVolume, deltaVolumeOffset,
                pitch, deltaPitch, deltaPitchOffset,
                pan, deltaPan, deltaPanOffset,
                effects)
        {
            Period = period;
            DeltaPeriod = deltaPeriod;
            DeltaPeriodOffset = deltaPeriodOffset;
        }
    }
}
