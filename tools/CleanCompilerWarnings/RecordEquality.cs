using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

internal static class RecordEquality
{
    // Exhaust the truth table of the decompiled pure equality body. Each field comparison
    // is independent; the generated record must compare exactly the same instance fields.
    public static bool IsSynthesizedEquivalent(MethodDeclarationSyntax method, SemanticModel model)
    {
        if (method.Parent is not RecordDeclarationSyntax || method.Body == null || method.ParameterList.Parameters.Count != 1) return false;
        var type = model.GetDeclaredSymbol(method)!.ContainingType;
        var fields = type.GetMembers().OfType<IFieldSymbol>().Where(f => !f.IsStatic).ToArray();
        if (fields.Length > 18) return false;
        var compared = new HashSet<IFieldSymbol>(SymbolEqualityComparer.Default);
        var atoms = new Dictionary<InvocationExpressionSyntax, int>();
        bool inherited = type.BaseType?.IsRecord == true;
        foreach (var call in method.Body.DescendantNodes().OfType<InvocationExpressionSyntax>())
        {
            if (call.Expression.ToString() == "base.Equals" && inherited) { atoms[call] = -1; continue; }
            if (model.GetSymbolInfo(call).Symbol is not IMethodSymbol { Name: "Equals", ContainingType.Name: "EqualityComparer" } target
                || target.ContainingNamespace.ToDisplayString() != "System.Collections.Generic" || call.ArgumentList.Arguments.Count != 2) return false;
            var left = model.GetSymbolInfo(call.ArgumentList.Arguments[0].Expression).Symbol;
            var right = model.GetSymbolInfo(call.ArgumentList.Arguments[1].Expression).Symbol;
            if (!SymbolEqualityComparer.Default.Equals(left, right)) return false;
            var field = fields.FirstOrDefault(f => SymbolEqualityComparer.Default.Equals(f, left) || SymbolEqualityComparer.Default.Equals(f.AssociatedSymbol, left));
            if (field == null || !compared.Add(field) || call.ArgumentList.Arguments[1].Expression is not MemberAccessExpressionSyntax access
                || access.Expression.ToString() != method.ParameterList.Parameters[0].Identifier.ValueText) return false;
            // Auto properties are safe; explicit fields are read directly by the old method.
            if (left is IPropertySymbol property && property.DeclaringSyntaxReferences.Any(r => r.GetSyntax() is PropertyDeclarationSyntax p && p.AccessorList?.Accessors.Any(a => a.Body != null || a.ExpressionBody != null) == true)) return false;
            atoms[call] = Array.IndexOf(fields, field);
        }
        if (compared.Count != fields.Length) return false;
        try
        {
            for (int state = type.IsValueType ? 3 : 0; state < 4; state++) // null, same reference, other type, matching type
            for (int mask = 0; mask < (1 << fields.Length); mask++)
            {
                bool expected = state == 1 || state == 3 && mask == (1 << fields.Length) - 1;
                if (Execute(method.Body, state, mask) != expected) return false;
            }
        }
        catch (NotSupportedException) { return false; }
        return true;

        bool? Execute(StatementSyntax statement, int state, int mask)
        {
            switch (statement)
            {
                case BlockSyntax block:
                    foreach (var child in block.Statements) if (Execute(child, state, mask) is { } value) return value;
                    return null;
                case ReturnStatementSyntax ret: return Eval(ret.Expression!, state, mask);
                case IfStatementSyntax conditional:
                    return Eval(conditional.Condition, state, mask) ? Execute(conditional.Statement, state, mask)
                        : conditional.Else == null ? null : Execute(conditional.Else.Statement, state, mask);
                default: throw new NotSupportedException();
            }
        }
        bool Eval(ExpressionSyntax expression, int state, int mask)
        {
            if (expression is ParenthesizedExpressionSyntax paren) return Eval(paren.Expression, state, mask);
            if (expression is LiteralExpressionSyntax literal && literal.Token.Value is bool value) return value;
            if (expression is PrefixUnaryExpressionSyntax unary && unary.IsKind(SyntaxKind.LogicalNotExpression)) return !Eval(unary.Operand, state, mask);
            if (expression is InvocationExpressionSyntax call && atoms.TryGetValue(call, out int index)) return index == -1 ? state == 3 : (mask & (1 << index)) != 0;
            if (expression is BinaryExpressionSyntax binary)
            {
                if (binary.IsKind(SyntaxKind.LogicalAndExpression)) return Eval(binary.Left, state, mask) && Eval(binary.Right, state, mask);
                if (binary.IsKind(SyntaxKind.LogicalOrExpression)) return Eval(binary.Left, state, mask) || Eval(binary.Right, state, mask);
                if (binary.IsKind(SyntaxKind.EqualsExpression) || binary.IsKind(SyntaxKind.NotEqualsExpression))
                {
                    var text = binary.Left.ToString();
                    var parameter = method.ParameterList.Parameters[0].Identifier.ValueText;
                    bool equal;
                    if (text == "(object)this" && binary.Right.ToString() == parameter) equal = state == 1;
                    else if (text == "(object)" + parameter && binary.Right.IsKind(SyntaxKind.NullLiteralExpression)) equal = state == 0;
                    else if (model.GetSymbolInfo(binary.Left).Symbol is IPropertySymbol contract && contract.Type.ToDisplayString() == "System.Type"
                        && SymbolEqualityComparer.Default.Equals(contract, model.GetSymbolInfo(binary.Right).Symbol)
                        && contract.DeclaringSyntaxReferences.Single().GetSyntax() is PropertyDeclarationSyntax p
                        && IsOwnType(p.DescendantNodes().OfType<ReturnStatementSyntax>().SingleOrDefault()?.Expression)) equal = state == 3;
                    else throw new NotSupportedException();
                    return binary.IsKind(SyntaxKind.EqualsExpression) ? equal : !equal;
                }
            }
            throw new NotSupportedException();
        }
        bool IsOwnType(ExpressionSyntax? expression)
        {
            if (expression is InvocationExpressionSyntax call && model.GetSymbolInfo(call).Symbol is IMethodSymbol { Name: "GetTypeFromHandle", ContainingType.Name: "Type" }
                && call.ArgumentList.Arguments.SingleOrDefault()?.Expression is MemberAccessExpressionSyntax { Name.Identifier.ValueText: "TypeHandle" } access) expression = access.Expression;
            return expression is TypeOfExpressionSyntax t && SymbolEqualityComparer.Default.Equals(model.GetTypeInfo(t.Type).Type, type);
        }
    }
}
