using MarathonFileUtils.Sounds.DataStructures;
using NAudio.Effects;
using System.Collections.ObjectModel;

namespace MarathonSoundsPlayer.SoundProperties
{
    public class RandomSoundProperties : EnvironmentalSoundProperties
    {

        public double Period { get; set; }
        public double DeltaPeriod { get; set; }
        public double DeltaPeriodOffset { get; set; }

        public RandomSoundProperties(SoundEngine soundEngine, SoundSlot soundSlot,
            double volume, double deltaVolume, double deltaVolumeOffset,
            double pitch, double deltaPitch, double deltaPitchOffset,
            double pan, double deltaPan, double deltaPanOffset,
            double period, double deltaPeriod, double deltaPeriodOffset,
            ObservableCollection<IAudioEffect> effects) :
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
