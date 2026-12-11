using System.Reflection;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Loggers;
using Riok.Mapperly.Abstractions;

namespace Riok.Mapperly.Benchmarks;

[ArtifactsPath("artifacts/exception-throw")]
[MemoryDiagnoser]
[DisassemblyDiagnoser(maxDepth: 3)]
public class ExceptionThrowBenchmarks
{
    private const int OperationsPerInvoke = 64;

    private SourceBase _mappedSource = null!;
    private SourceBase _unsupportedSource = null!;
    private MultiSourceBase _twoSource = null!;
    private MultiSourceBase _multiSource = null!;
    private MultiSourceBase _unsupportedMultiSource = null!;
    private MultiTargetBase _multiTarget = null!;
    private SimpleSource _simpleSource = null!;

    [GlobalSetup]
    public void Setup()
    {
        _mappedSource = new SourceDerived { Value = 42 };
        _unsupportedSource = new SourceUnsupported();
        _twoSource = new MultiSourceDerived2 { Value = 42, DerivedValue = 84 };
        _multiSource = new MultiSourceDerived4 { Value = 42, DerivedValue = 84 };
        _unsupportedMultiSource = new MultiSourceUnsupported { Value = 42 };
        _multiTarget = new MultiTargetDerived4();
        _simpleSource = new SimpleSource { Value = 42 };

        PrintIlSize(typeof(Issue1827Mapper).GetMethod(nameof(Issue1827Mapper.Map))!);
        PrintIlSize(typeof(TwoDerivedTypeMapper).GetMethod(nameof(TwoDerivedTypeMapper.Map), [typeof(MultiSourceBase)])!);
        PrintIlSize(typeof(MultiDerivedTypeMapper).GetMethod(nameof(MultiDerivedTypeMapper.Map), [typeof(MultiSourceBase)])!);
        PrintIlSize(
            typeof(MultiDerivedTypeMapper).GetMethod(
                nameof(MultiDerivedTypeMapper.Map),
                [typeof(MultiSourceBase), typeof(MultiTargetBase)]
            )!
        );

        var exceptionHelper = typeof(Issue1827Mapper).GetMethod("ThrowMappingException", BindingFlags.NonPublic | BindingFlags.Static);
        if (exceptionHelper != null)
            PrintIlSize(exceptionHelper);
    }

    [Benchmark(Baseline = true, Description = "MapDerivedType")]
    public TargetBase MapDerivedType() => Issue1827Mapper.Map(_mappedSource);

    [Benchmark(Description = "MapTwoDerivedTypes")]
    public MultiTargetBase MapTwoDerivedTypes() => TwoDerivedTypeMapper.Map(_twoSource);

    [Benchmark(Description = "MapMultipleDerivedTypes")]
    public MultiTargetBase MapMultipleDerivedTypes() => MultiDerivedTypeMapper.Map(_multiSource);

    [Benchmark(Description = "UpdateMultipleDerivedTypes", OperationsPerInvoke = OperationsPerInvoke)]
    public int UpdateMultipleDerivedTypes()
    {
        for (var i = 0; i < OperationsPerInvoke; i++)
            MultiDerivedTypeMapper.Map(_multiSource, _multiTarget);

        return _multiTarget.Value;
    }

    [Benchmark(Description = "MapSimple")]
    public SimpleTarget MapSimple() => SimpleMapper.Map(_simpleSource);

    [Benchmark(Description = "ThrowUnsupportedDerivedType")]
    public object ThrowUnsupportedDerivedType()
    {
        try
        {
            return Issue1827Mapper.Map(_unsupportedSource);
        }
        catch (ArgumentException)
        {
            return _unsupportedSource;
        }
    }

    [Benchmark(Description = "ThrowUnsupportedExistingTargetDerivedType")]
    public void ThrowUnsupportedExistingTargetDerivedType()
    {
        try
        {
            MultiDerivedTypeMapper.Map(_unsupportedMultiSource, _multiTarget);
        }
        catch (ArgumentException) { }
    }

    private static void PrintIlSize(MethodInfo method)
    {
        ConsoleLogger.Default.WriteLine(
            LogKind.Default,
            $"{method.DeclaringType!.Name}.{method.Name} IL bytes: {method.GetMethodBody()!.GetILAsByteArray()!.Length}"
        );
    }
}

public abstract class SourceBase
{
    public int Value { get; set; }
}

public sealed class SourceDerived : SourceBase;

public sealed class SourceUnsupported : SourceBase;

public abstract class TargetBase
{
    public int Value { get; set; }
}

public sealed class TargetDerived : TargetBase;

[Mapper]
public static partial class Issue1827Mapper
{
    [MapDerivedType<SourceDerived, TargetDerived>]
    public static partial TargetBase Map(SourceBase source);
}

public abstract class MultiSourceBase
{
    public int Value { get; set; }
}

public sealed class MultiSourceDerived1 : MultiSourceBase
{
    public int DerivedValue { get; set; }
}

public sealed class MultiSourceDerived2 : MultiSourceBase
{
    public int DerivedValue { get; set; }
}

public sealed class MultiSourceDerived3 : MultiSourceBase
{
    public int DerivedValue { get; set; }
}

public sealed class MultiSourceDerived4 : MultiSourceBase
{
    public int DerivedValue { get; set; }
}

public sealed class MultiSourceUnsupported : MultiSourceBase;

public abstract class MultiTargetBase
{
    public int Value { get; set; }
}

public sealed class MultiTargetDerived1 : MultiTargetBase
{
    public int DerivedValue { get; set; }
}

public sealed class MultiTargetDerived2 : MultiTargetBase
{
    public int DerivedValue { get; set; }
}

public sealed class MultiTargetDerived3 : MultiTargetBase
{
    public int DerivedValue { get; set; }
}

public sealed class MultiTargetDerived4 : MultiTargetBase
{
    public int DerivedValue { get; set; }
}

[Mapper]
public static partial class TwoDerivedTypeMapper
{
    [MapDerivedType<MultiSourceDerived1, MultiTargetDerived1>]
    [MapDerivedType<MultiSourceDerived2, MultiTargetDerived2>]
    public static partial MultiTargetBase Map(MultiSourceBase source);
}

[Mapper]
public static partial class MultiDerivedTypeMapper
{
    [MapDerivedType<MultiSourceDerived1, MultiTargetDerived1>]
    [MapDerivedType<MultiSourceDerived2, MultiTargetDerived2>]
    [MapDerivedType<MultiSourceDerived3, MultiTargetDerived3>]
    [MapDerivedType<MultiSourceDerived4, MultiTargetDerived4>]
    public static partial MultiTargetBase Map(MultiSourceBase source);

    [MapDerivedType<MultiSourceDerived1, MultiTargetDerived1>]
    [MapDerivedType<MultiSourceDerived2, MultiTargetDerived2>]
    [MapDerivedType<MultiSourceDerived3, MultiTargetDerived3>]
    [MapDerivedType<MultiSourceDerived4, MultiTargetDerived4>]
    public static partial void Map(MultiSourceBase source, MultiTargetBase target);
}

public sealed class SimpleSource
{
    public int Value { get; set; }
}

public sealed class SimpleTarget
{
    public int Value { get; set; }
}

[Mapper]
public static partial class SimpleMapper
{
    public static partial SimpleTarget Map(SimpleSource source);
}
