using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Riok.Mapperly.Descriptors.Mappings;
using Riok.Mapperly.Descriptors.UnsafeAccess;
using Riok.Mapperly.Emit.Syntax;
using Riok.Mapperly.Helpers;
using Riok.Mapperly.Symbols;

namespace Riok.Mapperly.Descriptors;

public class MapperDescriptor
{
    private readonly MapperDeclaration _declaration;
    private readonly WellKnownTypes _types;
    private readonly SymbolAccessor _symbolAccessor;
    private readonly List<MethodMapping> _methodMappings = [];
    private ExceptionContext? _exceptionContext;

    public MapperDescriptor(
        MapperDeclaration declaration,
        UniqueNameBuilder nameBuilder,
        SupportedFeatures supportedFeatures,
        WellKnownTypes types,
        SymbolAccessor symbolAccessor
    )
    {
        _declaration = declaration;
        _types = types;
        _symbolAccessor = symbolAccessor;
        NameBuilder = nameBuilder;
        SupportedFeatures = supportedFeatures;
        Name = BuildName(declaration.Symbol);

        if (!Symbol.ContainingNamespace.IsGlobalNamespace)
        {
            Namespace = Symbol.ContainingNamespace.ToDisplayString();
        }
    }

    public bool Static { get; set; }

    public IUnsafeAccessors? UnsafeAccessors { get; set; }

    public SupportedFeatures SupportedFeatures { get; }

    public ExceptionContext GetExceptionContext() =>
        _exceptionContext ??= new ExceptionContext(NameBuilder, Symbol, _types, _symbolAccessor);

    public MethodDeclarationSyntax? BuildExceptionHelper(SyntaxFactoryHelper syntaxFactory) => _exceptionContext?.Build(syntaxFactory);

    public string Name { get; }

    public string? Namespace { get; }

    public ClassDeclarationSyntax Syntax => _declaration.Syntax;

    public INamedTypeSymbol Symbol => _declaration.Symbol;

    public UniqueNameBuilder NameBuilder { get; }

    public IReadOnlyCollection<MethodMapping> MethodMappings => _methodMappings;

    public void AddMethodMappings(IReadOnlyCollection<MethodMapping> mappings) => _methodMappings.AddRange(mappings);

    private string BuildName(INamedTypeSymbol symbol)
    {
        if (symbol.ContainingType == null)
            return symbol.Name;

        var sb = new StringBuilder(symbol.Name);
        var containingType = symbol.ContainingType;
        while (containingType != null)
        {
            sb.Insert(0, '.').Insert(0, containingType.Name);
            containingType = containingType.ContainingType;
        }

        return sb.ToString();
    }
}
