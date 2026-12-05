using MarathonSoundsPlayer.Interfaces;

namespace MarathonSoundsPlayer
{
    public class UserParameter<TId, TValue> : IUserParameter
    {
        public TId ID { get; set; }
        public TValue Default { get; private set; }
        public TValue Min { get; private set; }
        public TValue Max { get; private set; }

        public string Name
        {
            get { return Convert.ToString(ID); }
        }

        public object UntypedDefault
        {
            get { return Default; }
        }

        public object UntypedMin
        {
            get { return Min; }
        }

        public object UntypedMax
        {
            get { return Max; }
        }

        public Type ValueType
        {
            get { return typeof(TValue); }
        }

        public UserParameter(TId id, TValue @default, TValue min, TValue max)
        {
            ID = id;
            Default = @default;
            Min = min;
            Max = max;
        }
    }
}
