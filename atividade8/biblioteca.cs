using System;
namespace MinhaBiblioteca
{


    class Biblioteca
    {
        public static void gerarMatriz(int[,] matriz)
        {
            int linhas = matriz.GetLength(0);
            int cols = matriz.GetLength(1);
            Random rand = new Random();
            Console.WriteLine("Gernado matriz...");
            for (int i = 0; i < linhas; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matriz[i, j] = rand.Next(100);
                }//j
            }//i
        }
        public static void mostrarMatriz(int[,] matriz)
        {
            int linhas = matriz.GetLength(0);
            int cols = matriz.GetLength(1);
            Console.WriteLine("*** Matriz ***");
            for (int i = 0; i < linhas; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(matriz[i, j] + " | ");
                }// fim for j
                Console.WriteLine();
            }// fim for i     
        }
    }
}