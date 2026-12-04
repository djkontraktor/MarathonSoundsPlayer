namespace MarathonSoundsPlayer
{

    public enum SoundPropertyName
    {
        Volume,
        DeltaVolume,
        DeltaVolumeOffset,
        Pitch,
        DeltaPitch,
        DeltaPitchOffset,
        Pan,
        DeltaPan,
        DeltaPanOffset,
        Period,
        DeltaPeriod,
        DeltaPeriodOffset,
        ExtendedVolume,
        RetractedVolume,
        ExtendedPan,
        RetractedPan,
        ExtendSpeed_WU_s,
        RetractSpeed_WU_s,
        ExtendDelay_s,
        RetractDelay_s,
        Distance_WU,
    }

    public enum SamplePropertyName
    {
        Sound,
        PlatformStartExtendSound,
        PlatformStopExtendSound,
        PlatformStartRetractSound,
        PlatformStopRetractSound,
        PlatformRunningSound,
    }

    public enum SoundBehaviorType
    {
        Ambient,
        Random,
        Platform,
    }

    public enum PlatformStartStopType
    {
        StartExtend,
        StartRetract,
        StopExtend,
        StopRetract,
    }

    public enum PlatformState
    {
        Stopped,
        RetractedDelay,
        Extending,
        ExtendedDelay,
        Retracting,
    }

}
