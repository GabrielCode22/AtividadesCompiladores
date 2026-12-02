
using System;
using System.Text;

namespace CompiladorLL1
{
    public class AnalisadorSintatico
    {
        private readonly string _entrada;
        private int _pos;

        public AnalisadorSintatico(string entrada)
        {
            _entrada = entrada.Replace(" ", "") + "$";
            _pos = 0;
        }

        private char Atual =>
            _pos < _entrada.Length ? _entrada[_pos] : '\0';

        private void Consumir(char esperado)
        {
            if (Atual == esperado)
            {
                _pos++;
            }
            else
            {
                throw new FormatException(
                    $"Erro sintático na posição {_pos + 1}: esperado '{esperado}', mas encontrado '{Atual}'."
                );
            }
        }

        public string Analisar()
        {
            _pos = 0;

            string codigoTraduzido = S();

            Consumir('$');

            if (_pos != _entrada.Length)
            {
                throw new FormatException(
                    $"Símbolos inesperados após o final da cadeia na posição {_pos + 1}."
                );
            }

            var javaBuilder = new StringBuilder();

            javaBuilder.AppendLine("public class ProgramaGerado {");
            javaBuilder.AppendLine("    public static void main(String[] args) {");
            javaBuilder.AppendLine($"        System.out.println(\"{codigoTraduzido}\");");
            javaBuilder.AppendLine("    }");
            javaBuilder.AppendLine("}");

            return javaBuilder.ToString();
        }

        private string S()
        {
            if (Atual == 'a')
            {
                Consumir('a');
                Consumir('[');

                string a = A();

                Consumir(']');

                string sLinha = S_Linha();

                return $"a[{a}]{sLinha}";
            }
            else if (Atual == 'c' || Atual == ':' ||
                     Atual == '[' || Atual == '$')
            {
                string c = C();
                string b1 = B1();

                return $"{c}{b1}";
            }

            throw new FormatException(
                $"Erro em S na posição {_pos + 1}: token inesperado '{Atual}'."
            );
        }

        private string S_Linha()
        {
            if (Atual == '[')
            {
                Consumir('[');

                string a = A();

                Consumir(']');

                string sLinha = S_Linha();

                return $"[{a}]{sLinha}";
            }
            else if (Atual == ']' || Atual == '$')
            {
                return string.Empty;
            }

            throw new FormatException(
                $"Erro em S' na posição {_pos + 1}: token inesperado '{Atual}'."
            );
        }

        private string B1()
        {
            if (Atual == ':')
            {
                Consumir(':');

                string c = C();
                string sLinha = S_Linha();

                return $":{c}{sLinha}";
            }
            else if (Atual == '[' || Atual == '$')
            {
                return S_Linha();
            }

            throw new FormatException(
                $"Erro em B1 na posição {_pos + 1}: token inesperado '{Atual}'."
            );
        }

        private string A()
        {
            if (Atual == 'a')
            {
                Consumir('a');
                Consumir('[');

                string a = A();

                Consumir(']');

                string sLinha = S_Linha();

                return $"a[{a}]{sLinha}";
            }
            else if (Atual == 'c' || Atual == ':' ||
                     Atual == '[' || Atual == ']')
            {
                string c = C();
                string a1 = A1();

                return $"{c}{a1}";
            }

            throw new FormatException(
                $"Erro em A na posição {_pos + 1}: token inesperado '{Atual}'."
            );
        }

        private string A1()
        {
            if (Atual == ':')
            {
                Consumir(':');

                string c = C();
                string a2 = A2();

                return $":{c}{a2}";
            }
            else if (Atual == '[' || Atual == ']')
            {
                return A2();
            }

            throw new FormatException(
                $"Erro em A1 na posição {_pos + 1}: token inesperado '{Atual}'."
            );
        }

        private string A2()
        {
            if (Atual == '[' || Atual == ']')
            {
                return S_Linha();
            }

            throw new FormatException(
                $"Erro em A2 na posição {_pos + 1}: token inesperado '{Atual}'."
            );
        }

        private string C()
        {
            if (Atual == 'c')
            {
                Consumir('c');

                return "c";
            }
            else if (Atual == ':' || Atual == '[' ||
                     Atual == ']' || Atual == '$')
            {
                return string.Empty;
            }

            throw new FormatException(
                $"Erro em C na posição {_pos + 1}: token inesperado '{Atual}'."
            );
        }
    }

    class Program
    {
        static void Main()
        {
            string[] testes =
            {
                "a[c:c][]",
                "a[c:ca]]"
            };

            foreach (string entrada in testes)
            {
                Console.WriteLine($"=== Analisando: {entrada} ===");

                try
                {
                    var parser = new AnalisadorSintatico(entrada);

                    string saidaJava = parser.Analisar();

                    Console.WriteLine("Status: ACEITA");
                    Console.WriteLine("Saída Java Gerada:");
                    Console.WriteLine(saidaJava);
                }
                catch (FormatException ex)
                {
                    Console.WriteLine("Status: REJEITADA");
                    Console.WriteLine(ex.Message);
                }

                Console.WriteLine();
            }
        }
    }
}
