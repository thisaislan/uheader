// Unity's Mono/IL2CPP runtime lacks this type, which C# 9's init/record features need.
// Declaring it locally satisfies the compiler.
#if !NET
namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit { }
}
#endif