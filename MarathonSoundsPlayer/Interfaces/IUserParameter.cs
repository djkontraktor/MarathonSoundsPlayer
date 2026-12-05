namespace MarathonSoundsPlayer.Interfaces
{
    public interface IUserParameter
    {
        string Name { get; }
        object UntypedDefault { get; }
        object UntypedMin { get; }
        object UntypedMax { get; }
        Type ValueType { get; }
    }
}
