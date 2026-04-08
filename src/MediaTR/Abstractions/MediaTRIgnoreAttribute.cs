namespace MediaTR.Abstractions;

/// <summary>
/// Marks a handler to be ignored by the MediaTR source generator.
/// Use this for handlers that should be registered manually or conditionally.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class MediaTRIgnoreAttribute : Attribute
{
}
