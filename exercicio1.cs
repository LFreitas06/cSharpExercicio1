using System;

class Estudo2
{
    static void Main(string[] args)
    {
        Console.Write("Informe um número inteiro: ");
        int numero = int.Parse(Console.ReadLine());

        Console.Write("Informe um segundo número inteiro: ");
        int numero2 = int.Parse(Console.ReadLine());

        int soma = numero + numero2;

        Console.WriteLine($"A soma dos números {numero} e {numero2} é igual a {soma}");
    }
}
