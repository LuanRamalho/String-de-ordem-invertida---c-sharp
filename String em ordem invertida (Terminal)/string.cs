using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.Write("Digite uma frase ou palavra: ");
        string entrada = Console.ReadLine();

        if (string.IsNullOrEmpty(entrada))
        {
            Console.WriteLine("Entrada inválida.");
            return;
        }

        string resultado = InverterString(entrada);

        Console.WriteLine("\nString invertida:");
        Console.WriteLine(resultado);
    }

    static string InverterString(string texto)
    {
        // Usamos StringBuilder para performance, 
        // já que strings em C# são imutáveis.
        StringBuilder sb = new StringBuilder(texto.Length);

        for (int i = texto.Length - 1; i >= 0; i--)
        {
            sb.Append(texto[i]);
        }

        return sb.ToString();
    }
}