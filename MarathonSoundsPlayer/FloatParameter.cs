namespace MarathonSoundsPlayer
{
    public class FloatParameter
    {
        public SoundPropertyName Name { get; private set; }
        public float Default { get; private set; }
        public float Min { get; private set; }
        public float Max { get; private set; }

        public FloatParameter(SoundPropertyName name, float @default, float min, float max)
        {
            Name = name;
            Default = @default;
            Min = min;
            Max = max;
        }
    }
}
