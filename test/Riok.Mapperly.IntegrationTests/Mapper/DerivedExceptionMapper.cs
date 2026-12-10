using Riok.Mapperly.Abstractions;

namespace Riok.Mapperly.IntegrationTests.Mapper
{
    [Mapper]
    public partial class DerivedExceptionMapper
    {
        [MapDerivedType(typeof(ExceptionSourceDerived), typeof(ExceptionTargetDerived))]
        public partial ExceptionTargetBase Map(ExceptionSourceBase source);

        [MapDerivedType(typeof(ExceptionSourceDerived), typeof(ExceptionTargetDerived))]
        public partial void MapExisting(ExceptionSourceBase source, ExceptionTargetBase target);

        [MapDerivedType(typeof(ExceptionSourceDerived), typeof(ExceptionTargetDerived))]
        public partial void MapExistingGeneric<TTarget>(ExceptionSourceBase source, TTarget target)
            where TTarget : ExceptionTargetBase;
    }

    public abstract class ExceptionSourceBase { }

    public sealed class ExceptionSourceDerived : ExceptionSourceBase
    {
        public int Value { get; set; }
    }

    public sealed class ExceptionSourceUnsupported : ExceptionSourceBase { }

    public abstract class ExceptionTargetBase { }

    public sealed class ExceptionTargetDerived : ExceptionTargetBase
    {
        public int Value { get; set; }
    }

    public sealed class ExceptionTargetUnsupported : ExceptionTargetBase { }

    [Mapper]
    public partial class HiddenGetTypeMapper
    {
        [MapDerivedType(typeof(HiddenGetTypeSourceDerived), typeof(HiddenGetTypeTargetDerived))]
        public partial HiddenGetTypeTargetBase Map(HiddenGetTypeSourceBase source);
    }

    public abstract class HiddenGetTypeSourceBase
    {
        public new string? GetType() => null;
    }

    public sealed class HiddenGetTypeSourceDerived : HiddenGetTypeSourceBase
    {
        public int Value { get; set; }
    }

    public sealed class HiddenGetTypeSourceUnsupported : HiddenGetTypeSourceBase { }

    public abstract class HiddenGetTypeTargetBase { }

    public sealed class HiddenGetTypeTargetDerived : HiddenGetTypeTargetBase
    {
        public int Value { get; set; }
    }

    [Mapper]
    public partial class ExistingTargetGetTypeMapper
    {
        [MapDerivedType(typeof(ExistingTargetGetTypeSourceDerived), typeof(ExistingTargetGetTypeTargetDerived))]
        public partial void Map(ExistingTargetGetTypeSourceBase source, ExistingTargetGetTypeTargetBase target);
    }

    public static class ExistingTargetGetTypeState
    {
        public static string Value { get; set; } = "original";
    }

    public sealed class ExistingTargetGetTypeName
    {
        public override string ToString()
        {
            ExistingTargetGetTypeState.Value = "changed";
            return "source";
        }
    }

    public abstract class ExistingTargetGetTypeSourceBase
    {
        public int Value { get; set; }

        public new ExistingTargetGetTypeName GetType() => new();
    }

    public sealed class ExistingTargetGetTypeSourceDerived : ExistingTargetGetTypeSourceBase { }

    public sealed class ExistingTargetGetTypeSourceUnsupported : ExistingTargetGetTypeSourceBase { }

    public abstract class ExistingTargetGetTypeTargetBase
    {
        public int Value { get; set; }

        public new string GetType() => ExistingTargetGetTypeState.Value;
    }

    public sealed class ExistingTargetGetTypeTargetDerived : ExistingTargetGetTypeTargetBase { }

    public sealed class ExistingTargetGetTypeTargetUnsupported : ExistingTargetGetTypeTargetBase { }

    [Mapper]
    public static partial class ThrowMappingException
    {
        [MapDerivedType(typeof(ExceptionSourceDerived), typeof(ExceptionTargetDerived))]
        public static partial ExceptionTargetBase Map(ExceptionSourceBase source);
    }

#if NETCOREAPP
    [Mapper]
    public static partial class RefLikeRuntimeTargetMapper
    {
        public static partial System.ReadOnlySpan<int> Map(object source, System.Type targetType);

        private static System.ReadOnlySpan<int> MapArray(int[] source) => source;
    }
#endif
}
