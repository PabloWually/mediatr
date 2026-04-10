using System.Collections.Immutable;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace MediaTR.SourceGenerator
{
    // ══════════════════════════════════════════════════════════════════════════
    //  MediaTRGenerator — Incremental Source Generator
    //
    //  ¿Qué hace?
    //  Lee el código fuente del proyecto del usuario DURANTE la compilación,
    //  busca todas las clases que implementan IRequestHandler<TRequest, TResponse>,
    //  y genera automáticamente:
    //    1. GeneratedMediator : IMediator  → despacho directo sin reflexión
    //    2. MediaTRServiceCollectionExtensions → registro de DI tipado
    //
    //  ¿Por qué Incremental?
    //  El pipeline incremental de Roslyn (IIncrementalGenerator) solo re-ejecuta
    //  las etapas que recibieron cambios. Si modificas un handler, solo se
    //  regenera el fragmento afectado. Esto hace el compile-time prácticamente
    //  instantáneo en proyectos grandes.
    //
    //  Pipeline:
    //
    //    SyntaxProvider.CreateSyntaxProvider   → filtra nodos de sintaxis con BaseList
    //         │
    //         ▼
    //    GetHandlerInfo (modelo semántico)      → convierte INamedTypeSymbol a HandlerInfo
    //         │
    //         ▼
    //    .Where(not null)                       → descarta clases que no son handlers
    //         │
    //         ▼
    //    .Collect()                             → reúne todos los handlers en un array
    //         │
    //         ▼
    //    RegisterSourceOutput                   → genera GeneratedMediator.g.cs
    //
    // ══════════════════════════════════════════════════════════════════════════

    [Generator(LanguageNames.CSharp)]
    public sealed class MediaTRGenerator : IIncrementalGenerator
    {
        // Nombre de metadatos CLR de la interfaz que buscamos (sin type args, con backtick).
        // Roslyn expone el MetadataName en este formato: "IRequestHandler`2"
        // Lo usamos como filtro rápido antes de verificar el namespace completo.

        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            // ── Etapa 1: Filtro sintáctico (barato) ──────────────────────────
            // Solo candidatos que tienen BaseList (: algo) para evitar
            // procesar el modelo semántico de cada clase del proyecto.
            IncrementalValuesProvider<HandlerInfo?> candidates = context.SyntaxProvider
                .CreateSyntaxProvider(
                    predicate: static (node, _) => IsClassWithBaseList(node),
                    transform: static (ctx, ct) => ExtractHandlerInfo(ctx, ct))
                .Where(static info => info is not null);

            // ── Etapa 2: Colectar todos los handlers encontrados ──────────────
            IncrementalValueProvider<ImmutableArray<HandlerInfo?>> allHandlers =
                candidates.Collect();

            // ── Etapa 3: Generar el código fuente ─────────────────────────────
            context.RegisterSourceOutput(allHandlers, static (spc, handlers) =>
            {
                var validHandlers = new System.Collections.Generic.List<HandlerInfo>();

                foreach (var h in handlers)
                {
                    if (h is not null)
                        validHandlers.Add(h);
                }

                if (validHandlers.Count == 0)
                    return; // Nada que generar

                var source = MediaTRSourceBuilder.Build(validHandlers);
                spc.AddSource("GeneratedMediator.g.cs", source);
            });
        }

        // ── Helpers privados ─────────────────────────────────────────────────

        /// <summary>
        /// Filtro sintáctico: ¿Es una declaración de clase con lista de tipos base?
        /// Barato porque no toca el modelo semántico.
        /// </summary>
        private static bool IsClassWithBaseList(SyntaxNode node)
            => node is ClassDeclarationSyntax cls && cls.BaseList is not null;

        /// <summary>
        /// Transforma un nodo de sintaxis en un <see cref="HandlerInfo"/> si el símbolo
        /// semántico implementa <c>IRequestHandler&lt;TRequest, TResponse&gt;</c>.
        /// </summary>
        private static HandlerInfo? ExtractHandlerInfo(
            GeneratorSyntaxContext ctx,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var classDecl = (ClassDeclarationSyntax)ctx.Node;

            // Obtener el símbolo del tipo declarado
            if (ctx.SemanticModel.GetDeclaredSymbol(classDecl, cancellationToken)
                is not INamedTypeSymbol symbol)
                return null;

            // Descartar clases abstractas (no se pueden instanciar)
            if (symbol.IsAbstract)
                return null;

            // Buscar IRequestHandler<TRequest, TResponse> entre todas las interfaces implementadas
            // (incluidas las heredadas de clases base, gracias a AllInterfaces)
            foreach (var iface in symbol.AllInterfaces)
            {
                cancellationToken.ThrowIfCancellationRequested();

                // Comparamos el nombre de metadatos de la interfaz ORIGINAL (sin type args)
                if (iface.OriginalDefinition.MetadataName != "IRequestHandler`2")
                    continue;

                // Verificar que pertenece al namespace correcto
                if (iface.OriginalDefinition.ContainingNamespace?.ToDisplayString() != "MediaTR")
                    continue;

                // Extraer los argumentos de tipo: [0] = TRequest, [1] = TResponse
                var requestType  = iface.TypeArguments[0];
                var responseType = iface.TypeArguments[1];

                return new HandlerInfo(
                    handlerFullName:  symbol.ToDisplayString(),
                    requestFullName:  requestType.ToDisplayString(),
                    responseFullName: responseType.ToDisplayString());
            }

            return null;
        }
    }
}
