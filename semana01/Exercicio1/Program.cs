using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Qual o seu primeiro nome? ");
        string primeironome = Console.ReadLine();

        Console.Write("Qual o seu sobrenome? ");
        string sobrenome = Console.ReadLine();

         Console.WriteLine($"Seu nome é {sobrenome}, {primeironome} {sobrenome}.");


    }
}