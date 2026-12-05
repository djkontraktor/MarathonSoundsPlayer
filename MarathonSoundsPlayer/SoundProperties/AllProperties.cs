namespace MarathonSoundsPlayer.SoundProperties
{
    public static class AllProperties
    {

        private static readonly UserParameter<SoundPropertyName, float> mVolume = new UserParameter<SoundPropertyName, float>(SoundPropertyName.Volume, 1.0f, 0.0f, 1.0f);
        private static readonly UserParameter<SoundPropertyName, float> mDeltaVolume = new UserParameter<SoundPropertyName, float>(SoundPropertyName.DeltaVolume, 0.0f, -1.0f, 1.0f);
        private static readonly UserParameter<SoundPropertyName, float> mDeltaVolumeOffset = new UserParameter<SoundPropertyName, float>(SoundPropertyName.DeltaVolumeOffset, 0.0f, -1.0f, 1.0f);
        private static readonly UserParameter<SoundPropertyName, float> mPitch = new UserParameter<SoundPropertyName, float>(SoundPropertyName.Pitch, 1.0f, 0.1f, 5.0f);
        private static readonly UserParameter<SoundPropertyName, float> mDeltaPitch = new UserParameter<SoundPropertyName, float>(SoundPropertyName.DeltaPitch, 0.0f, -5.0f, 5.0f);
        private static readonly UserParameter<SoundPropertyName, float> mDeltaPitchOffset = new UserParameter<SoundPropertyName, float>(SoundPropertyName.DeltaPitchOffset, 0.0f, -5.0f, 5.0f);
        private static readonly UserParameter<SoundPropertyName, float> mPan = new UserParameter<SoundPropertyName, float>(SoundPropertyName.Pan, 0.0f, -1.0f, 1.0f);
        private static readonly UserParameter<SoundPropertyName, float> mDeltaPan = new UserParameter<SoundPropertyName, float>(SoundPropertyName.DeltaPan, 0.0f, -1.0f, 1.0f);
        private static readonly UserParameter<SoundPropertyName, float> mDeltaPanOffset = new UserParameter<SoundPropertyName, float>(SoundPropertyName.DeltaPanOffset, 0.0f, -1.0f, 1.0f);
        private static readonly UserParameter<SoundPropertyName, float> mPeriod = new UserParameter<SoundPropertyName, float>(SoundPropertyName.Period, 1.0f, 0.01f, 300.0f);
        private static readonly UserParameter<SoundPropertyName, float> mDeltaPeriod = new UserParameter<SoundPropertyName, float>(SoundPropertyName.DeltaPeriod, 0.0f, -300.0f, 300.0f);
        private static readonly UserParameter<SoundPropertyName, float> mDeltaPeriodOffset = new UserParameter<SoundPropertyName, float>(SoundPropertyName.DeltaPeriodOffset, 0.0f, -300.0f, 300.0f);
        private static readonly UserParameter<SoundPropertyName, float> mExtendedVolume = new UserParameter<SoundPropertyName, float>(SoundPropertyName.ExtendedVolume, 1.0f, 0.0f, 1.0f);
        private static readonly UserParameter<SoundPropertyName, float> mRetractedVolume = new UserParameter<SoundPropertyName, float>(SoundPropertyName.RetractedVolume, 1.0f, 0.0f, 1.0f);
        private static readonly UserParameter<SoundPropertyName, float> mExtendedPan = new UserParameter<SoundPropertyName, float>(SoundPropertyName.ExtendedPan, 0.0f, -1.0f, 1.0f);
        private static readonly UserParameter<SoundPropertyName, float> mRetractedPan = new UserParameter<SoundPropertyName, float>(SoundPropertyName.RetractedPan, 0.0f, -1.0f, 1.0f);
        private static readonly UserParameter<SoundPropertyName, float> mExtendSpeed_WU_s = new UserParameter<SoundPropertyName, float>(SoundPropertyName.ExtendSpeed_WU_s, 1.0f, 0.01f, 300.0f);
        private static readonly UserParameter<SoundPropertyName, float> mRetractSpeed_WU_s = new UserParameter<SoundPropertyName, float>(SoundPropertyName.RetractSpeed_WU_s, 1.0f, 0.01f, 300.0f);
        private static readonly UserParameter<SoundPropertyName, float> mExtendDelay_s = new UserParameter<SoundPropertyName, float>(SoundPropertyName.ExtendDelay_s, 1.0f, 0.0f, 300.0f);
        private static readonly UserParameter<SoundPropertyName, float> mRetractDelay_s = new UserParameter<SoundPropertyName, float>(SoundPropertyName.RetractDelay_s, 1.0f, 0.0f, 300.0f);
        private static readonly UserParameter<SoundPropertyName, float> mDistance_WU = new UserParameter<SoundPropertyName, float>(SoundPropertyName.Distance_WU, 1.0f, 0.01f, 300.0f);

        public static readonly List<UserParameter<SoundPropertyName, float>> AmbientSoundParameters = new List<UserParameter<SoundPropertyName, float>>
        {
            mVolume,
            mDeltaVolume,
            mDeltaVolumeOffset,
            mPitch,
            mDeltaPitch,
            mDeltaPitchOffset,
            mPan,
            mDeltaPan,
            mDeltaPanOffset,
        };

        public static readonly List<UserParameter<SoundPropertyName, float>> RandomSoundParameters = new List<UserParameter<SoundPropertyName, float>>
        {
            mVolume,
            mDeltaVolume,
            mDeltaVolumeOffset,
            mPitch,
            mDeltaPitch,
            mDeltaPitchOffset,
            mPan,
            mDeltaPan,
            mDeltaPanOffset,
            mPeriod,
            mDeltaPeriod,
            mDeltaPeriodOffset,
        };

        public static readonly List<UserParameter<SoundPropertyName, float>> PlatformSoundParameters = new List<UserParameter<SoundPropertyName, float>>
        {
            mPitch,
            mExtendedVolume,
            mRetractedVolume,
            mExtendedPan,
            mRetractedPan,
            mExtendSpeed_WU_s,
            mRetractSpeed_WU_s,
            mExtendDelay_s,
            mRetractDelay_s,
            mDistance_WU,
        };

    }
}
