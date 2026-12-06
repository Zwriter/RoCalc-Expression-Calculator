namespace Expr.Core.Ast;

using Expr.Core.Parsing;

/// <summary>
/// Collapses a derivation tree into an AST: chains like E → T → F → n become one number node,
/// parentheses disappear, and every [left, op, right] node becomes an operator node.
/// Owner: B (task B-02). See contract 01, section 5.
/// </summary>
public static class AstBuilder
{
    public static AstNode Build(ParseNode root) =>
        throw new NotImplementedException("B-02: AstBuilder");
}
