using MarathonFileUtils.Sounds;
using NAudio.Effects;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace MarathonSoundsPlayer.Interfaces
{
    public interface ISoundBehavior : INotifyPropertyChanged, IDisposable
    {
        string SoundName { get; }
        SoundsFileFormat Format { get; }
        ObservableCollection<IAudioEffect> Effects { get; set; }
        bool Active { get; }
        float Pitch { get; set; }
        void Start();
        void Stop();
    }
}
