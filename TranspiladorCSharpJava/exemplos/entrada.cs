using System;

class Programa
{
    static void Main()
    {
        int a = 10;
        int b = 20;
        int resultado = a + b;
        string mensagem = "Resultado:";
        bool ativo = true;
        double media = (a + b + 1) / 2.0;
        resultado = resultado * 2 - 30;
        Console.WriteLine(mensagem);
        Console.WriteLine(resultado);
        Console.WriteLine(media);
        if (ativo && (resultado >= 30 || !ativo))
        {
            Console.WriteLine("Programa finalizado");
        }
        else
        {
            Console.WriteLine("Programa interrompido");
        }
    }
}
