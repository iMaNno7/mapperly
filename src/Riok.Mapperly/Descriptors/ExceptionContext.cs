using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Riok.Mapperly.Emit.Syntax;
using Riok.Mapperly.Helpers;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace Riok.Mapperly.Descriptors;

public sealed class ExceptionContext
{
    private readonly UniqueNameBuilder _methodNameBuilder;
    private readonly INamedTypeSymbol _mapperSymbol;
    private readonly WellKnownTypes _types;
    private readonly SymbolAccessor _symbolAccessor;
    private string? _resultTypeParameterName;
    private string? _newInstanceHelperName;
    private bool _mapperNameReserved;

    public ExceptionContext(
        UniqueNameBuilder methodNameBuilder,
        INamedTypeSymbol mapperSymbol,
        WellKnownTypes types,
        SymbolAccessor symbolAccessor
    )
    {
        _methodNameBuilder = methodNameBuilder;
        _mapperSymbol = mapperSymbol;
        _types = types;
        _symbolAccessor = symbolAccessor;
    }

    public ExpressionSyntax BuildNewInstanceFallback(
        SyntaxFactoryHelper syntaxFactory,
        ITypeSymbol resultType,
        ExpressionSyntax sourceTypeExpression,
        ExpressionSyntax targetTypeExpression,
        string mappingMessage,
        ExpressionSyntax source,
        bool useHelper = true
    )
    {
        if (!useHelper || !CanUseGenericResultType(resultType))
        {
            object targetType =
                targetTypeExpression is LiteralExpressionSyntax literal && literal.IsKind(SyntaxKind.StringLiteralExpression)
                    ? literal.Token.ValueText
                    : targetTypeExpression;
            var message = SyntaxFactoryHelper.InterpolatedString($"Cannot map {sourceTypeExpression} to {targetType} {mappingMessage}");
            return SyntaxFactoryHelper.ThrowArgumentExpression(message, source);
        }

        var sourceTypeName = SyntaxFactoryHelper.InterpolatedString($"{sourceTypeExpression}");
        var helper = GenericName(GetNewInstanceHelperName()).WithTypeArgumentList(SyntaxFactoryHelper.TypeArgumentList([resultType]));

        return syntaxFactory.Invocation(
            helper,
            sourceTypeName,
            targetTypeExpression,
            SyntaxFactoryHelper.StringLiteral(mappingMessage),
            SyntaxFactoryHelper.NameOf(source)
        );
    }

    public string GetNewInstanceHelperName()
    {
        ReserveMapperName();
        return _newInstanceHelperName ??= _methodNameBuilder.New("ThrowMappingException");
    }

    public MethodDeclarationSyntax? Build(SyntaxFactoryHelper syntaxFactory) =>
        _newInstanceHelperName == null ? null : BuildHelper(_newInstanceHelperName, syntaxFactory);

    private MethodDeclarationSyntax BuildHelper(string name, SyntaxFactoryHelper syntaxFactory)
    {
        var resultTypeParameterName = GetResultTypeParameterName();
        var returnType = IdentifierName(resultTypeParameterName).AddTrailingSpace();
        var parameters = new[]
        {
            Parameter("string?", "sourceTypeName"),
            Parameter("object?", "targetType"),
            Parameter("string", "mappingMessage"),
            Parameter("string", "paramName"),
        };
        var message = SyntaxFactoryHelper.InterpolatedString(
            $"Cannot map {IdentifierName("sourceTypeName")} to {IdentifierName("targetType")} {IdentifierName("mappingMessage")}"
        );
        var exception = ObjectCreationExpression(IdentifierName("global::System.ArgumentException"))
            .WithNewKeyword(SyntaxFactoryHelper.TrailingSpacedToken(SyntaxKind.NewKeyword))
            .WithArgumentList(SyntaxFactoryHelper.ArgumentListWithoutIndention([Argument(message), Argument(IdentifierName("paramName"))]));
        var throwExpression = ThrowExpression(SyntaxFactoryHelper.TrailingSpacedToken(SyntaxKind.ThrowKeyword), exception);
        var method = MethodDeclaration(returnType, Identifier(name))
            .WithModifiers(
                TokenList(
                    SyntaxFactoryHelper.TrailingSpacedToken(SyntaxKind.PrivateKeyword),
                    SyntaxFactoryHelper.TrailingSpacedToken(SyntaxKind.StaticKeyword)
                )
            )
            .WithParameterList(ParameterList(SyntaxFactoryHelper.CommaSeparatedList(parameters)));

        method = method.WithTypeParameterList(
            TypeParameterList(SingletonSeparatedList(TypeParameter(Identifier(resultTypeParameterName))))
        );

        var attributes = new List<AttributeListSyntax> { syntaxFactory.GeneratedCodeAttribute() };
        if (
            _types.StackTraceHiddenAttribute is { } stackTraceHiddenAttribute
            && _symbolAccessor.IsDirectlyAccessible(stackTraceHiddenAttribute)
        )
            attributes.Add(syntaxFactory.StackTraceHiddenAttribute());

        return method
            .WithExpressionBody(
                ArrowExpressionClause(
                    Token(SyntaxTriviaList.Create(ElasticSpace), SyntaxKind.EqualsGreaterThanToken, SyntaxTriviaList.Create(ElasticSpace)),
                    throwExpression
                )
            )
            .WithSemicolonToken(Token(SyntaxKind.SemicolonToken))
            .WithAttributeLists(List(attributes));
    }

    private bool CanUseGenericResultType(ITypeSymbol resultType)
    {
        if (resultType.TypeKind is TypeKind.Pointer or TypeKind.FunctionPointer || resultType.IsRefLikeType)
            return false;

#if ROSLYN5_0_OR_GREATER
        if (resultType is ITypeParameterSymbol { AllowsRefLikeType: true })
            return false;
#endif

        return true;
    }

    private string GetResultTypeParameterName()
    {
        if (_resultTypeParameterName != null)
            return _resultTypeParameterName;

        var typeParameterNames = new UniqueNameBuilder();
        for (var type = _mapperSymbol; type != null; type = type.ContainingType)
        {
            foreach (var typeParameter in type.TypeParameters)
            {
                typeParameterNames.Reserve(typeParameter.Name);
            }
        }

        return _resultTypeParameterName = typeParameterNames.New("TResult");
    }

    private void ReserveMapperName()
    {
        if (_mapperNameReserved)
            return;

        _methodNameBuilder.Reserve(_mapperSymbol.Name);
        _mapperNameReserved = true;
    }

    private static ParameterSyntax Parameter(string type, string name) =>
        SyntaxFactory.Parameter(Identifier(name)).WithType(ParseTypeName(type).AddTrailingSpace());
}
