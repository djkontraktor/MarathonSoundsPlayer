using MarathonFileUtils.Sounds.DataStructures;
using NAudio.Effects;
using System.Collections.ObjectModel;

namespace MarathonSoundsPlayer.SoundProperties
{
    public class EnvironmentalSoundProperties : SoundPropertiesBase
    {

        public SoundSlot SoundSlot { get; set; }
        public double Volume { get; set; }
        public double DeltaVolume { get; set; }
        public double DeltaVolumeOffset { get; set; }
        public double DeltaPitch { get; set; }
        public double DeltaPitchOffset { get; set; }
        public double Pan { get; set; }
        public double DeltaPan { get; set; }
        public double DeltaPanOffset { get; set; }

        public EnvironmentalSoundProperties(SoundEngine soundEngine, SoundSlot soundSlot,
            double volume, double deltaVolume, double deltaVolumeOffset,
            double pitch, double deltaPitch, double deltaPitchOffset,
            double pan, double deltaPan, double deltaPanOffset,
            ObservableCollection<IAudioEffect> effects) :
            base(soundEngine, pitch, effects)
        {
            SoundSlot = soundSlot;
            Volume = volume;
            DeltaVolume = deltaVolume;
            DeltaVolumeOffset = deltaVolumeOffset;
            DeltaPitch = deltaPitch;
            DeltaPitchOffset = deltaPitchOffset;
            Pan = pan;
            DeltaPan = deltaPan;
            DeltaPanOffset = deltaPanOffset;
        }
    }
}
