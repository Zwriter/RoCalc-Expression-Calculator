namespace Expr.Tests.Evaluation;

using Expr.Core;
using Expr.Core.Errors;
using Shouldly;

/// <summary>Specification §9 through the whole pipeline. Owner: A.</summary>
public class EvaluationSpecTests
{
    private readonly ExpressionAnalyzer _analyzer = new();

    [Theory(Skip = Pending.A03)]
    [MemberData(nameof(SpecCases.Valid), MemberType = typeof(SpecCases))]
    public void ValidExpression_HasTheExpectedValue(string text, decimal expected)
    {
        var analysis = _analyzer.Analyze(text);

        analysis.Error.ShouldBeNull();
        analysis.Evaluation!.Value.ShouldBe(expected);
    }

    [Theory(Skip = Pending.A03)]
    [MemberData(nameof(SpecCases.Invalid), MemberType = typeof(SpecCases))]
    public void InvalidInput_ReportsKindAndPosition(string text, ErrorKind kind, int? position)
    {
        var analysis = _analyzer.Analyze(text);

        analysis.Error.ShouldNotBeNull();
        analysis.Error.Kind.ShouldBe(kind);
        analysis.Error.Position.ShouldBe(position);
    }

    [Fact(Skip = Pending.A03)]
    public void EveryNodeWithAValue_IsListedInPostorder()
    {
        var analysis = _analyzer.Analyze("2 + 3 * 4");
        var evaluation = analysis.Evaluation!;

        evaluation.Order.Count.ShouldBe(evaluation.NodeValues.Count);
        evaluation.Order[^1].ShouldBeSameAs(analysis.Tree, "the root comes last");
    }
}
