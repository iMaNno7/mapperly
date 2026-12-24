using System.Diagnostics;using BenchmarkDotNet.Attributes;using BenchmarkDotNet.Running;using BenchmarkDotNet.Configs;using BenchmarkDotNet.Diagnosers;using BenchmarkDotNet.Jobs;
var c=DefaultConfig.Instance.AddJob(Job.Default.WithLaunchCount(3));
if(OperatingSystem.IsLinux())c=c.AddDiagnoser(new DisassemblyDiagnoser(new DisassemblyDiagnoserConfig(maxDepth:2)));
BenchmarkSwitcher.FromAssembly(typeof(B1).Assembly).Run(args,c);
public abstract class S{public int V{get;set;}} public abstract class T{public int V{get;set;}}
public sealed class S1:S{public int D{get;set;}} public sealed class T1:T{public int D{get;set;}}
public sealed class S2:S{public int D{get;set;}} public sealed class T2:T{public int D{get;set;}}
public sealed class S3:S{public int D{get;set;}} public sealed class T3:T{public int D{get;set;}}
public sealed class S4:S{public int D{get;set;}} public sealed class T4:T{public int D{get;set;}}
public static class Inline{
public static T Map1(S source){return source switch{S1 x=>To1(x),_=>throw new ArgumentException($"Cannot map {source.GetType()} to T as there is no known derived type mapping", nameof(source)),};}
public static T Map2(S source){return source switch{S1 x=>To1(x),S2 x=>To2(x),_=>throw new ArgumentException($"Cannot map {source.GetType()} to T as there is no known derived type mapping", nameof(source)),};}
public static T Map4(S source){return source switch{S1 x=>To1(x),S2 x=>To2(x),S3 x=>To3(x),S4 x=>To4(x),_=>throw new ArgumentException($"Cannot map {source.GetType()} to T as there is no known derived type mapping", nameof(source)),};}
static T1 To1(S1 s){var t=new T1();t.D=s.D;t.V=s.V;return t;}
static T2 To2(S2 s){var t=new T2();t.D=s.D;t.V=s.V;return t;}
static T3 To3(S3 s){var t=new T3();t.D=s.D;t.V=s.V;return t;}
static T4 To4(S4 s){var t=new T4();t.D=s.D;t.V=s.V;return t;}
}
public static class Helper{
public static T Map1(S source){return source switch{S1 x=>To1(x),_=>Throw<T>(source,"T",nameof(source)),};}
public static T Map2(S source){return source switch{S1 x=>To1(x),S2 x=>To2(x),_=>Throw<T>(source,"T",nameof(source)),};}
public static T Map4(S source){return source switch{S1 x=>To1(x),S2 x=>To2(x),S3 x=>To3(x),S4 x=>To4(x),_=>Throw<T>(source,"T",nameof(source)),};}
static T1 To1(S1 s){var t=new T1();t.D=s.D;t.V=s.V;return t;}
static T2 To2(S2 s){var t=new T2();t.D=s.D;t.V=s.V;return t;}
static T3 To3(S3 s){var t=new T3();t.D=s.D;t.V=s.V;return t;}
static T4 To4(S4 s){var t=new T4();t.D=s.D;t.V=s.V;return t;}
[StackTraceHidden] static R Throw<R>(object source,string t,string p)=>throw new ArgumentException($"Cannot map {source.GetType()} to {t} as there is no known derived type mapping",p);}
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)][CategoriesColumn] public class B1{S first=new S1(),last=new S1();S[] mixed=null!;
[GlobalSetup] public void Setup(){var r=new Random(42);mixed=Enumerable.Range(0,1024).Select(_=>(S)(r.Next(1) switch{0=>new S1(),1=>new S2(),2=>new S3(),_=>new S4()})).ToArray();}
[Benchmark(Baseline=true),BenchmarkCategory("first")] public T InlineFirst()=>Inline.Map1(first);
[Benchmark(Baseline=false),BenchmarkCategory("first")] public T HelperFirst()=>Helper.Map1(first);
}
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)][CategoriesColumn] public class B2{S first=new S1(),last=new S2();S[] mixed=null!;
[GlobalSetup] public void Setup(){var r=new Random(42);mixed=Enumerable.Range(0,1024).Select(_=>(S)(r.Next(2) switch{0=>new S1(),1=>new S2(),2=>new S3(),_=>new S4()})).ToArray();}
[Benchmark(Baseline=true),BenchmarkCategory("first")] public T InlineFirst()=>Inline.Map2(first);
[Benchmark(Baseline=true),BenchmarkCategory("last")] public T InlineLast()=>Inline.Map2(last);
[Benchmark(Baseline=true,OperationsPerInvoke=1024),BenchmarkCategory("mixed")] public T InlineMixed(){T t=null!;foreach(var s in mixed)t=Inline.Map2(s);return t;}
[Benchmark(Baseline=false),BenchmarkCategory("first")] public T HelperFirst()=>Helper.Map2(first);
[Benchmark(Baseline=false),BenchmarkCategory("last")] public T HelperLast()=>Helper.Map2(last);
[Benchmark(Baseline=false,OperationsPerInvoke=1024),BenchmarkCategory("mixed")] public T HelperMixed(){T t=null!;foreach(var s in mixed)t=Helper.Map2(s);return t;}
}
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)][CategoriesColumn] public class B4{S first=new S1(),last=new S4();S[] mixed=null!;
[GlobalSetup] public void Setup(){var r=new Random(42);mixed=Enumerable.Range(0,1024).Select(_=>(S)(r.Next(4) switch{0=>new S1(),1=>new S2(),2=>new S3(),_=>new S4()})).ToArray();}
[Benchmark(Baseline=true),BenchmarkCategory("first")] public T InlineFirst()=>Inline.Map4(first);
[Benchmark(Baseline=true),BenchmarkCategory("last")] public T InlineLast()=>Inline.Map4(last);
[Benchmark(Baseline=true,OperationsPerInvoke=1024),BenchmarkCategory("mixed")] public T InlineMixed(){T t=null!;foreach(var s in mixed)t=Inline.Map4(s);return t;}
[Benchmark(Baseline=false),BenchmarkCategory("first")] public T HelperFirst()=>Helper.Map4(first);
[Benchmark(Baseline=false),BenchmarkCategory("last")] public T HelperLast()=>Helper.Map4(last);
[Benchmark(Baseline=false,OperationsPerInvoke=1024),BenchmarkCategory("mixed")] public T HelperMixed(){T t=null!;foreach(var s in mixed)t=Helper.Map4(s);return t;}
}
