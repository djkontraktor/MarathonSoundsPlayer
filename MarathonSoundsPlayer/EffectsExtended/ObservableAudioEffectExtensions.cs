using NAudio.Effects;
using System.Linq.Expressions;
using System.Reflection;

namespace MarathonSoundsPlayer.EffectsExtended
{
    public static class ObservableAudioEffectExtensions
    {

        public static bool SetValue<TEffect, TValue>(this ObservableAudioEffect wrapper, Expression<Func<TEffect, TValue>> propertyExpression, TValue value) where TEffect : class, IAudioEffect
        {
            ArgumentNullException.ThrowIfNull(wrapper);
            ArgumentNullException.ThrowIfNull(propertyExpression);

            TEffect typedEffect = wrapper.Effect as TEffect;

            if (typedEffect == null)
            {
                throw new InvalidOperationException("The wrapped effect is '" + wrapper.EffectType.FullName + "', not '" + typeof(TEffect).FullName + "'.");
            }

            MemberExpression memberExpression = propertyExpression.Body as MemberExpression;

            if (memberExpression == null)
            {
                throw new ArgumentException("The expression must select a property.", nameof(propertyExpression));
            }

            PropertyInfo property = memberExpression.Member as PropertyInfo;

            if (property == null)
            {
                throw new ArgumentException("The expression must select a property.", nameof(propertyExpression));
            }

            return wrapper.SetValue(property.Name, value);
        }

        public static TValue GetValue<TEffect, TValue>(this ObservableAudioEffect wrapper, Expression<Func<TEffect, TValue>> propertyExpression) where TEffect : class, IAudioEffect
        {
            ArgumentNullException.ThrowIfNull(wrapper);
            ArgumentNullException.ThrowIfNull(propertyExpression);

            TEffect typedEffect = wrapper.Effect as TEffect;

            if (typedEffect == null)
            {
                throw new InvalidOperationException("The wrapped effect is '" + wrapper.EffectType.FullName + "', not '" + typeof(TEffect).FullName + "'.");
            }

            MemberExpression memberExpression = propertyExpression.Body as MemberExpression;

            if (memberExpression == null)
            {
                throw new ArgumentException("The expression must select a property.", nameof(propertyExpression));
            }

            PropertyInfo property = memberExpression.Member as PropertyInfo;

            if (property == null)
            {
                throw new ArgumentException("The expression must select a property.", nameof(propertyExpression));
            }

            return wrapper.GetValue<TValue>(property.Name);
        }

    }
}
