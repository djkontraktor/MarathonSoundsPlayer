using MarathonFileUtils.Sounds.DataStructures;
using MarathonSoundsPlayer.EffectsExtended;
using System.Collections.ObjectModel;

namespace MarathonSoundsPlayer.SoundProperties
{
    public class AmbientSoundProperties : SoundPropertiesBase
    {

        public SoundSlot SoundSlot { get; set; }
        public float Volume { get; set; }
        public float DeltaVolume { get; set; }
        public float DeltaVolumeOffset { get; set; }
        public float DeltaPitch { get; set; }
        public float DeltaPitchOffset { get; set; }
        public float Pan { get; set; }
        public float DeltaPan { get; set; }
        public float DeltaPanOffset { get; set; }

        public AmbientSoundProperties(SoundEngine soundEngine, SoundSlot soundSlot,
            float volume, float deltaVolume, float deltaVolumeOffset,
            float pitch, float deltaPitch, float deltaPitchOffset,
            float pan, float deltaPan, float deltaPanOffset,
            ObservableCollection<ObservableAudioEffect> effects) :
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
