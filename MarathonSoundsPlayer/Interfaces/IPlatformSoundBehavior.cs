using MarathonFileUtils.Sounds.DataStructures;

namespace MarathonSoundsPlayer.Interfaces
{
    public interface IPlatformSoundBehavior : ISoundBehavior
    {
        SoundSlot PlatformStartExtendSound { get; set; }
        SoundSlot PlatformStopExtendSound { get; set; }
        SoundSlot PlatformStartRetractSound { get; set; }
        SoundSlot PlatformStopRetractSound { get; set; }
        SoundSlot PlatformRunningSound { get; set; }
        float ExtendedVolume { get; set; }
        float RetractedVolume { get; set; }
        float ExtendedPan { get; set; }
        float RetractedPan { get; set; }
        float ExtendSpeed_WU_s { get; set; }
        float RetractSpeed_WU_s { get; set; }
        float ExtendDelay_s { get; set; }
        float RetractDelay_s { get; set; }
        float Distance_WU { get; set; }
    }
}
