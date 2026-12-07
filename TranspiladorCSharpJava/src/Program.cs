using Transpilador;

if (args.Length != 1)
{
    Console.Error.WriteLine("Informe o arquivo C# de entrada.");
    return 1;
}
try
{
    foreach (Token token in new Lexer().Tokenize(File.ReadAllText(args[0])))
        Console.WriteLine(token);
    return 0;
}
catch (Exception ex) when (ex is FormatException or IOException or UnauthorizedAccessException)
{
    Console.Error.WriteLine(ex.Message);
    return 1;
}
