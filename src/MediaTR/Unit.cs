namespace MediaTR;

/// <summary>
/// Representa la ausencia de un valor de retorno significativo.
/// Equivalente semántico a <see langword="void"/>, pero compatible con el sistema
/// de tipos genérico de C# (void no puede usarse como argumento de tipo).
/// </summary>
/// <remarks>
/// Usar cuando un command no necesita devolver datos al emisor:
/// <code>
/// public sealed record EliminarClienteCommand(int Id) : IRequest&lt;Unit&gt;;
/// </code>
/// </remarks>
public readonly struct Unit : IEquatable<Unit>, IComparable<Unit>
{
    /// <summary>La única instancia de <see cref="Unit"/> (equivale a <c>default</c>).</summary>
    // CA1805: se suprime porque el campo es una constante semántica (intención de diseño explícita).
#pragma warning disable CA1805
    public static readonly Unit Value = default;
#pragma warning restore CA1805

    /// <summary>
    /// Una <see cref="ValueTask{Unit}"/> ya completada con <see cref="Value"/>.
    /// Evita allocations al retornar desde handlers síncronos.
    /// </summary>
    // CA2012: se suprime intencionalmente. Este campo es un singleton pre-completado
    // que solo se usa como valor de retorno (nunca se awaita el mismo campo dos veces).
#pragma warning disable CA2012
    public static readonly ValueTask<Unit> Task = ValueTask.FromResult(Value);
#pragma warning restore CA2012

    // ── Igualdad / Comparación ──────────────────────────────────────────────
    public bool Equals(Unit other) => true;
    public int CompareTo(Unit other) => 0;
    public override bool Equals(object? obj) => obj is Unit;
    public override int GetHashCode() => 0;
    public override string ToString() => "()";

    // Igualdad
    public static bool operator ==(Unit left, Unit right) => true;
    public static bool operator !=(Unit left, Unit right) => false;

    // Comparación (requerida por CA1036 al implementar IComparable<Unit>)
    public static bool operator < (Unit left, Unit right) => false;
    public static bool operator <=(Unit left, Unit right) => true;
    public static bool operator > (Unit left, Unit right) => false;
    public static bool operator >=(Unit left, Unit right) => true;
}
