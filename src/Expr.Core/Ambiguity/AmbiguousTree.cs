namespace Expr.Core.Ambiguity;

using Expr.Core.Errors;
using Expr.Core.Parsing;

/// <summary>One possible derivation tree under the ambiguous grammar E → E + E | E - E | E * E | E / E | n.</summary>
/// <param name="Root">The tree; every node is "E" or a terminal.</param>
/// <param name="Value">Its value, or null when evaluating it failed (for example division by zero).</param>
/// <param name="Error">Why <paramref name="Value"/> is null.</param>
public sealed record AmbiguousTree(ParseNode Root, decimal? Value, ErrorKind? Error);
