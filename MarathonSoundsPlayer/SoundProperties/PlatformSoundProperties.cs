using MarathonFileUtils.Sounds.DataStructures;
using MarathonSoundsPlayer.EffectsExtended;
using NAudio.Effects;
using System.Collections.ObjectModel;

namespace MarathonSoundsPlayer.SoundProperties
{
    public class PlatformSoundProperties : SoundPropertiesBase
    {

        public SoundSlot PlatformStartExtendSound { get; set; }
        public SoundSlot PlatformStartRetractSound { get; set; }
        public SoundSlot PlatformStopExtendSound { get; set; }
        public SoundSlot PlatformStopRetractSound { get; set; }
        public SoundSlot PlatformRunningSound { get; set; }
        public float ExtendedVolume { get; set; }
        public float RetractedVolume { get; set; }
        public float ExtendedPan { get; set; }
        public float RetractedPan { get; set; }
        public float ExtendSpeed_WU_s { get; set; }
        public float RetractSpeed_WU_s { get; set; }
        public float ExtendDelay_s { get; set; }
        public float RetractDelay_s { get; set; }
        public float Distance_WU { get; set; }

        public PlatformSoundProperties(SoundEngine soundEngine,
            SoundSlot platformStartExtendSound, SoundSlot platformStartRetractSound, SoundSlot platformStopExtendSound, SoundSlot platformStopRetractSound, SoundSlot platformRunningSound,
            float extendedVolume, float retractedVolume,
            float pitch,
            float extendedPan, float retractedPan,
            float extendSpeed_WU_s, float retractSpeed_WU_s,
            float extendDelay_s, float retractDelay_s,
            float distance_WU,
            ObservableCollection<ObservableAudioEffect> effects) :
            base(soundEngine, pitch, effects)
        {
            PlatformStartExtendSound = platformStartExtendSound;
            PlatformStartRetractSound = platformStartRetractSound;
            PlatformStopExtendSound = platformStopExtendSound;
            PlatformStopRetractSound = platformStopRetractSound;
            PlatformRunningSound = platformRunningSound;
            ExtendedVolume = extendedVolume;
            RetractedVolume = retractedVolume;
            ExtendedPan = extendedPan;
            RetractedPan = retractedPan;
            ExtendSpeed_WU_s = extendSpeed_WU_s;
            RetractSpeed_WU_s = retractSpeed_WU_s;
            ExtendDelay_s = extendDelay_s;
            RetractDelay_s = retractDelay_s;
            Distance_WU = distance_WU;
        }

    }
}
