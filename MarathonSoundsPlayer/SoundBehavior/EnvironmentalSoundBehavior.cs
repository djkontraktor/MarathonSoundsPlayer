using MarathonFileUtils.Sounds.DataStructures;
using MarathonSoundsPlayer.SoundProperties;

namespace MarathonSoundsPlayer.SoundBehavior
{
    public abstract class EnvironmentalSoundBehavior : SoundBehaviorBase
    {

        #region ISoundBehavior Members

        public SoundSlot CurrentSound
        {
            get
            {
                return mCurrentSound;
            }
            set
            {
                mCurrentSound = value;
            }
        }

        public double Volume
        {
            get
            {
                lock (mSync)
                {
                    return mVolume;
                }
            }
            set
            {
                lock (mSync)
                {
                    ThrowIfDisposed();
                    mVolume = ClampFinite(value, 0.0, 1.0, nameof(value));
                }
            }
        }

        public double DeltaVolume
        {
            get
            {
                lock (mSync)
                {
                    return mDeltaVolume;
                }
            }
            set
            {
                lock (mSync)
                {
                    ThrowIfDisposed();
                    ValidateFinite(value, nameof(value));
                    mDeltaVolume = Math.Max(0.0, value);
                }
            }
        }

        public double DeltaVolumeOffset
        {
            get
            {
                lock (mSync)
                {
                    return mDeltaVolumeOffset;
                }
            }
            set
            {
                lock (mSync)
                {
                    ThrowIfDisposed();
                    ValidateFinite(value, nameof(value));
                    mDeltaVolumeOffset = value;
                }
            }
        }

        public double DeltaPitch
        {
            get
            {
                lock (mSync)
                {
                    return mDeltaPitch;
                }
            }
            set
            {
                lock (mSync)
                {
                    ThrowIfDisposed();
                    ValidateFinite(value, nameof(value));
                    mDeltaPitch = Math.Max(0.0, value);
                }
            }
        }

        public double DeltaPitchOffset
        {
            get
            {
                lock (mSync)
                {
                    return mDeltaPitchOffset;
                }
            }
            set
            {
                lock (mSync)
                {
                    ThrowIfDisposed();
                    ValidateFinite(value, nameof(value));
                    mDeltaPitchOffset = value;
                }
            }
        }

        public double Pan
        {
            get
            {
                lock (mSync)
                {
                    return mPan;
                }
            }
            set
            {
                lock (mSync)
                {
                    ThrowIfDisposed();
                    mPan = ClampFinite(value, -1.0, 1.0, nameof(value));
                }
            }
        }

        public double DeltaPan
        {
            get
            {
                lock (mSync)
                {
                    return mDeltaPan;
                }
            }
            set
            {
                lock (mSync)
                {
                    ThrowIfDisposed();
                    ValidateFinite(value, nameof(value));
                    mDeltaPan = Math.Max(0.0, value);
                }
            }
        }

        public double DeltaPanOffset
        {
            get
            {
                lock (mSync)
                {
                    return mDeltaPanOffset;
                }
            }
            set
            {
                lock (mSync)
                {
                    ThrowIfDisposed();
                    ValidateFinite(value, nameof(value));
                    mDeltaPanOffset = value;
                }
            }
        }

        #region Unused

        public double PlatformExtendedVolume { get; set; }
        public double PlatformRetractedVolume { get; set; }
        public double PlatformExtendedPan { get; set; }
        public double PlatformRetractedPan { get; set; }
        public double PlatformExtendSpeed_WU_s { get; set; }
        public double PlatformRetractSpeed_WU_s { get; set; }
        public double PlatformDistance_WU { get; set; }

        #endregion

        #endregion

        #region Private Properties

        protected SoundSourceType mSourceType;
        protected SoundSlot mCurrentSound;
        protected double mVolume;
        protected double mDeltaVolume;
        protected double mDeltaVolumeOffset;
        protected double mDeltaPitch;
        protected double mDeltaPitchOffset;
        protected double mPan;
        protected double mDeltaPan;
        protected double mDeltaPanOffset;

        #endregion

        #region Constructor

        public EnvironmentalSoundBehavior(EnvironmentalSoundProperties properties) : base(properties)
        {
            ArgumentNullException.ThrowIfNull(properties.SoundSlot);

            mSoundCatalog.Add("Sound", properties.SoundSlot);
            mCurrentSound = mSoundCatalog.First().Value;

            ValidateFinite(properties.Volume, nameof(properties.Volume));
            ValidateFinite(properties.DeltaVolume, nameof(properties.DeltaVolume));
            ValidateFinite(properties.DeltaVolumeOffset, nameof(properties.DeltaVolumeOffset));
            ValidateFinite(properties.DeltaPitch, nameof(properties.DeltaPitch));
            ValidateFinite(properties.DeltaPitchOffset, nameof(properties.DeltaPitchOffset));
            ValidateFinite(properties.DeltaPan, nameof(properties.DeltaPan));
            ValidateFinite(properties.DeltaPanOffset, nameof(properties.DeltaPanOffset));

            mVolume = ClampFinite(properties.Volume, 0.0, 1.0, nameof(properties.Volume));
            mDeltaVolume = Math.Max(0.0, properties.DeltaVolume);
            mDeltaVolumeOffset = properties.DeltaVolumeOffset;

            mDeltaPitch = Math.Max(0.0, properties.DeltaPitch);
            mDeltaPitchOffset = properties.DeltaPitchOffset;

            mPan = ClampFinite(properties.Pan, -1.0, 1.0, nameof(properties.Pan));
            mDeltaPan = Math.Max(0.0, properties.DeltaPan);
            mDeltaPanOffset = properties.DeltaPanOffset;
        }

        #endregion

        #region Protected Members

        protected PlaybackParameters CreateRandomPlaybackParameters()
        {
            double randomizedVolume = Clamp(mVolume + mDeltaVolumeOffset + GetRandomSignedValueUnsafe(mDeltaVolume), 0.0, 1.0);
            double randomizedPitch = Clamp(mPitch + mDeltaPitchOffset + GetRandomSignedValueUnsafe(mDeltaPitch), mMinimumPitch, mMaximumPitch);
            double randomizedPan = Clamp(mPan + mDeltaPanOffset + GetRandomSignedValueUnsafe(mDeltaPan), -1.0, 1.0);

            return new PlaybackParameters
            {
                Volume = randomizedVolume,
                Pitch = randomizedPitch,
                Pan = randomizedPan,
                BaseVolumeAtStart = mVolume,
                BasePitchAtStart = mPitch,
                BasePanAtStart = mPan
            };
        }

        #endregion

    }
}
