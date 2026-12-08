namespace Transpilador;

public sealed class Parser
{
    private readonly IReadOnlyList<Token> tokens;
    private int position;
    private Token Current => tokens[position];

    public Parser(IReadOnlyList<Token> tokens) => this.tokens = tokens;

    private Token Consume(TokenType type)
    {
        if (Current.Type != type)
            throw Error($"esperado {type}, encontrado '{Current.Lexeme}' ({Current.Type})");
        return tokens[position++];
    }

    private bool Match(TokenType type)
    {
        if (Current.Type != type) return false;
        position++;
        return true;
    }

    private FormatException Error(string message) =>
        new($"Erro sintático em {Current.Line}:{Current.Column}: {message}.");

    public ProgramNode Parse()
    {
        if (Match(TokenType.Using))
        {
            Consume(TokenType.System);
            Consume(TokenType.Semicolon);
        }
        Match(TokenType.Public);
        Consume(TokenType.Class);
        string name = Consume(TokenType.Identifier).Lexeme;
        Consume(TokenType.LeftBrace);
        Match(TokenType.Public);
        Consume(TokenType.Static);
        Consume(TokenType.Void);
        Consume(TokenType.Main);
        Consume(TokenType.LeftParen);
        Consume(TokenType.RightParen);
        Block body = ParseBlock();
        Consume(TokenType.RightBrace);
        Consume(TokenType.End);
        return new ProgramNode(name, body);
    }

    private Block ParseBlock()
    {
        Consume(TokenType.LeftBrace);
        var statements = new List<Statement>();
        while (Current.Type != TokenType.RightBrace)
        {
            if (Current.Type == TokenType.End) throw Error("bloco não encerrado");
            statements.Add(ParseStatement());
        }
        Consume(TokenType.RightBrace);
        return new Block(statements);
    }

    private Statement ParseStatement()
    {
        if (Current.Type is TokenType.Int or TokenType.Double or TokenType.Bool or TokenType.String)
        {
            Token type = Consume(Current.Type);
            Token name = Consume(TokenType.Identifier);
            Expression? value = Match(TokenType.Equal) ? ParseExpression() : null;
            Consume(TokenType.Semicolon);
            return new Declaration(type, name, value);
        }
        if (Current.Type == TokenType.Identifier)
        {
            Token name = Consume(TokenType.Identifier);
            Consume(TokenType.Equal);
            Expression value = ParseExpression();
            Consume(TokenType.Semicolon);
            return new Assignment(name, value);
        }
        if (Match(TokenType.Console))
        {
            Consume(TokenType.Dot);
            Consume(TokenType.WriteLine);
            Consume(TokenType.LeftParen);
            Expression value = ParseExpression();
            Consume(TokenType.RightParen);
            Consume(TokenType.Semicolon);
            return new Print(value);
        }
        if (Match(TokenType.If))
        {
            Consume(TokenType.LeftParen);
            Expression condition = ParseExpression();
            Consume(TokenType.RightParen);
            Block then = ParseBlock();
            Block? otherwise = Match(TokenType.Else) ? ParseBlock() : null;
            return new IfStatement(condition, then, otherwise);
        }
        throw Error("comando não suportado ou inválido");
    }

    private Expression ParseExpression() => ParseOr();
    private Expression ParseOr() => ParseBinary(ParseAnd, TokenType.Or);
    private Expression ParseAnd() => ParseBinary(ParseEquality, TokenType.And);
    private Expression ParseEquality() => ParseBinary(ParseRelation, TokenType.EqualEqual, TokenType.NotEqual);
    private Expression ParseRelation() => ParseBinary(ParseSum, TokenType.Greater, TokenType.GreaterEqual, TokenType.Less, TokenType.LessEqual);
    private Expression ParseSum() => ParseBinary(ParseProduct, TokenType.Plus, TokenType.Minus);
    private Expression ParseProduct() => ParseBinary(ParseUnary, TokenType.Star, TokenType.Slash, TokenType.Percent);

    private Expression ParseBinary(Func<Expression> next, params TokenType[] operators)
    {
        Expression left = next();
        while (operators.Contains(Current.Type))
        {
            Token op = Consume(Current.Type);
            left = new Binary(left, op, next());
        }
        return left;
    }

    private Expression ParseUnary()
    {
        if (Current.Type is TokenType.Not or TokenType.Minus or TokenType.Plus)
        {
            Token op = Consume(Current.Type);
            return new Unary(op, ParseUnary());
        }
        return ParsePrimary();
    }

    private Expression ParsePrimary()
    {
        if (Match(TokenType.LeftParen))
        {
            Expression inner = ParseExpression();
            Consume(TokenType.RightParen);
            return inner;
        }
        if (Current.Type is TokenType.Integer or TokenType.Decimal or TokenType.Text or TokenType.True or TokenType.False)
            return new Literal(Consume(Current.Type));
        if (Current.Type == TokenType.Identifier)
            return new Variable(Consume(TokenType.Identifier));
        throw Error("expressão inválida");
    }
}
