using MarathonFileUtils.Sounds;
using MarathonFileUtils.Sounds.DataStructures;
using MarathonSoundsPlayer.EffectsExtended;
using MarathonSoundsPlayer.SoundProperties;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using System.Collections.ObjectModel;

namespace MarathonSoundsPlayer.SoundBehavior
{
    public abstract class SoundBehaviorBase : NotifyPropertyChangedBase
    {

        #region Public Properties

        public SoundsFileFormat Format
        {
            get
            {
                return mFormat;
            }
        }

        public float Pitch
        {
            get
            {
                lock (mSync)
                {
                    return mPitch;
                }
            }
            set
            {
                lock (mSync)
                {
                    ThrowIfDisposed();
                    mPitch = ClampFinite(value, mMinimumPitch, mMaximumPitch, nameof(value));
                }
            }
        }

        public bool Active
        {
            get
            {
                lock (mSync)
                {
                    return mActive && !mDisposed;
                }
            }
        }

        public ObservableCollection<ObservableAudioEffect> Effects { get; set; }

        #endregion

        #region Protected Properties

        protected SoundsFileFormat mFormat;
        protected const float mMinimumPitch = 0.5f;
        protected const float mMaximumPitch = 2.0f;
        protected float mPitch;
        protected readonly object mSync = new object();
        protected readonly Random mRng = new Random();
        protected SoundEngine mSoundEngine;
        protected bool mDisposed;
        protected bool mActive;
        protected CancellationTokenSource mSchedulerCancellation;
        protected Task mSchedulerTask;

        #endregion

        #region Constructor

        public SoundBehaviorBase(SoundPropertiesBase properties)
        {
            ArgumentNullException.ThrowIfNull(properties.SoundEngine);

            mFormat = properties.Format;
            mSoundEngine = properties.SoundEngine;

            ValidatePositiveFinite(properties.Pitch, nameof(properties.Pitch));
            mPitch = ClampFinite(properties.Pitch, mMinimumPitch, mMaximumPitch, nameof(properties.Pitch));

            Effects = properties.Effects;
        }

        #endregion

        #region Protected Members

        protected ISampleProvider ConvertToEngineFormat(ISampleProvider source)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            ISampleProvider converted = source;

            // VolumePanSampleProvider should already output stereo, but retain this
            // validation in case the provider chain changes later.
            if (converted.WaveFormat.Channels == 1)
            {
                converted = new MonoToStereoSampleProvider(converted);
            }
            else if (converted.WaveFormat.Channels != 2)
            {
                throw new NotSupportedException("Only mono and stereo audio is supported.");
            }

            if (converted.WaveFormat.SampleRate != mSoundEngine.WaveFormat.SampleRate)
            {
                converted = new WdlResamplingSampleProvider(converted, mSoundEngine.WaveFormat.SampleRate);
            }

            return converted;
        }

        protected T GetRandomElement<T>(IList<T> list)
        {
            ArgumentNullException.ThrowIfNull(list);

            if (list.Count == 0)
            {
                throw new InvalidOperationException("Cannot select an element from an empty list.");
            }

            return list[mRng.Next(list.Count)];
        }

        protected float GetRandomSignedValueUnsafe(float amount)
        {
            if (amount <= 0.0f)
            {
                return 0.0f;
            }

            return ((mRng.NextSingle() * 2.0f) - 1.0f) * amount;
        }

        protected float NextRandomSignedValue(float amount)
        {
            lock (mSync)
            {
                ValidateFinite(amount, nameof(amount));

                if (amount <= 0.0f)
                {
                    return 0.0f;
                }

                return ((mRng.NextSingle() * 2.0f) - 1.0f) * amount;
            }
        }

        protected static float Clamp(float value, float minimum, float maximum)
        {
            if (value < minimum)
            {
                return minimum;
            }

            if (value > maximum)
            {
                return maximum;
            }

            return value;
        }

        protected static float ClampFinite(float value, float minimum, float maximum, string parameterName)
        {
            ValidateFinite(value, parameterName);
            return Clamp(value, minimum, maximum);
        }

        protected static void ValidateFinite(float value, string parameterName)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                throw new ArgumentOutOfRangeException(parameterName, "The value must be a finite number.");
            }
        }

        protected static void ValidatePositiveFinite(float value, string parameterName)
        {
            ValidateFinite(value, parameterName);

            if (value <= 0.0f)
            {
                throw new ArgumentOutOfRangeException(parameterName, "Value must be greater than zero.");
            }
        }

        protected static void ValidateSoundSlot(SoundSlot soundSlot)
        {
            if (soundSlot == null)
            {
                throw new InvalidOperationException("A sound slot has not been assigned.");
            }

            if (soundSlot.Samples == null || soundSlot.Samples.Count == 0)
            {
                throw new InvalidOperationException("The SoundSlot does not contain any samples.");
            }
        }

        protected void ThrowIfDisposed()
        {
            if (mDisposed)
            {
                throw new ObjectDisposedException(nameof(SoundSource));
            }
        }

        /// <summary>
        /// Called after a voice finishes naturally or stops with an error.
        /// </summary>
        protected void OnVoiceFinished(Exception exception)
        {
            if (exception != null)
            {
                OnPlaybackError(exception);
            }
        }

        protected void OnPlaybackError(Exception exception)
        {
            // Add application logging here if desired.
            // Debug.WriteLine(exception);
        }

        #endregion

    }
}
