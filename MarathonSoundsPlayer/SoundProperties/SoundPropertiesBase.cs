using MarathonFileUtils.Sounds;
using MarathonSoundsPlayer.EffectsExtended;
using System.Collections.ObjectModel;

namespace MarathonSoundsPlayer.SoundProperties
{
    public class SoundPropertiesBase
    {
        public SoundEngine SoundEngine { get; set; }
        public float Pitch { get; set; }
        public SoundsFileFormat Format
        {
            get
            {
                return SoundEngine.Format;
            }
        }
        public ObservableCollection<ObservableAudioEffect> Effects { get; set; }

        public SoundPropertiesBase(SoundEngine soundEngine, float pitch, ObservableCollection<ObservableAudioEffect> effects)
        {
            SoundEngine = soundEngine;
            Pitch = pitch;
            Effects = effects;
        }
    }
}
