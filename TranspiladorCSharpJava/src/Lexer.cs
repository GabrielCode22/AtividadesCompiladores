using System.Text.RegularExpressions;

namespace Transpilador;

public sealed class Lexer
{
    private static readonly Regex Pattern = new(
        """\G(?:(?<space>\s+)|(?<line>//[^\r\n]*)|(?<block>/\*[\s\S]*?\*/)|(?<text>"(?:[^"\\\r\n\x00-\x1F]|\\["\\nrtbf])*")|(?<decimal>(?:0|[1-9][0-9]*)\.[0-9]+)|(?<integer>0|[1-9][0-9]*)|(?<identifier>[A-Za-z_][A-Za-z0-9_]*)|(?<symbol>\+\+|--|==|!=|>=|<=|&&|\|\||[+*/%<>=!.;(){}-]))""",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly Dictionary<string, TokenType> Keywords = new()
    {
        ["using"] = TokenType.Using, ["System"] = TokenType.System,
        ["class"] = TokenType.Class, ["public"] = TokenType.Public,
        ["static"] = TokenType.Static, ["void"] = TokenType.Void,
        ["Main"] = TokenType.Main, ["int"] = TokenType.Int,
        ["double"] = TokenType.Double, ["bool"] = TokenType.Bool,
        ["string"] = TokenType.String, ["true"] = TokenType.True,
        ["false"] = TokenType.False, ["if"] = TokenType.If,
        ["else"] = TokenType.Else, ["Console"] = TokenType.Console,
        ["WriteLine"] = TokenType.WriteLine,
        ["for"] = TokenType.Reserved, ["while"] = TokenType.Reserved,
        ["do"] = TokenType.Reserved, ["foreach"] = TokenType.Reserved,
        ["return"] = TokenType.Reserved, ["new"] = TokenType.Reserved,
        ["null"] = TokenType.Reserved, ["switch"] = TokenType.Reserved,
        ["break"] = TokenType.Reserved, ["continue"] = TokenType.Reserved,
        ["var"] = TokenType.Reserved, ["float"] = TokenType.Reserved,
        ["long"] = TokenType.Reserved, ["char"] = TokenType.Reserved
    };

    private static readonly Dictionary<string, TokenType> Symbols = new()
    {
        ["++"] = TokenType.Reserved, ["--"] = TokenType.Reserved,
        ["+"] = TokenType.Plus, ["-"] = TokenType.Minus,
        ["*"] = TokenType.Star, ["/"] = TokenType.Slash,
        ["%"] = TokenType.Percent, ["="] = TokenType.Equal,
        ["=="] = TokenType.EqualEqual, ["!="] = TokenType.NotEqual,
        [">"] = TokenType.Greater, [">="] = TokenType.GreaterEqual,
        ["<"] = TokenType.Less, ["<="] = TokenType.LessEqual,
        ["&&"] = TokenType.And, ["||"] = TokenType.Or,
        ["!"] = TokenType.Not, ["."] = TokenType.Dot,
        [";"] = TokenType.Semicolon, ["("] = TokenType.LeftParen,
        [")"] = TokenType.RightParen, ["{"] = TokenType.LeftBrace,
        ["}"] = TokenType.RightBrace
    };

    public List<Token> Tokenize(string source)
    {
        var tokens = new List<Token>();
        int index = 0, line = 1, column = 1;
        while (index < source.Length)
        {
            Match match = Pattern.Match(source, index);
            if (!match.Success || match.Index != index ||
                (source[index] == '/' && index + 1 < source.Length &&
                 source[index + 1] == '*' && !match.Groups["block"].Success))
                throw new FormatException($"Erro léxico em {line}:{column}: símbolo inválido ou literal/comentário incompleto.");

            string value = match.Value;
            if (!match.Groups["space"].Success && !match.Groups["line"].Success && !match.Groups["block"].Success)
            {
                TokenType type;
                if (match.Groups["identifier"].Success)
                    type = Keywords.TryGetValue(value, out var keyword) ? keyword : TokenType.Identifier;
                else if (match.Groups["integer"].Success) type = TokenType.Integer;
                else if (match.Groups["decimal"].Success) type = TokenType.Decimal;
                else if (match.Groups["text"].Success) type = TokenType.Text;
                else type = Symbols[value];
                tokens.Add(new Token(type, value, line, column));
            }

            foreach (char c in value)
            {
                if (c == '\n') { line++; column = 1; }
                else column++;
            }
            index += value.Length;
        }
        tokens.Add(new Token(TokenType.End, "", line, column));
        return tokens;
    }
}
