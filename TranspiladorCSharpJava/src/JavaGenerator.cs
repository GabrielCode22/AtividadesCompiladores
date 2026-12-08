using System.Globalization;
using System.Text;

namespace Transpilador;

public sealed class JavaGenerator
{
    private readonly StringBuilder output = new();
    private readonly Stack<Dictionary<string, TokenType>> scopes = new();
    private int indent;
    private static readonly HashSet<string> JavaReserved = new(
        ("abstract assert boolean break byte case catch char class const continue default do double else enum extends final finally float for goto if implements import instanceof int interface long native new package private protected public return short static strictfp super switch synchronized this throw throws transient try void volatile while true false null _ var record yield sealed permits java").Split(' '));

    private static IEnumerable<string> Names(Block block)
    {
        foreach (Statement statement in block.Statements)
        {
            if (statement is Declaration d) yield return d.Name.Lexeme;
            if (statement is IfStatement i)
            {
                foreach (string name in Names(i.Then)) yield return name;
                if (i.Else is not null)
                    foreach (string name in Names(i.Else)) yield return name;
            }
        }
    }

    private static string TypeName(TokenType type) => type switch
    {
        TokenType.Int => "int", TokenType.Double => "double",
        TokenType.Bool => "boolean", TokenType.String => "String",
        _ => throw new InvalidOperationException("Tipo desconhecido.")
    };

    private static bool Numeric(TokenType type) => type is TokenType.Int or TokenType.Double;
    private static bool Compatible(TokenType target, TokenType value) =>
        target == value || (target == TokenType.Double && value == TokenType.Int);

    private static FormatException Error(Token token, string message) =>
        new($"Erro semântico em {token.Line}:{token.Column}: {message}.");

    private void Line(string text) => output.Append(' ', indent * 4).AppendLine(text);

    public string Generate(ProgramNode program)
    {
        output.Clear();
        scopes.Clear();
        indent = 0;
        if (JavaReserved.Contains(program.Name) || program.Name is "String" or "System")
            throw new FormatException("Nome de classe incompatível com a versão Java gerada.");
        var names = Names(program.Body).ToHashSet();
        string mainArgs = "args";
        while (names.Contains(mainArgs)) mainArgs = "_" + mainArgs;
        Line($"public class {program.Name} {{");
        indent++;
        Line($"public static void main(String[] {mainArgs}) {{");
        indent++;
        EmitBlock(program.Body);
        indent--;
        Line("}");
        indent--;
        Line("}");
        return output.ToString();
    }

    private TokenType Find(Token name)
    {
        foreach (var scope in scopes)
            if (scope.TryGetValue(name.Lexeme, out var type)) return type;
        throw Error(name, $"variável '{name.Lexeme}' não declarada");
    }

    private void EmitBlock(Block block)
    {
        scopes.Push(new Dictionary<string, TokenType>());
        foreach (Statement statement in block.Statements) Emit(statement);
        scopes.Pop();
    }

    private void Emit(Statement statement)
    {
        switch (statement)
        {
            case Declaration d:
            {
                if (JavaReserved.Contains(d.Name.Lexeme))
                    throw Error(d.Name, "identificador reservado ou incompatível com Java");
                if (scopes.Any(s => s.ContainsKey(d.Name.Lexeme)))
                    throw Error(d.Name, "variável já declarada");
                string initial = "";
                if (d.Value is not null)
                {
                    var value = Expr(d.Value);
                    if (!Compatible(d.Type.Type, value.Type)) throw Error(d.Name, "tipos incompatíveis");
                    initial = " = " + value.Code;
                }
                scopes.Peek().Add(d.Name.Lexeme, d.Type.Type);
                Line($"{TypeName(d.Type.Type)} {d.Name.Lexeme}{initial};");
                break;
            }
            case Assignment a:
            {
                TokenType type = Find(a.Name);
                var value = Expr(a.Value);
                if (!Compatible(type, value.Type)) throw Error(a.Name, "tipos incompatíveis");
                Line($"{a.Name.Lexeme} = {value.Code};");
                break;
            }
            case Print p:
            {
                var value = Expr(p.Value);
                string code = value.Type == TokenType.Bool ? $"({value.Code} ? \"True\" : \"False\")" : value.Code;
                Line($"System.out.println({code});");
                break;
            }
            case IfStatement i:
            {
                var condition = Expr(i.Condition);
                if (condition.Type != TokenType.Bool) throw new FormatException("Erro semântico: a condição do if deve ser booleana.");
                Line($"if ({condition.Code}) {{");
                indent++;
                EmitBlock(i.Then);
                indent--;
                if (i.Else is not null)
                {
                    Line("} else {");
                    indent++;
                    EmitBlock(i.Else);
                    indent--;
                }
                Line("}");
                break;
            }
        }
    }

    private (string Code, TokenType Type) Expr(Expression expression)
    {
        switch (expression)
        {
            case Literal l:
                return l.Value.Type switch
                {
                    TokenType.Integer when int.TryParse(l.Value.Lexeme, NumberStyles.None, CultureInfo.InvariantCulture, out _) => (l.Value.Lexeme, TokenType.Int),
                    TokenType.Integer => throw Error(l.Value, "inteiro fora do intervalo de int"),
                    TokenType.Decimal => (l.Value.Lexeme, TokenType.Double),
                    TokenType.Text => (l.Value.Lexeme, TokenType.String),
                    TokenType.True or TokenType.False => (l.Value.Lexeme, TokenType.Bool),
                    _ => throw new InvalidOperationException()
                };
            case Variable v:
                return (v.Name.Lexeme, Find(v.Name));
            case Unary u:
            {
                var operand = Expr(u.Operand);
                if (u.Operator.Type == TokenType.Not && operand.Type == TokenType.Bool ||
                    (u.Operator.Type is TokenType.Plus or TokenType.Minus) && Numeric(operand.Type))
                    return ($"({u.Operator.Lexeme}({operand.Code}))", operand.Type);
                throw Error(u.Operator, "operando incompatível");
            }
            case Binary b:
            {
                var left = Expr(b.Left);
                var right = Expr(b.Right);
                TokenType op = b.Operator.Type;
                string code = $"({left.Code} {b.Operator.Lexeme} {right.Code})";
                if (op is TokenType.EqualEqual or TokenType.NotEqual)
                {
                    if (left.Type == TokenType.String && right.Type == TokenType.String)
                    {
                        string equals = $"java.util.Objects.equals({left.Code}, {right.Code})";
                        return (op == TokenType.NotEqual ? $"(!{equals})" : equals, TokenType.Bool);
                    }
                    if (Numeric(left.Type) && Numeric(right.Type) || left.Type == TokenType.Bool && right.Type == TokenType.Bool)
                        return (code, TokenType.Bool);
                }
                else if (op is TokenType.And or TokenType.Or)
                {
                    if (left.Type == TokenType.Bool && right.Type == TokenType.Bool) return (code, TokenType.Bool);
                }
                else if (op is TokenType.Greater or TokenType.GreaterEqual or TokenType.Less or TokenType.LessEqual)
                {
                    if (Numeric(left.Type) && Numeric(right.Type)) return (code, TokenType.Bool);
                }
                else if (op == TokenType.Plus && left.Type == TokenType.String && right.Type == TokenType.String)
                    return (code, TokenType.String);
                else if (Numeric(left.Type) && Numeric(right.Type))
                    return (code, left.Type == TokenType.Double || right.Type == TokenType.Double ? TokenType.Double : TokenType.Int);
                throw Error(b.Operator, "operandos incompatíveis ou operação não suportada");
            }
            default: throw new InvalidOperationException("Expressão desconhecida.");
        }
    }
}
