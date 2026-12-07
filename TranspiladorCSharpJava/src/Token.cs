namespace Transpilador;

public sealed record Token(TokenType Type, string Lexeme, int Line, int Column)
{
    public override string ToString() => $"{Line}:{Column} {Type,-14} {Lexeme}";
}
