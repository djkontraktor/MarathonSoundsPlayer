using MarathonFileUtils.Sounds.DataStructures;
using MarathonSoundsPlayer.EffectsExtended;
using MarathonSoundsPlayer.Interfaces;
using MarathonSoundsPlayer.SampleProviders;
using MarathonSoundsPlayer.SoundProperties;
using NAudio.Effects;
using NAudio.Wave;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace MarathonSoundsPlayer.SoundBehavior
{
    public class PlatformSoundBehavior : SoundBehaviorBase, ISoundBehavior, IPlatformSoundBehavior, IDisposable
    {

        #region Public Properties

        public string SoundName
        {
            get
            {
                return mPlatformStartExtendSound.ID.Name;
            }
        }

        public SoundSlot PlatformStartExtendSound
        {
            get
            {
                lock (mSync)
                {
                    return mPlatformStartExtendSound;
                }
            }
            set
            {
                lock (mSync)
                {
                    ThrowIfDisposed();
                    mPlatformStartExtendSound = value;
                }
            }
        }

        public SoundSlot PlatformStartRetractSound
        {
            get
            {
                lock (mSync)
                {
                    return mPlatformStartRetractSound;
                }
            }
            set
            {
                lock (mSync)
                {
                    ThrowIfDisposed();
                    mPlatformStartRetractSound = value;
                }
            }
        }

        public SoundSlot PlatformStopExtendSound
        {
            get
            {
                lock (mSync)
                {
                    return mPlatformStopExtendSound;
                }
            }
            set
            {
                lock (mSync)
                {
                    ThrowIfDisposed();
                    mPlatformStopExtendSound = value;
                }
            }
        }

        public SoundSlot PlatformStopRetractSound
        {
            get
            {
                lock (mSync)
                {
                    return mPlatformStopRetractSound;
                }
            }
            set
            {
                lock (mSync)
                {
                    ThrowIfDisposed();
                    mPlatformStopRetractSound = value;
                }
            }
        }

        public SoundSlot PlatformRunningSound
        {
            get
            {
                lock (mSync)
                {
                    return mPlatformRunningSound;
                }
            }
            set
            {
                lock (mSync)
                {
                    ThrowIfDisposed();
                    mPlatformRunningSound = value;
                }
            }
        }

        public float RetractedVolume
        {
            get
            {
                lock (mSync)
                {
                    return mRetractedVolume;
                }
            }
            set
            {
                lock (mSync)
                {
                    ThrowIfDisposed();
                    mRetractedVolume = ClampFinite(value, 0.0f, 1.0f, nameof(value));
                }
            }
        }

        public float ExtendedVolume
        {
            get
            {
                lock (mSync)
                {
                    return mExtendedVolume;
                }
            }
            set
            {
                lock (mSync)
                {
                    ThrowIfDisposed();
                    mExtendedVolume = ClampFinite(value, 0.0f, 1.0f, nameof(value));
                }
            }
        }

        public float RetractedPan
        {
            get
            {
                lock (mSync)
                {
                    return mRetractedPan;
                }
            }
            set
            {
                lock (mSync)
                {
                    ThrowIfDisposed();
                    mRetractedPan = ClampFinite(value, -1.0f, 1.0f, nameof(value));
                }
            }
        }

        public float ExtendedPan
        {
            get
            {
                lock (mSync)
                {
                    return mExtendedPan;
                }
            }
            set
            {
                lock (mSync)
                {
                    ThrowIfDisposed();
                    mExtendedPan = ClampFinite(value, -1.0f, 1.0f, nameof(value));
                }
            }
        }

        public float ExtendSpeed_WU_s
        {
            get
            {
                lock (mSync)
                {
                    return mExtendSpeed_WU_s;
                }
            }
            set
            {
                ValidatePositiveFinite(value, nameof(value));

                lock (mSync)
                {
                    mExtendSpeed_WU_s = value;
                }

                WakeScheduler();
            }
        }

        public float RetractSpeed_WU_s
        {
            get
            {
                lock (mSync)
                {
                    return mRetractSpeed_WU_s;
                }
            }
            set
            {
                ValidatePositiveFinite(value, nameof(value));

                lock (mSync)
                {
                    mRetractSpeed_WU_s = value;
                }

                WakeScheduler();
            }
        }

        public float ExtendDelay_s
        {
            get
            {
                lock (mSync)
                {
                    return mExtendDelay_s;
                }
            }
            set
            {
                ValidatePositiveFinite(value, nameof(value));

                lock (mSync)
                {
                    mExtendDelay_s = value;
                }

                WakeScheduler();
            }
        }

        public float RetractDelay_s
        {
            get
            {
                lock (mSync)
                {
                    return mRetractDelay_s;
                }
            }
            set
            {
                ValidatePositiveFinite(value, nameof(value));

                lock (mSync)
                {
                    mRetractDelay_s = value;
                }

                WakeScheduler();
            }
        }

        public float Distance_WU
        {
            get
            {
                lock (mSync)
                {
                    return mDistance_WU;
                }
            }
            set
            {
                ValidatePositiveFinite(value, nameof(value));

                lock (mSync)
                {
                    mDistance_WU = value;
                }

                WakeScheduler();
            }
        }

        #endregion

        #region Private Properties

        private SoundSlot mPlatformStartExtendSound;
        private SoundSlot mPlatformStartRetractSound;
        private SoundSlot mPlatformStopExtendSound;
        private SoundSlot mPlatformStopRetractSound;
        private SoundSlot mPlatformRunningSound;
        private float mRetractedVolume;
        private float mExtendedVolume;
        private float mRetractedPan;
        private float mExtendedPan;
        private float mExtendSpeed_WU_s;
        private float mRetractSpeed_WU_s;
        private float mExtendDelay_s;
        private float mRetractDelay_s;
        private float mDistance_WU;
        private MixerVoice mActiveVoice;
        PlatformSimulation mPlatform;

        #endregion

        #region Constructor

        public PlatformSoundBehavior(PlatformSoundProperties properties) :
            base(properties)
        {
            ConstructBase(properties);
        }

        public PlatformSoundBehavior(SoundEngine soundEngine, SoundSlot defaultSoundSlot) :
            base(CreateDefaultProperties(soundEngine, defaultSoundSlot))
        {
            ConstructBase(CreateDefaultProperties(soundEngine, defaultSoundSlot));
        }

        private void ConstructBase(PlatformSoundProperties properties)
        {
            ArgumentNullException.ThrowIfNull(properties.PlatformStartExtendSound);
            ArgumentNullException.ThrowIfNull(properties.PlatformStartRetractSound);
            ArgumentNullException.ThrowIfNull(properties.PlatformStopExtendSound);
            ArgumentNullException.ThrowIfNull(properties.PlatformStopRetractSound);
            ArgumentNullException.ThrowIfNull(properties.PlatformRunningSound);

            ValidatePositiveFinite(properties.RetractedVolume, nameof(properties.RetractedVolume));
            ValidatePositiveFinite(properties.ExtendedVolume, nameof(properties.ExtendedVolume));
            ValidateFinite(properties.RetractedPan, nameof(properties.RetractedPan));
            ValidateFinite(properties.ExtendedPan, nameof(properties.ExtendedPan));
            ValidatePositiveFinite(properties.ExtendSpeed_WU_s, nameof(properties.ExtendSpeed_WU_s));
            ValidatePositiveFinite(properties.RetractSpeed_WU_s, nameof(properties.RetractSpeed_WU_s));
            ValidatePositiveFinite(properties.ExtendDelay_s, nameof(properties.ExtendDelay_s));
            ValidatePositiveFinite(properties.RetractDelay_s, nameof(properties.RetractDelay_s));
            ValidatePositiveFinite(properties.Distance_WU, nameof(properties.Distance_WU));

            mPlatformStartExtendSound = properties.PlatformStartExtendSound;
            mPlatformStartRetractSound = properties.PlatformStartRetractSound;
            mPlatformStopExtendSound = properties.PlatformStopExtendSound;
            mPlatformStopRetractSound = properties.PlatformStopRetractSound;
            mPlatformRunningSound = properties.PlatformRunningSound;

            mExtendSpeed_WU_s = properties.ExtendSpeed_WU_s;
            mRetractSpeed_WU_s = properties.RetractSpeed_WU_s;
            mExtendDelay_s = properties.ExtendDelay_s;
            mRetractDelay_s = properties.RetractDelay_s;
            mDistance_WU = properties.Distance_WU;

            Effects.CollectionChanged += PlatformEffects_CollectionChanged;

            mRetractedVolume = ClampFinite(properties.RetractedVolume, 0.0f, 1.0f, nameof(properties.RetractedVolume));
            mExtendedVolume = ClampFinite(properties.ExtendedVolume, 0.0f, 1.0f, nameof(properties.ExtendedVolume));
            mRetractedPan = ClampFinite(properties.RetractedPan, -1.0f, 1.0f, nameof(properties.RetractedPan));
            mExtendedPan = ClampFinite(properties.ExtendedPan, -1.0f, 1.0f, nameof(properties.ExtendedPan));

            mPlatform = new PlatformSimulation(mDistance_WU, mExtendSpeed_WU_s, mExtendDelay_s, mRetractDelay_s,
            delegate
            {
                PlayPlatformStartStopSound(PlatformStartStopType.StartExtend);
            },
            delegate
            {
                PlayPlatformStartStopSound(PlatformStartStopType.StopExtend);
            },
            delegate
            {
                PlayPlatformStartStopSound(PlatformStartStopType.StartRetract);
            },
            delegate
            {
                PlayPlatformStartStopSound(PlatformStartStopType.StopRetract);
            });
        }

        #endregion

        #region Public Members

        public async void Start()
        {
            // Runs until simulation.Stop() or simulation.Reset() is called.
            mPlatform.RunAsync(TimeSpan.FromMilliseconds(10));

            lock (mSync)
            {
                if (mSchedulerTask != null && !mSchedulerTask.IsCompleted)
                {
                    return;
                }

                mSchedulerCancellation = new CancellationTokenSource();

                CancellationToken token = mSchedulerCancellation.Token;

                // Set the base started state and play the first trigger
                // immediately.
                lock (mSync)
                {
                    ThrowIfDisposed();

                    if (mActive)
                    {
                        return;
                    }

                    mActive = true;
                }

                try
                {
                    mSoundEngine.ActivateSource(this);
                    PlayPlatformStartStopSound(PlatformStartStopType.StartExtend);
                }
                catch
                {
                    lock (mSync)
                    {
                        mActive = false;
                    }

                    mSoundEngine.DeactivateSource(this);

                    throw;
                }
            }
        }

        public async void Stop()
        {
            CancellationTokenSource cancellation;
            Task schedulerTask;

            mPlatform.Stop();

            lock (mSync)
            {
                cancellation = mSchedulerCancellation;
                schedulerTask = mSchedulerTask;

                mSchedulerCancellation = null;
                mSchedulerTask = null;
            }

            if (cancellation != null)
            {
                cancellation.Cancel();
            }

            lock (mSync)
            {
                ThrowIfDisposed();

                mActive = false;
            }

            mSoundEngine.DeactivateSource(this);

            if (cancellation != null)
            {
                cancellation.Dispose();
            }
        }

        public virtual void Dispose()
        {
            Stop();
            GC.SuppressFinalize(this);
        }

        #endregion

        #region Private Members

        private static PlatformSoundProperties CreateDefaultProperties(SoundEngine soundEngine, SoundSlot defaultSoundSlot)
        {
            return new PlatformSoundProperties(soundEngine,
                defaultSoundSlot, defaultSoundSlot, defaultSoundSlot, defaultSoundSlot, defaultSoundSlot,
                extendedVolume: 1, retractedVolume: 1, pitch: 1,
                extendedPan: 0, retractedPan: 0, extendSpeed_WU_s: 1, retractSpeed_WU_s: 1,
                extendDelay_s: 1, retractDelay_s: 1, distance_WU: 1, new ObservableCollection<ObservableAudioEffect>());
        }

        private void PlatformEffects_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            lock (mSync)
            {
                ThrowIfDisposed();
            }
        }

        private void PlayPlatformStartStopSound(PlatformStartStopType platformEvent)
        {
            MixerVoice newVoice;

            lock (mSync)
            {
                ThrowIfDisposed();

                if (!mActive)
                {
                    return;
                }

                SoundSlot eventSound;

                switch (platformEvent)
                {
                    case PlatformStartStopType.StartExtend:
                        eventSound = mPlatformStartExtendSound;
                        break;
                    case PlatformStartStopType.StartRetract:
                        eventSound = mPlatformStartRetractSound;
                        break;
                    case PlatformStartStopType.StopExtend:
                        eventSound = mPlatformStopExtendSound;
                        break;
                    case PlatformStartStopType.StopRetract:
                        eventSound = mPlatformStopRetractSound;
                        break;
                    default:
                        throw new ArgumentException("Invalid platform event");
                }

                SoundPermutation selectedSound = GetRandomElement(eventSound.Samples);
                PlaybackParameters parameters = new PlaybackParameters();

                PlaySoundSingle(eventSound);
                // Construct the replacement before removing the current input.
                // This minimizes the replacement interval.
                newVoice = CreateVoice(selectedSound, parameters);
            }

            try
            {
                mSoundEngine.AddInput(newVoice.Provider);
            }
            catch
            {
                lock (mSync)
                {

                }

                newVoice.Dispose();
                throw;
            }
        }

        private void PlaySoundSingle(SoundSlot soundSlot)
        {
            MixerVoice previousVoice;
            MixerVoice newVoice;

            lock (mSync)
            {
                ThrowIfDisposed();

                if (!mActive)
                {
                    return;
                }

                ValidateSoundSlot(soundSlot);

                SoundPermutation selectedSound = GetRandomElement(soundSlot.Samples);
                PlaybackParameters parameters = CreatePlatformPlaybackParameters();

                // Construct the replacement before removing the current input.
                // This minimizes the replacement interval.
                newVoice = CreateVoice(selectedSound, parameters);

                previousVoice = mActiveVoice;
                mActiveVoice = newVoice;
            }

            if (previousVoice != null)
            {
                mSoundEngine.RemoveInput(previousVoice.Provider);
                previousVoice.Dispose();
            }

            try
            {
                mSoundEngine.AddInput(newVoice.Provider);
            }
            catch
            {
                lock (mSync)
                {
                    if (ReferenceEquals(mActiveVoice, newVoice))
                    {
                        mActiveVoice = null;
                    }
                }

                newVoice.Dispose();
                throw;
            }
        }

        protected PlaybackParameters CreatePlatformPlaybackParameters()
        {
            return new PlaybackParameters
            {
                Volume = mRetractedVolume,
                Pitch = mPitch,
                Pan = mRetractedPan,
                BaseVolumeAtStart = mRetractedVolume,
                BasePitchAtStart = mPitch,
                BasePanAtStart = mRetractedPan,
            };
        }

        private void VoiceFinished(MixerVoice finishedVoice)
        {
            if (finishedVoice == null)
            {
                return;
            }

            // AutoDisposeSampleProvider calls this from inside the audio mixer's
            // Read() operation. Do not dispose the current provider or add a new
            // mixer input until that Read() has returned.
            ThreadPool.QueueUserWorkItem(delegate { FinishVoiceOutsideMixerRead(finishedVoice); });
        }

        private MixerVoice CreateVoice(SoundPermutation sound, PlaybackParameters parameters)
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
                ISampleProvider sourceProvider = waveReader.ToSampleProvider();

                if (parameters.Pitch <= 0)
                {
                    parameters.Pitch = 1;
                }

                PitchAndSpeedSampleProvider pitchProvider = new PitchAndSpeedSampleProvider(sourceProvider, (float)parameters.Pitch);

                VolumePanSampleProvider volumePanProvider = new VolumePanSampleProvider(pitchProvider)
                {
                    Volume = (float)parameters.Volume,
                    Pan = (float)parameters.Pan,
                };

                ISampleProvider engineFormatProvider = ConvertToEngineFormat(volumePanProvider);

                MixerVoice voice = null;

                AutoDisposeSampleProvider endingProvider = new AutoDisposeSampleProvider(engineFormatProvider, delegate { VoiceFinished(voice); });

                voice = new MixerVoice(memoryStream, waveReader, pitchProvider, volumePanProvider, engineFormatProvider, endingProvider, parameters);

                return voice;
            }
            catch
            {
                if (waveReader != null)
                {
                    waveReader.Dispose();
                }

                if (memoryStream != null)
                {
                    memoryStream.Dispose();
                }

                throw;
            }
        }

        private void FinishVoiceOutsideMixerRead(MixerVoice finishedVoice)
        {
            bool continuePlayback;

            lock (mSync)
            {
                continuePlayback = mActive && !mDisposed;
            }

            // The mixer has already removed this provider after it returned zero.
            // It is now safe to dispose the WAV reader and MemoryStream.
            finishedVoice.Dispose();

            if (!continuePlayback)
            {
                return;
            }

            try
            {
                OnVoiceFinished(null);
            }
            catch (ObjectDisposedException)
            {
                // Stop() or Dispose() raced with natural completion.
            }
            catch (Exception exception)
            {
                OnPlaybackError(exception);
            }
        }

        private void WakeScheduler()
        {
            /*
             * Property changes affect the next scheduled period. The currently
             * active Task.Delay is not interrupted.
             *
             * If you want changes to reset the current delay immediately, use a
             * separate scheduler wake CancellationTokenSource.
             */
        }

        #endregion

    }
}
