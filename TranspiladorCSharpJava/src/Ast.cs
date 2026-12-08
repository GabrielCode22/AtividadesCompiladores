namespace Transpilador;

public sealed record ProgramNode(string Name, Block Body);
public sealed record Block(List<Statement> Statements);

public abstract record Statement;
public sealed record Declaration(Token Type, Token Name, Expression? Value) : Statement;
public sealed record Assignment(Token Name, Expression Value) : Statement;
public sealed record Print(Expression Value) : Statement;
public sealed record IfStatement(Expression Condition, Block Then, Block? Else) : Statement;

public abstract record Expression;
public sealed record Literal(Token Value) : Expression;
public sealed record Variable(Token Name) : Expression;
public sealed record Unary(Token Operator, Expression Operand) : Expression;
public sealed record Binary(Expression Left, Token Operator, Expression Right) : Expression;
