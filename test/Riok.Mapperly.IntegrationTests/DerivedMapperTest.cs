using System;
using System.Threading.Tasks;
using Riok.Mapperly.IntegrationTests.Helpers;
using Riok.Mapperly.IntegrationTests.Mapper;
using Shouldly;
using VerifyXunit;
using Xunit;

namespace Riok.Mapperly.IntegrationTests
{
    public class DerivedMapperTest : BaseMapperTest
    {
        [Fact]
        [VersionedSnapshot(Versions.NET10_0)]
        public Task SnapshotGeneratedSourceBaseMapper()
        {
            var path = GetGeneratedMapperFilePath(nameof(BaseMapper));
            return Verifier.VerifyFile(path);
        }

        [Fact]
        [VersionedSnapshot(Versions.NET10_0)]
        public Task SnapshotGeneratedSourceDerivedMapper()
        {
            var path = GetGeneratedMapperFilePath(nameof(DerivedMapper));
            return Verifier.VerifyFile(path);
        }

        [Fact]
        [VersionedSnapshot(Versions.NET10_0)]
        public Task SnapshotGeneratedSourceDerivedMapper2()
        {
            var path = GetGeneratedMapperFilePath(nameof(DerivedMapper2));
            return Verifier.VerifyFile(path);
        }

        [Fact]
        [VersionedSnapshot(Versions.NET10_0)]
        public Task SnapshotGeneratedSourceExceptionMapper()
        {
            var path = GetGeneratedMapperFilePath(nameof(DerivedExceptionMapper));
            return Verifier.VerifyFile(path);
        }

        [Fact]
        public void RunMappingShouldWork()
        {
            new BaseMapper().IntToLong(10).ShouldBe(10L);
            new DerivedMapper().IntToLong(10).ShouldBe(10L);
            new DerivedMapper2().IntToLong(10).ShouldBe(10L);
        }

        [Fact]
        public void UnsupportedDerivedTypesShouldPreserveExceptionDetails()
        {
            var mapper = new DerivedExceptionMapper();
            var knownTarget = mapper.Map(new ExceptionSourceDerived { Value = 42 });
            Assert.Equal(42, ((ExceptionTargetDerived)knownTarget).Value);

            var existingTarget = new ExceptionTargetDerived();
            mapper.MapExisting(new ExceptionSourceDerived { Value = 42 }, existingTarget);
            Assert.Equal(42, existingTarget.Value);

            var genericExistingTarget = new ExceptionTargetDerived();
            mapper.MapExistingGeneric(new ExceptionSourceDerived { Value = 42 }, genericExistingTarget);
            Assert.Equal(42, genericExistingTarget.Value);

            var source = new ExceptionSourceUnsupported();

            var newInstanceException = Assert.Throws<ArgumentException>(() => mapper.Map(source));
            Assert.StartsWith(
                $"Cannot map {source.GetType()} to {typeof(ExceptionTargetBase)} as there is no known derived type mapping",
                newInstanceException.Message
            );
            Assert.Equal("source", newInstanceException.ParamName);

            var existingTargetException = Assert.Throws<ArgumentException>(() =>
                mapper.MapExisting(source, new ExceptionTargetUnsupported())
            );
            Assert.StartsWith(
                $"Cannot map {source.GetType()} to {typeof(ExceptionTargetUnsupported)} as there is no known derived type mapping",
                existingTargetException.Message
            );
            Assert.Equal("source", existingTargetException.ParamName);

            var genericExistingTargetException = Assert.Throws<ArgumentException>(() =>
                mapper.MapExistingGeneric(source, new ExceptionTargetUnsupported())
            );
            Assert.StartsWith(
                $"Cannot map {source.GetType()} to {typeof(ExceptionTargetUnsupported)} as there is no known derived type mapping",
                genericExistingTargetException.Message
            );
            Assert.Equal("source", genericExistingTargetException.ParamName);
        }

        [Fact]
        public void HiddenGetTypeShouldKeepInterpolationBehavior()
        {
            var exception = Assert.Throws<ArgumentException>(() => new HiddenGetTypeMapper().Map(new HiddenGetTypeSourceUnsupported()));

            Assert.StartsWith(
                $"Cannot map  to {typeof(HiddenGetTypeTargetBase)} as there is no known derived type mapping",
                exception.Message
            );
            Assert.Equal("source", exception.ParamName);
        }

        [Fact]
        public void ExistingTargetGetTypeEvaluationShouldMatchInlineInterpolation()
        {
            var source = new ExistingTargetGetTypeSourceUnsupported();
            var target = new ExistingTargetGetTypeTargetUnsupported();

            ExistingTargetGetTypeState.Value = "original";
            var expectedMessage = new ArgumentException(
                $"Cannot map {source.GetType()} to {target.GetType()} as there is no known derived type mapping",
                nameof(source)
            ).Message;

            ExistingTargetGetTypeState.Value = "original";
            var exception = Assert.Throws<ArgumentException>(() => new ExistingTargetGetTypeMapper().Map(source, target));

            Assert.Equal(expectedMessage, exception.Message);
            Assert.Equal("source", exception.ParamName);
        }

#if NETCOREAPP
        [Fact]
        public void RefLikeRuntimeTargetShouldCompileAndPreserveFallback()
        {
            var values = new[] { 1, 2, 3 };
            var mapped = RefLikeRuntimeTargetMapper.Map(values, typeof(ReadOnlySpan<int>));
            Assert.Equal(values, mapped.ToArray());

            var exception = Assert.Throws<ArgumentException>(() => RefLikeRuntimeTargetMapper.Map(new object(), typeof(ReadOnlySpan<int>)));
            Assert.Equal("source", exception.ParamName);
        }
#endif
    }
}
