using System.Text;

namespace Transpilador;

internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length is < 1 or > 2)
        {
            Console.Error.WriteLine("Uso: dotnet run --project src -- <entrada.cs> [pasta-saida|--tokens|--ast]");
            return 1;
        }
        try
        {
            string source = File.ReadAllText(args[0]);
            List<Token> tokens = new Lexer().Tokenize(source);
            if (args.Length == 2 && args[1] == "--tokens")
            {
                foreach (Token token in tokens) Console.WriteLine(token);
                return 0;
            }
            ProgramNode program = new Parser(tokens).Parse();
            if (args.Length == 2 && args[1] == "--ast")
            {
                Console.WriteLine($"Análise sintática concluída: classe {program.Name}, {program.Body.Statements.Count} comandos no bloco principal.");
                return 0;
            }
            string java = new JavaGenerator().Generate(program);
            string folder = args.Length == 2 ? args[1] : "saida";
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, program.Name + ".java");
            File.WriteAllText(path, java, new UTF8Encoding(false));
            Console.WriteLine($"Transpilação concluída: {path}");
            Console.WriteLine(java);
            return 0;
        }
        catch (Exception ex) when (ex is FormatException or IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine(ex.Message);
            return 1;
        }
    }
}
