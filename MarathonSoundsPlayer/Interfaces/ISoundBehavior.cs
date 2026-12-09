using MarathonFileUtils.Sounds;
using MarathonSoundsPlayer.EffectsExtended;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace MarathonSoundsPlayer.Interfaces
{
    public interface ISoundBehavior : INotifyPropertyChanged, IDisposable
    {
        string SoundName { get; }
        SoundsFileFormat Format { get; }
        ObservableCollection<ObservableAudioEffect> Effects { get; set; }
        bool Active { get; }
        float Pitch { get; set; }
        void Start();
        void Stop();
    }
}
