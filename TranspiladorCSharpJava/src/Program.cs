using Transpilador;

if (args.Length != 1)
{
    Console.Error.WriteLine("Informe o arquivo C# de entrada.");
    return 1;
}
try
{
    var tokens = new Lexer().Tokenize(File.ReadAllText(args[0]));
    ProgramNode program = new Parser(tokens).Parse();
    Console.WriteLine($"Classe: {program.Name}");
    Console.WriteLine($"Comandos no bloco principal: {program.Body.Statements.Count}");
    return 0;
}
catch (Exception ex) when (ex is FormatException or IOException or UnauthorizedAccessException)
{
    Console.Error.WriteLine(ex.Message);
    return 1;
}
