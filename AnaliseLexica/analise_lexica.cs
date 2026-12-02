
using System;
using System.Text.RegularExpressions;

namespace ReconhecedorReferencias
{
    class Program
    {
        static void Main(string[] args)
        {
            string letra = @"[A-ZÁÀÂÃÉÊÍÓÔÕÚÜÇ]";

            string sobrenome = $@"{letra}{{2,}}";

            string sufixo =
                @"(?:FILHO|NETO|NETA|JUNIOR|JÚNIOR|SOBRINHO)";

            string blocoSobrenome =
                $@"{sobrenome}(?: {sufixo})?";

            string infixo =
                @"(?:de|da|do|dos|das|e)";

            string inicial = $@"{letra}\.";

            string prefixo =
                $@"(?:{infixo} )*";

            string continuacao =
                $@"(?:(?: {infixo})* {inicial})*";

            string finalNome =
                $@"(?:(?: {infixo})* (?:{letra} )?{infixo}\.)?";

            string sequenciaIniciais =
                $@"{prefixo}{inicial}{continuacao}{finalNome}";

            string autor =
                $@"{blocoSobrenome}, {sequenciaIniciais}";

            string padraoListaAutores =
                $@"\A{autor}(?:(?: {autor})*| et al\.)\z";

            Regex regexReferencias = new Regex(
                padraoListaAutores,
                RegexOptions.Compiled
            );

            string[] exemplosCorretos =
            {
                "SILVA, J.",
                "ALVES FILHO, S. et al.",
                "SOUZA, J. da S e.",
                "SILVA, J. M. PEREIRA NETO, A."
            };

            string[] exemplosIncorretos =
            {
                "S, J. M.",
                "Silva, J.",
                "ALVES, S. SILVA, M. et al.",
                "SOUZA J. da S."
            };

            Console.WriteLine("=== 4 EXEMPLOS CORRETOS ===\n");

            foreach (string exemplo in exemplosCorretos)
            {
                TestarCadeia(regexReferencias, exemplo, true);
            }

            Console.WriteLine("=== 4 EXEMPLOS INCORRETOS ===\n");

            foreach (string exemplo in exemplosIncorretos)
            {
                TestarCadeia(regexReferencias, exemplo, false);
            }
        }

        static void TestarCadeia(
            Regex regex, string entrada, bool esperado)
        {
            bool aceita = regex.IsMatch(entrada);

            string status =
                aceita ? "ACEITA" : "REJEITADA";

            string resultado =
                aceita == esperado ? "OK" : "FALHOU";

            Console.WriteLine($"Entrada: \"{entrada}\"");
            Console.WriteLine($"Saída: {status}");
            Console.WriteLine($"Teste: {resultado}\n");
        }
    }
}
