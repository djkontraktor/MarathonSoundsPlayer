using MarathonFileUtils.Sounds.DataStructures;
using MarathonSoundsPlayer.EffectsExtended;
using MarathonSoundsPlayer.Interfaces;
using MarathonSoundsPlayer.SampleProviders;
using MarathonSoundsPlayer.SoundProperties;
using NAudio.Wave;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace MarathonSoundsPlayer.SoundBehavior
{
    public class RandomSoundBehavior : SoundBehaviorBase, ISoundBehavior, IRandomSoundBehavior
    {

        #region Public Properties

        public string SoundName
        {
            get
            {
                return mSound.ID.Name;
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

        public float Period
        {
            get
            {
                lock (mSync)
                {
                    return mPeriod;
                }
            }
            set
            {
                ValidatePositiveFinite(value, nameof(value));

                lock (mSync)
                {
                    mPeriod = value;
                }

                WakeScheduler();
            }
        }

        public float DeltaPeriod
        {
            get
            {
                lock (mSync)
                {
                    return mDeltaPeriod;
                }
            }
            set
            {
                ValidateFinite(value, nameof(value));

                lock (mSync)
                {
                    mDeltaPeriod = Math.Max(0.0f, value);
                }

                WakeScheduler();
            }
        }

        public float DeltaPeriodOffset
        {
            get
            {
                lock (mSync)
                {
                    return mDeltaPeriodOffset;
                }
            }
            set
            {
                ValidateFinite(value, nameof(value));

                lock (mSync)
                {
                    mDeltaPeriodOffset = value;
                }

                WakeScheduler();
            }
        }

        #endregion

        #region Private Properties

        private const float mMinimumEffectivePeriod = 0.1f;
        private const float mMaximumEffectivePeriod = 120.0f;
        protected SoundSlot mSound;
        protected float mVolume;
        protected float mDeltaVolume;
        protected float mDeltaVolumeOffset;
        protected float mDeltaPitch;
        protected float mDeltaPitchOffset;
        protected float mPan;
        protected float mDeltaPan;
        protected float mDeltaPanOffset;
        private float mPeriod;
        private float mDeltaPeriod;
        private float mDeltaPeriodOffset;
        private MixerVoice mActiveVoice;

        #endregion

        #region Constructors

        public RandomSoundBehavior(RandomSoundProperties properties) :
            base(properties)
        {
            ConstructBase(properties);
        }

        public RandomSoundBehavior(SoundEngine soundEngine, SoundSlot defaultSoundSlot) :
            base(CreateDefaultProperties(soundEngine, defaultSoundSlot))
        {
            ConstructBase(CreateDefaultProperties(soundEngine, defaultSoundSlot));
        }

        private void ConstructBase(RandomSoundProperties properties)
        {
            ArgumentNullException.ThrowIfNull(properties.SoundSlot);

            ValidateFinite(properties.Volume, nameof(properties.Volume));
            ValidateFinite(properties.DeltaVolume, nameof(properties.DeltaVolume));
            ValidateFinite(properties.DeltaVolumeOffset, nameof(properties.DeltaVolumeOffset));
            ValidateFinite(properties.DeltaPitch, nameof(properties.DeltaPitch));
            ValidateFinite(properties.DeltaPitchOffset, nameof(properties.DeltaPitchOffset));
            ValidateFinite(properties.DeltaPan, nameof(properties.DeltaPan));
            ValidateFinite(properties.DeltaPanOffset, nameof(properties.DeltaPanOffset));
            ValidatePositiveFinite(properties.Period, nameof(properties.Period));
            ValidateFinite(properties.DeltaPeriod, nameof(properties.DeltaPeriod));
            ValidateFinite(properties.DeltaPeriodOffset, nameof(properties.DeltaPeriodOffset));

            Effects.CollectionChanged += RandomEffects_CollectionChanged;

            mSound = properties.SoundSlot;

            mVolume = ClampFinite(properties.Volume, 0.0f, 1.0f, nameof(properties.Volume));
            mDeltaVolume = Math.Max(0.0f, properties.DeltaVolume);
            mDeltaVolumeOffset = properties.DeltaVolumeOffset;

            mDeltaPitch = Math.Max(0.0f, properties.DeltaPitch);
            mDeltaPitchOffset = properties.DeltaPitchOffset;

            mPan = ClampFinite(properties.Pan, -1.0f, 1.0f, nameof(properties.Pan));
            mDeltaPan = Math.Max(0.0f, properties.DeltaPan);
            mDeltaPanOffset = properties.DeltaPanOffset;

            mPeriod = properties.Period;
            mDeltaPeriod = Math.Max(0.0f, properties.DeltaPeriod);
            mDeltaPeriodOffset = properties.DeltaPeriodOffset;
        }

        #endregion

        #region Public Members

        public void Start()
        {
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

                    ValidateSoundSlot(mSound);
                    mActive = true;
                }

                try
                {
                    mSoundEngine.ActivateSource(this);
                    PlaySoundSingle();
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

                mSchedulerTask = Task.Run(() => RunSchedulerAsync(token), token);
            }
        }

        public void Stop()
        {
            CancellationTokenSource cancellation;
            Task schedulerTask;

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

            // Do not synchronously wait on schedulerTask here. Stop() may be
            // called from a UI thread, and waiting is unnecessary because the
            // cancellation token ends the scheduler promptly.
            MixerVoice voice;

            lock (mSync)
            {
                ThrowIfDisposed();

                mActive = false;

                voice = mActiveVoice;
                mActiveVoice = null;
            }

            if (voice != null)
            {
                mSoundEngine.RemoveInput(voice.Provider);
                voice.Dispose();
            }

            mSoundEngine.DeactivateSource(this);

            if (cancellation != null)
            {
                cancellation.Dispose();
            }
        }

        public void Dispose()
        {
            Stop();
            GC.SuppressFinalize(this);
        }

        #endregion

        #region Private Members

        private static RandomSoundProperties CreateDefaultProperties(SoundEngine soundEngine, SoundSlot defaultSoundSlot)
        {
            return new RandomSoundProperties(soundEngine, defaultSoundSlot,
                volume: 1, deltaVolume: 0, deltaVolumeOffset: 0,
                pitch: 1, deltaPitch: 0, deltaPitchOffset: 0,
                pan: 0, deltaPan: 0, deltaPanOffset: 0,
                period: 1, deltaPeriod: 0, deltaPeriodOffset: 0, new ObservableCollection<ObservableAudioEffect>());
        }

        private void RandomEffects_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            lock (mSync)
            {
                ThrowIfDisposed();
                UpdateActiveVoice();
            }
        }

        private void PlaySoundSingle()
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

                ValidateSoundSlot(mSound);

                SoundPermutation selectedSound = GetRandomElement(mSound.Samples);
                PlaybackParameters parameters = CreateRandomPlaybackParameters();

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
                // If another sound was already assigned, this completion belongs
                // to an obsolete voice and must not start another sound.
                if (!ReferenceEquals(mActiveVoice, finishedVoice))
                {
                    finishedVoice.Dispose();
                    return;
                }

                mActiveVoice = null;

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

        private void UpdateActiveVoice()
        {
            MixerVoice voice = mActiveVoice;

            if (voice == null)
            {
                return;
            }

            float volumeRandomContribution = voice.Parameters.Volume - voice.Parameters.BaseVolumeAtStart;
            float pitchRandomContribution = voice.Parameters.Pitch - voice.Parameters.BasePitchAtStart;
            float panRandomContribution = voice.Parameters.Pan - voice.Parameters.BasePanAtStart;

            voice.Parameters.Volume = Clamp(mVolume + volumeRandomContribution, 0.0f, 1.0f);
            voice.Parameters.Pitch = Clamp(mPitch + pitchRandomContribution, mMinimumPitch, mMaximumPitch);
            voice.Parameters.Pan = Clamp(mPan + panRandomContribution, -1.0f, 1.0f);

            voice.Parameters.BaseVolumeAtStart = mVolume;
            voice.Parameters.BasePitchAtStart = mPitch;
            voice.Parameters.BasePanAtStart = mPan;

            voice.VolumePanProvider.Volume = voice.Parameters.Volume;
            voice.PitchProvider.PitchFactor = voice.Parameters.Pitch;
            voice.VolumePanProvider.Pan = voice.Parameters.Pan;

            voice.Effects.Clear();

            foreach (ObservableAudioEffect effect in Effects)
            {
                voice.Effects.Add(effect);
            }

        }

        private async Task RunSchedulerAsync(CancellationToken cancellationToken)
        {
            try
            {
                while (!cancellationToken.IsCancellationRequested && mActive)
                {
                    TimeSpan delay = GetNextTriggerDelay();

                    await Task.Delay(delay, cancellationToken).ConfigureAwait(false);

                    if (cancellationToken.IsCancellationRequested || !mActive)
                    {
                        break;
                    }

                    // This starts a new voice without stopping any voice that is
                    // already running. Random volume, pitch, and pan are selected
                    // independently for this trigger.
                    PlaySoundSingle();
                }
            }
            catch (OperationCanceledException)
            {
                // Expected when Stop() is called.
            }
            catch (ObjectDisposedException)
            {
                // Expected if disposal races with the scheduler.
            }
            catch (Exception exception)
            {
                OnPlaybackError(exception);
            }
        }

        private TimeSpan GetNextTriggerDelay()
        {
            float basePeriod;
            float randomPeriod;
            float randomPeriodOffset;

            lock (mSync)
            {
                basePeriod = mPeriod;
                randomPeriod = mDeltaPeriod;
                randomPeriodOffset = mDeltaPeriodOffset;
            }

            float effectivePeriod = basePeriod + randomPeriod + NextRandomSignedValue(randomPeriodOffset);
            effectivePeriod = Clamp(effectivePeriod, mMinimumEffectivePeriod, mMaximumEffectivePeriod);

            return TimeSpan.FromSeconds(effectivePeriod);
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

        #endregion

    }
}
