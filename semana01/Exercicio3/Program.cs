using System;

class Program
{
    static void Main()
    {
        Console.Write("Qual é o número mágico? ");
        int numeroMagico = Convert.ToInt32(Console.ReadLine());

        Console.Write("Qual é o seu palpite? ");
        int palpite = Convert.ToInt32(Console.ReadLine());

        if (palpite < numeroMagico)
        {
            Console.WriteLine("Mais alto");
        }
        else if (palpite > numeroMagico)
        {
            Console.WriteLine("Mais baixo");
        }
        else
        {
            Console.WriteLine("Você adivinhou!");
        }
    }
}
