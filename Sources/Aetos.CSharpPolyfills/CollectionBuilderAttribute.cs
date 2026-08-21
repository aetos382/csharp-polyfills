#if !NET8_0_OR_GREATER

namespace System.Runtime.CompilerServices;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface)]
internal sealed class CollectionBuilderAttribute : Attribute
{
    public CollectionBuilderAttribute(
        Type builderType,
        string buildMethodName)
    {
        this.BuilderType = builderType;
        this.BuildMethodName = buildMethodName;
    }

    public Type BuilderType { get; }
    public string BuildMethodName { get; }
}

#endif
