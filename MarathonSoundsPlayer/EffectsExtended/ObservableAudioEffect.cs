using NAudio.Effects;
using System.ComponentModel;
using System.Reflection;

namespace MarathonSoundsPlayer.EffectsExtended
{
    public class ObservableAudioEffect : INotifyPropertyChanged, IDisposable
    {

        #region Public Properties

        public IAudioEffect Effect
        {
            get { return mEffect; }
        }

        public Type EffectType
        {
            get { return mEffect.GetType(); }
        }

        public string Name
        {
            get
            {
                const string suffix = "Effect";

                string name = EffectType.Name;

                if (name.EndsWith(suffix, StringComparison.Ordinal))
                {
                    name = name.Substring(0, name.Length - suffix.Length);
                }

                return name;
            }
        }

        public IEnumerable<PropertyInfo> Properties
        {
            get { return mProperties.Values; }
        }

        public IEnumerable<PropertyInfo> WritableProperties
        {
            get { return mProperties.Values.Where(p => p.CanWrite); }
        }

        public IEnumerable<PropertyInfo> ReadOnlyProperties
        {
            get { return mProperties.Values.Where(p => !p.CanWrite); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public event EventHandler<AudioEffectPropertyChangedEventArgs> EffectPropertyChanged;

        #endregion

        #region Private Properties

        private readonly IAudioEffect mEffect;
        private readonly Dictionary<string, PropertyInfo> mProperties;
        private readonly Dictionary<string, object> mLastKnownValues;
        private bool mDisposed;

        #endregion

        #region Constructor

        public ObservableAudioEffect(IAudioEffect effect)
        {
            ArgumentNullException.ThrowIfNull(effect);

            mEffect = effect;

            mProperties = effect.GetType()
                .GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(IsSupportedProperty)
                .ToDictionary(p => p.Name, p => p, StringComparer.Ordinal);

            mLastKnownValues = new Dictionary<string, object>(StringComparer.Ordinal);

            CaptureCurrentValues();
        }

        #endregion

        #region Public Members

        public object GetValue(string propertyName)
        {
            ThrowIfDisposed();
            PropertyInfo property = GetProperty(propertyName);
            return property.GetValue(mEffect, null);
        }

        public T GetValue<T>(string propertyName)
        {
            object value = GetValue(propertyName);

            if (value == null)
            {
                return default(T);
            }

            if (value is T)
            {
                return (T)value;
            }

            Type targetType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);

            return (T)Convert.ChangeType(value, targetType);
        }

        public bool SetValue(string propertyName, object value)
        {
            ThrowIfDisposed();

            PropertyInfo property = GetProperty(propertyName);

            if (!property.CanWrite)
            {
                throw new InvalidOperationException("Property '" + propertyName + "' on effect '" + EffectType.Name + "' is read-only.");
            }

            object convertedValue = ConvertValue(value, property.PropertyType, propertyName);

            object oldValue = property.GetValue(mEffect, null);

            if (ValuesEqual(oldValue, convertedValue))
            {
                return false;
            }

            property.SetValue(mEffect, convertedValue, null);

            // Read it back because the effect may clamp or normalize the value.
            object actualValue = property.GetValue(mEffect, null);

            mLastKnownValues[propertyName] = actualValue;

            OnPropertyChanged(propertyName);

            EventHandler<AudioEffectPropertyChangedEventArgs> handler = EffectPropertyChanged;

            if (handler != null)
            {
                handler(this, new AudioEffectPropertyChangedEventArgs(propertyName, oldValue, actualValue));
            }

            return true;
        }

        public bool SetValue<T>(string propertyName, T value)
        {
            return SetValue(propertyName, (object)value);
        }

        public int Refresh()
        {
            ThrowIfDisposed();

            int changeCount = 0;

            foreach (PropertyInfo property in mProperties.Values)
            {
                object currentValue;

                try
                {
                    currentValue = property.GetValue(mEffect, null);
                }
                catch (TargetInvocationException)
                {
                    // A property getter failed. Do not let one problematic getter
                    // prevent the remaining properties from being refreshed.
                    continue;
                }

                object previousValue;

                if (!mLastKnownValues.TryGetValue(property.Name, out previousValue))
                {
                    mLastKnownValues[property.Name] = currentValue;
                    continue;
                }

                if (ValuesEqual(previousValue, currentValue))
                {
                    continue;
                }

                mLastKnownValues[property.Name] = currentValue;
                changeCount++;

                OnPropertyChanged(property.Name);

                EventHandler<AudioEffectPropertyChangedEventArgs> handler = EffectPropertyChanged;

                if (handler != null)
                {
                    handler(this, new AudioEffectPropertyChangedEventArgs(property.Name, previousValue, currentValue));
                }
            }

            return changeCount;
        }

        public void RefreshAll()
        {
            ThrowIfDisposed();

            CaptureCurrentValues();
            OnPropertyChanged(null);
        }

        public bool ContainsProperty(string propertyName)
        {
            if (propertyName == null)
            {
                return false;
            }

            return mProperties.ContainsKey(propertyName);
        }

        public PropertyInfo GetPropertyInfo(string propertyName)
        {
            ThrowIfDisposed();
            return GetProperty(propertyName);
        }

        public void Reset()
        {
            ThrowIfDisposed();

            mEffect.Reset();

            CaptureCurrentValues();
            OnPropertyChanged(null);
        }

        public void Dispose()
        {
            mDisposed = true;

            mProperties.Clear();
            mLastKnownValues.Clear();

            PropertyChanged = null;
            EffectPropertyChanged = null;
        }

        #endregion

        #region Private Members

        private PropertyInfo GetProperty(string propertyName)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
            {
                throw new ArgumentException("A property name is required.", nameof(propertyName));
            }

            PropertyInfo property;

            if (!mProperties.TryGetValue(propertyName, out property))
            {
                throw new ArgumentException("Effect '" + EffectType.Name + "' does not expose a supported public property named '" + propertyName + "'.", nameof(propertyName));
            }

            return property;
        }

        private void CaptureCurrentValues()
        {
            mLastKnownValues.Clear();

            foreach (PropertyInfo property in mProperties.Values)
            {
                try
                {
                    mLastKnownValues[property.Name] = property.GetValue(mEffect, null);
                }
                catch (TargetInvocationException)
                {
                    // Ignore properties whose getter currently cannot be read.
                }
            }
        }

        private static bool IsSupportedProperty(PropertyInfo property)
        {
            if (property == null)
            {
                return false;
            }

            if (!property.CanRead)
            {
                return false;
            }

            if (property.GetIndexParameters().Length != 0)
            {
                return false;
            }

            MethodInfo getter = property.GetGetMethod();

            return getter != null && getter.IsPublic;
        }

        private static object ConvertValue(object value, Type propertyType, string propertyName)
        {
            ArgumentNullException.ThrowIfNull(propertyType);

            Type nullableType = Nullable.GetUnderlyingType(propertyType);

            Type targetType = nullableType ?? propertyType;

            if (value == null)
            {
                if (propertyType.IsValueType && nullableType == null)
                {
                    throw new ArgumentException("Property '" + propertyName + "' cannot be assigned null.");
                }

                return null;
            }

            Type sourceType = value.GetType();

            if (propertyType.IsAssignableFrom(sourceType))
            {
                return value;
            }

            if (targetType.IsEnum)
            {
                if (value is string)
                {
                    return Enum.Parse(targetType, (string)value, true);
                }

                Type enumUnderlyingType = Enum.GetUnderlyingType(targetType);

                object numericValue = Convert.ChangeType(value, enumUnderlyingType);

                return Enum.ToObject(targetType, numericValue);
            }

            try
            {
                TypeConverter targetConverter = TypeDescriptor.GetConverter(targetType);

                if (targetConverter != null && targetConverter.CanConvertFrom(sourceType))
                {
                    return targetConverter.ConvertFrom(value);
                }

                TypeConverter sourceConverter = TypeDescriptor.GetConverter(sourceType);

                if (sourceConverter != null && sourceConverter.CanConvertTo(targetType))
                {
                    return sourceConverter.ConvertTo(value, targetType);
                }

                return Convert.ChangeType(value, targetType);
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Value for property '" + propertyName + "' could not be converted from '" + sourceType.FullName + "' to '" + propertyType.FullName + "'.", nameof(value), ex);
            }
        }

        private static bool ValuesEqual(object first, object second)
        {
            if (ReferenceEquals(first, second))
            {
                return true;
            }

            if (first == null || second == null)
            {
                return false;
            }

            // Avoid constant notifications caused by tiny floating-point changes.
            if (first is float && second is float)
            {
                float a = (float)first;
                float b = (float)second;

                return Math.Abs(a - b) <= 0.000001f;
            }

            if (first is double && second is double)
            {
                double a = (double)first;
                double b = (double)second;

                return Math.Abs(a - b) <= 0.000000001;
            }

            return object.Equals(first, second);
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = PropertyChanged;

            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private void ThrowIfDisposed()
        {
            if (mDisposed)
            {
                throw new ObjectDisposedException(nameof(ObservableAudioEffect));
            }
        }

        #endregion

    }
}
