namespace MarathonSoundsPlayer.SoundProperties
{
    public static class AllProperties
    {

        private static readonly FloatParameter mVolume = new FloatParameter(SoundPropertyName.Volume, 1.0f, 0.0f, 1.0f);
        private static readonly FloatParameter mDeltaVolume = new FloatParameter(SoundPropertyName.DeltaVolume, 0.0f, -1.0f, 1.0f);
        private static readonly FloatParameter mDeltaVolumeOffset = new FloatParameter(SoundPropertyName.DeltaVolumeOffset, 0.0f, -1.0f, 1.0f);
        private static readonly FloatParameter mPitch = new FloatParameter(SoundPropertyName.Pitch, 1.0f, 0.1f, 5.0f);
        private static readonly FloatParameter mDeltaPitch = new FloatParameter(SoundPropertyName.DeltaPitch, 0.0f, -5.0f, 5.0f);
        private static readonly FloatParameter mDeltaPitchOffset = new FloatParameter(SoundPropertyName.DeltaPitchOffset, 0.0f, -5.0f, 5.0f);
        private static readonly FloatParameter mPan = new FloatParameter(SoundPropertyName.Pan, 0.0f, -1.0f, 1.0f);
        private static readonly FloatParameter mDeltaPan = new FloatParameter(SoundPropertyName.DeltaPan, 0.0f, -1.0f, 1.0f);
        private static readonly FloatParameter mDeltaPanOffset = new FloatParameter(SoundPropertyName.DeltaPanOffset, 0.0f, -1.0f, 1.0f);
        private static readonly FloatParameter mPeriod = new FloatParameter(SoundPropertyName.Period, 1.0f, 0.01f, 300.0f);
        private static readonly FloatParameter mDeltaPeriod = new FloatParameter(SoundPropertyName.DeltaPeriod, 0.0f, -300.0f, 300.0f);
        private static readonly FloatParameter mDeltaPeriodOffset = new FloatParameter(SoundPropertyName.DeltaPeriodOffset, 0.0f, -300.0f, 300.0f);
        private static readonly FloatParameter mExtendedVolume = new FloatParameter(SoundPropertyName.ExtendedVolume, 1.0f, 0.0f, 1.0f);
        private static readonly FloatParameter mRetractedVolume = new FloatParameter(SoundPropertyName.RetractedVolume, 1.0f, 0.0f, 1.0f);
        private static readonly FloatParameter mExtendedPan = new FloatParameter(SoundPropertyName.ExtendedPan, 0.0f, -1.0f, 1.0f);
        private static readonly FloatParameter mRetractedPan = new FloatParameter(SoundPropertyName.RetractedPan, 0.0f, -1.0f, 1.0f);
        private static readonly FloatParameter mExtendSpeed_WU_s = new FloatParameter(SoundPropertyName.ExtendSpeed_WU_s, 1.0f, 0.01f, 300.0f);
        private static readonly FloatParameter mRetractSpeed_WU_s = new FloatParameter(SoundPropertyName.RetractSpeed_WU_s, 1.0f, 0.01f, 300.0f);
        private static readonly FloatParameter mExtendDelay_s = new FloatParameter(SoundPropertyName.ExtendDelay_s, 1.0f, 0.0f, 300.0f);
        private static readonly FloatParameter mRetractDelay_s = new FloatParameter(SoundPropertyName.RetractDelay_s, 1.0f, 0.0f, 300.0f);
        private static readonly FloatParameter mDistance_WU = new FloatParameter(SoundPropertyName.Distance_WU, 1.0f, 0.01f, 300.0f);

        public static readonly List<FloatParameter> AmbientSoundParameters = new List<FloatParameter>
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

        public static readonly List<FloatParameter> RandomSoundParameters = new List<FloatParameter>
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

        public static readonly List<FloatParameter> PlatformSoundParameters = new List<FloatParameter>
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
