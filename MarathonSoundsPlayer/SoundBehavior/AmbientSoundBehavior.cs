using MarathonFileUtils.Sounds.DataStructures;
using MarathonSoundsPlayer.EffectsExtended;
using MarathonSoundsPlayer.Interfaces;
using MarathonSoundsPlayer.SampleProviders;
using MarathonSoundsPlayer.SoundProperties;
using NAudio.Effects;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace MarathonSoundsPlayer.SoundBehavior
{
    public class AmbientSoundBehavior : SoundBehaviorBase, ISoundBehavior, IAmbientSoundBehavior
    {

        #region Public Properties

        public string SoundName
        {
            get
            {
                if (mSound == null)
                {
                    return "New Sound";
                }
                else
                {
                    return mSound.ID.Name;
                }
                
            }
        }

        public SoundSlot Sound
        {
            get
            {
                return mSound;
            }
            set
            {
                mSound = value;
            }
        }

        public float Volume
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
                    mVolume = ClampFinite(value, 0.0f, 1.0f, nameof(value));
                }
            }
        }

        public float DeltaVolume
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
                    mDeltaVolume = Math.Max(0.0f, value);
                }
            }
        }

        public float DeltaVolumeOffset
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

        public float DeltaPitch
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
                    mDeltaPitch = Math.Max(0.0f, value);
                }
            }
        }

        public float DeltaPitchOffset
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

        public float Pan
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
                    mPan = ClampFinite(value, -1.0f, 1.0f, nameof(value));
                }
            }
        }

        public float DeltaPan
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
                    mDeltaPan = Math.Max(0.0f, value);
                }
            }
        }

        public float DeltaPanOffset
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

        #endregion

        #region Private Properties

        protected SoundSlot mSound;
        protected float mVolume;
        protected float mDeltaVolume;
        protected float mDeltaVolumeOffset;
        protected float mDeltaPitch;
        protected float mDeltaPitchOffset;
        protected float mPan;
        protected float mDeltaPan;
        protected float mDeltaPanOffset;
        private ContinuousRandomSampleProvider mAmbientProvider;
        private EffectChain mAmbientEffectChain;

        #endregion

        #region Constructor

        public AmbientSoundBehavior(AmbientSoundProperties properties) :
            base(properties)
        {
            ArgumentNullException.ThrowIfNull(properties.SoundSlot);

            ValidateFinite(properties.Volume, nameof(properties.Volume));
            ValidateFinite(properties.DeltaVolume, nameof(properties.DeltaVolume));
            ValidateFinite(properties.DeltaVolumeOffset, nameof(properties.DeltaVolumeOffset));
            ValidateFinite(properties.DeltaPitch, nameof(properties.DeltaPitch));
            ValidateFinite(properties.DeltaPitchOffset, nameof(properties.DeltaPitchOffset));
            ValidateFinite(properties.DeltaPan, nameof(properties.DeltaPan));
            ValidateFinite(properties.DeltaPanOffset, nameof(properties.DeltaPanOffset));

            mVolume = ClampFinite(properties.Volume, 0.0f, 1.0f, nameof(properties.Volume));
            mDeltaVolume = Math.Max(0.0f, properties.DeltaVolume);
            mDeltaVolumeOffset = properties.DeltaVolumeOffset;

            mDeltaPitch = Math.Max(0.0f, properties.DeltaPitch);
            mDeltaPitchOffset = properties.DeltaPitchOffset;

            mPan = ClampFinite(properties.Pan, -1.0f, 1.0f, nameof(properties.Pan));
            mDeltaPan = Math.Max(0.0f, properties.DeltaPan);
            mDeltaPanOffset = properties.DeltaPanOffset;

            Effects.CollectionChanged += AmbientEffects_CollectionChanged;
        }

        public AmbientSoundBehavior(SoundEngine soundEngine, SoundSlot defaultSoundSlot) :
            base(CreateDefaultProperties(soundEngine, defaultSoundSlot))
        {
            ConstructBase(CreateDefaultProperties(soundEngine, defaultSoundSlot));
        }

        private void ConstructBase(AmbientSoundProperties properties)
        {
            ArgumentNullException.ThrowIfNull(properties.SoundSlot);

            ValidateFinite(properties.Volume, nameof(properties.Volume));
            ValidateFinite(properties.DeltaVolume, nameof(properties.DeltaVolume));
            ValidateFinite(properties.DeltaVolumeOffset, nameof(properties.DeltaVolumeOffset));
            ValidateFinite(properties.DeltaPitch, nameof(properties.DeltaPitch));
            ValidateFinite(properties.DeltaPitchOffset, nameof(properties.DeltaPitchOffset));
            ValidateFinite(properties.DeltaPan, nameof(properties.DeltaPan));
            ValidateFinite(properties.DeltaPanOffset, nameof(properties.DeltaPanOffset));

            mVolume = ClampFinite(properties.Volume, 0.0f, 1.0f, nameof(properties.Volume));
            mDeltaVolume = Math.Max(0.0f, properties.DeltaVolume);
            mDeltaVolumeOffset = properties.DeltaVolumeOffset;

            mDeltaPitch = Math.Max(0.0f, properties.DeltaPitch);
            mDeltaPitchOffset = properties.DeltaPitchOffset;

            mPan = ClampFinite(properties.Pan, -1.0f, 1.0f, nameof(properties.Pan));
            mDeltaPan = Math.Max(0.0f, properties.DeltaPan);
            mDeltaPanOffset = properties.DeltaPanOffset;

            mSound = properties.SoundSlot;

            Effects.CollectionChanged += AmbientEffects_CollectionChanged;
        }

        #endregion

        #region Public Members

        public void Start()
        {
            lock (mSync)
            {
                if (mAmbientProvider != null)
                {
                    return;
                }

                if (!TrySetStarted())
                {
                    return;
                }

                ContinuousRandomSampleProvider provider = new ContinuousRandomSampleProvider(mSoundEngine.WaveFormat, CreateRandomOwnedProvider);

                mAmbientEffectChain = new EffectChain(provider);
                RebuildAmbientEffectChain();

                try
                {
                    mSoundEngine.ActivateSource(this);
                    mSoundEngine.AddInput(mAmbientEffectChain);
                    mAmbientProvider = provider;
                }
                catch
                {
                    SetStopped();
                    mSoundEngine.RemoveInput(mAmbientEffectChain);
                    mSoundEngine.DeactivateSource(this);
                    provider.Dispose();
                    throw;
                }
            }
        }

        public void Stop()
        {
            ContinuousRandomSampleProvider provider;

            lock (mSync)
            {
                provider = mAmbientProvider;
                mAmbientProvider = null;
                SetStopped();
            }

            if (provider != null)
            {
                provider.Stop();
                mSoundEngine.RemoveInput(provider);
                provider.Dispose();
            }

            mSoundEngine.DeactivateSource(this);
        }

        public void Dispose()
        {
            Stop();
            GC.SuppressFinalize(this);
        }

        #endregion

        #region Private Members

        private static AmbientSoundProperties CreateDefaultProperties(SoundEngine soundEngine, SoundSlot defaultSoundSlot)
        {
            return new AmbientSoundProperties(soundEngine, defaultSoundSlot,
                volume: 1, deltaVolume: 0, deltaVolumeOffset: 0,
                pitch: 1, deltaPitch: 0, deltaPitchOffset: 0,
                pan: 0, deltaPan: 0, deltaPanOffset: 0,
                new ObservableCollection<ObservableAudioEffect>());
        }

        private void AmbientEffects_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            lock (mSync)
            {
                ThrowIfDisposed();
                RebuildAmbientEffectChain();
            }
        }

        private bool TrySetStarted()
        {
            lock (mSync)
            {
                ThrowIfDisposed();

                if (mActive)
                {
                    return false;
                }

                ValidateSoundSlot();
                mActive = true;

                return true;
            }
        }

        private void SetStopped()
        {
            lock (mSync)
            {
                mActive = false;
            }
        }


        private OwnedSampleProvider CreateRandomOwnedProvider()
        {
            SoundPermutation selectedSound;
            PlaybackParameters parameters;

            lock (mSync)
            {
                ThrowIfDisposed();
                ValidateSoundSlot();

                selectedSound = GetRandomElement(mSound.Samples);

                // A new randomized volume, pitch, and pan are generated every time this method is called.
                parameters = CreateRandomPlaybackParameters();
            }

            return CreateOwnedProvider(selectedSound, parameters);
        }

        private void RebuildAmbientEffectChain()
        {
            if (mAmbientEffectChain != null)
            {
                for (int i = mAmbientEffectChain.Effects.Count - 1; i >= 0; i--)
                {
                    mAmbientEffectChain.RemoveAt(i);
                }

                foreach (ObservableAudioEffect effect in Effects)
                {
                    mAmbientEffectChain.Add(effect.Effect);
                }
            }
        }

        private void ValidateSoundSlot()
        {
            if (mSound == null)
            {
                throw new InvalidOperationException("A sound slot has not been assigned.");
            }

            if (mSound.Samples == null || mSound.Samples.Count == 0)
            {
                throw new InvalidOperationException("The SoundSlot does not contain any samples.");
            }
        }

        private PlaybackParameters CreateRandomPlaybackParameters()
        {
            float randomizedVolume = Clamp(mVolume + mDeltaVolumeOffset + GetRandomSignedValueUnsafe(mDeltaVolume), 0.0f, 1.0f);
            float randomizedPitch = Clamp(mPitch + mDeltaPitchOffset + GetRandomSignedValueUnsafe(mDeltaPitch), mMinimumPitch, mMaximumPitch);
            float randomizedPan = Clamp(mPan + mDeltaPanOffset + GetRandomSignedValueUnsafe(mDeltaPan), -1.0f, 1.0f);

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

        private OwnedSampleProvider CreateOwnedProvider(SoundPermutation sound, PlaybackParameters parameters)
        {
            ArgumentNullException.ThrowIfNull(sound);

            if (sound.Data == null)
            {
                throw new ArgumentNullException(nameof(sound.Data));
            }

            if (sound.Header == null)
            {
                throw new ArgumentNullException(nameof(sound.Header));
            }

            MemoryStream memoryStream = null;
            WaveFileReader waveReader = null;

            try
            {
                memoryStream = MarathonFileUtils.Sounds.Utils.CreateWaveStream(sound.Data, sound.Header);

                if (memoryStream == null)
                {
                    throw new InvalidOperationException("CreateWaveStream returned null.");
                }

                memoryStream.Position = 0;

                waveReader = new WaveFileReader(memoryStream);
                ISampleProvider sampleProvider = waveReader.ToSampleProvider();

                SmbPitchShiftingSampleProvider pitchProvider = new SmbPitchShiftingSampleProvider(sampleProvider)
                {
                    PitchFactor = parameters.Pitch,
                };

                VolumePanSampleProvider volumePanProvider = new VolumePanSampleProvider(pitchProvider)
                {
                    Volume = parameters.Volume,
                    Pan = parameters.Pan,
                };

                ISampleProvider engineFormatProvider = ConvertToEngineFormat(volumePanProvider);

                return new OwnedSampleProvider(engineFormatProvider, waveReader, memoryStream);
            }
            catch
            {
                if (waveReader != null)
                {
                    waveReader.Dispose();

                    // WaveFileReader normally disposes its underlying stream.
                    memoryStream = null;
                }

                if (memoryStream != null)
                {
                    memoryStream.Dispose();
                }

                throw;
            }
        }

        #endregion

    }
}