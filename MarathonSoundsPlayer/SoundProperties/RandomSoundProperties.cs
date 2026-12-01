using MarathonFileUtils.Sounds.DataStructures;
using NAudio.Effects;
using System.Collections.ObjectModel;

namespace MarathonSoundsPlayer.SoundProperties
{
    public class RandomSoundProperties : EnvironmentalSoundProperties
    {

        public double Frequency_Hz { get; set; }
        public double DeltaFrequency_Hz { get; set; }
        public double DeltaFrequencyOffset_Hz { get; set; }

        public RandomSoundProperties(SoundEngine soundEngine, SoundSlot soundSlot,
            double volume, double deltaVolume, double deltaVolumeOffset,
            double pitch, double deltaPitch, double deltaPitchOffset,
            double pan, double deltaPan, double deltaPanOffset,
            double frequency_Hz, double deltaFrequency_Hz, double deltaFrequencyOffset_Hz,
            ObservableCollection<IAudioEffect> effects) :
            base(soundEngine, soundSlot,
                volume, deltaVolume, deltaVolumeOffset,
                pitch, deltaPitch, deltaPitchOffset,
                pan, deltaPan, deltaPanOffset,
                effects)
        {
            Frequency_Hz = frequency_Hz;
            DeltaFrequency_Hz = deltaFrequency_Hz;
            DeltaFrequencyOffset_Hz = deltaFrequencyOffset_Hz;
        }
    }
}
