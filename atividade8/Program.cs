using System;
using MinhaBiblioteca;
class Exercicio8
{
    static int contarRaiosMesmoLocal(int[,] matriz)
    {
        int cont = 0;
        for (int i = 0; i < matriz.GetLength(0); i++)
            for (int j = 0; j < matriz.GetLength(1); j++)
                if (matriz[i, j] > 1)
                    cont++;
        return 0;
    }
    static void Main()
    {
        int x, y, quantRaios;
        int linhas, cols;
        Console.WriteLine("Quantidade de linhas e colunas da area:");
        linhas = int.Parse(Console.ReadLine());
        cols = int.Parse(Console.ReadLine());
        int[,] mapa = new int[linhas, cols];
        Console.Write("Qunatos raios foram anotados:");
        quantRaios = int.Parse(Console.ReadLine());
        for (int i = 0; i < quantRaios; i++)
        {
            Console.Write("Coordenadas que o raio caiu:");
        x = int.Parse(Console.ReadLine());
        y = int.Parse(Console.ReadLine());
        mapa[x,y]++;
        }
    Biblioteca.mostrarMatriz(mapa);
    int locaisComMaisRaios = contarRaiosMesmoLocal(mapa);
    Console.WriteLine($"Quantidade de locais atingidos por mais de um raio: {locaisComMaisRaios}");
    }
}
