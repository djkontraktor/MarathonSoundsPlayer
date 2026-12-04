using MarathonFileUtils.Sounds.DataStructures;

namespace MarathonSoundsPlayer.Interfaces
{
    public interface IRandomSoundBehavior : ISoundBehavior
    {
        SoundSlot Sound { get; set; }
        float Volume { get; set; }
        float DeltaVolume { get; set; }
        float DeltaVolumeOffset { get; set; }
        float DeltaPitch { get; set; }
        float DeltaPitchOffset { get; set; }
        float Pan { get; set; }
        float DeltaPan { get; set; }
        float DeltaPanOffset { get; set; }
        float Period { get; set; }
        float DeltaPeriod { get; set; }
        float DeltaPeriodOffset { get; set; }
    }
}
