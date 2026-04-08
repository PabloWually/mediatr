using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace MediaTR.SourceGenerator;

/// <summary>
/// Incremental source generator that generates a high-performance mediator implementation.
/// </summary>
[Generator]
public class MediaTRGenerator : IIncrementalGenerator
{
    private const string IRequestHandlerFullName = "MediaTR.Abstractions.IRequestHandler";
    private const string IRequestFullName = "MediaTR.Abstractions.IRequest";
    private const string MediaTRIgnoreAttributeName = "MediaTR.Abstractions.MediaTRIgnoreAttribute";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        // Register a syntax provider that finds all class declarations
        var classDeclarations = context.SyntaxProvider
            .CreateSyntaxProvider(
                predicate: static (node, _) => IsClassDeclaration(node),
                transform: static (ctx, _) => GetSemanticTargetForGeneration(ctx))
            .Where(static m => m is not null);

        // Combine with compilation
        var compilationAndClasses = context.CompilationProvider.Combine(classDeclarations.Collect());

        // Generate the source
        context.RegisterSourceOutput(compilationAndClasses,
            static (spc, source) => Execute(source.Left, source.Right!, spc));
    }

    private static bool IsClassDeclaration(SyntaxNode node)
    {
        return node is ClassDeclarationSyntax { BaseList.Types.Count: > 0 };
    }

    private static HandlerInfo? GetSemanticTargetForGeneration(GeneratorSyntaxContext context)
    {
        var classDeclaration = (ClassDeclarationSyntax)context.Node;
        var semanticModel = context.SemanticModel;
        
        if (semanticModel.GetDeclaredSymbol(classDeclaration) is not INamedTypeSymbol classSymbol)
            return null;

        // Check if class has MediaTRIgnoreAttribute
        if (HasIgnoreAttribute(classSymbol))
            return null;

        // Check if class implements IRequestHandler<,>
        foreach (var iface in classSymbol.AllInterfaces)
        {
            if (!iface.OriginalDefinition.ToDisplayString().StartsWith(IRequestHandlerFullName))
                continue;

            if (iface.TypeArguments.Length == 2)
            {
                var requestType = iface.TypeArguments[0];
                var responseType = iface.TypeArguments[1];

                return new HandlerInfo(
                    handlerTypeName: classSymbol.ToDisplayString(),
                    requestTypeName: requestType.ToDisplayString(),
                    responseTypeName: responseType.ToDisplayString(),
                    requestTypeFullName: requestType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
                    @namespace: classSymbol.ContainingNamespace.ToDisplayString()
                );
            }
        }

        return null;
    }

    private static bool HasIgnoreAttribute(INamedTypeSymbol classSymbol)
    {
        return classSymbol.GetAttributes().Any(ad => 
            ad.AttributeClass?.ToDisplayString() == MediaTRIgnoreAttributeName);
    }

    private static void Execute(
        Compilation compilation,
        ImmutableArray<HandlerInfo?> handlers,
        SourceProductionContext context)
    {
        if (handlers.IsDefaultOrEmpty)
            return;

        var validHandlers = handlers
            .Where(h => h is not null)
            .Cast<HandlerInfo>()
            .ToList();

        if (validHandlers.Count == 0)
            return;

        // Generate the mediator implementation
        var sourceBuilder = new MediaTRSourceBuilder();
        var source = sourceBuilder.GenerateMediator(validHandlers);
        context.AddSource("GeneratedMediator.g.cs", source);

        // Generate the DI registration extensions
        var diSource = sourceBuilder.GenerateDependencyInjection(validHandlers);
        context.AddSource("ServiceCollectionExtensions.g.cs", diSource);
    }
}

/// <summary>
/// Information about a request handler discovered during code generation.
/// </summary>
internal sealed class HandlerInfo
{
    public string HandlerTypeName { get; }
    public string RequestTypeName { get; }
    public string ResponseTypeName { get; }
    public string RequestTypeFullName { get; }
    public string Namespace { get; }

    public HandlerInfo(
        string handlerTypeName,
        string requestTypeName,
        string responseTypeName,
        string requestTypeFullName,
        string @namespace)
    {
        HandlerTypeName = handlerTypeName;
        RequestTypeName = requestTypeName;
        ResponseTypeName = responseTypeName;
        RequestTypeFullName = requestTypeFullName;
        Namespace = @namespace;
    }
}
