//Carlos Alberto Pereira da Silva Filho
//João Vitor Alvernaz Mariano

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio_29_09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Menu();
        }
        public static void Menu()
        {
            int a = 3;
            do
            {
                Console.Clear();
                Console.Write("Qual função deseja Executar?\n" +
                    "1_ Exercicio 1\n" +
                    "2_ Exercicio 2\n" +
                    "3_ Sair\n" +
                    "Opção: ");
                a = Convert.ToInt32(Console.ReadLine());
                Console.Clear();
                switch (a)
                {
                    case 1:
                        Exercicio1 ();
                        break;
                    case 2:
                        Exercicio2();
                        break;
                    case 3:
                        Console.WriteLine("Muito obrigado!");
                        break;
                    default:
                        Console.WriteLine("Opção escolhida inexistente!");
                        break;
                }
                Console.WriteLine("\n------------- Pressione Enter para Continuar! ------------");
                Console.ReadLine();
                Console.Clear();
            } while (a != 3);
        }
        public static void Exercicio1()
        {
            int tamanho = 20;
            int[,] matriz = new int[tamanho, tamanho];
            Random rand = new Random();

            for(int i = 0; i < tamanho; i++)
            {
                for(int j = 0; j < tamanho; j++)
                {
                    int number = rand.Next(1, 500);

                    if (VerificarNum(matriz, number))
                    {
                        matriz[i,j] = number;
                    }
                    else
                    {
                        j--;
                    }
                }
            }

            Console.Write("Digite um número para verificar se ele existe na matriz: ");
            int numero = Convert.ToInt32(Console.ReadLine());

            ProcurarNum(matriz, tamanho, numero);

            Console.WriteLine("\n------------- Pressione Enter para continuar ---------------");
            Console.ReadLine();
            Console.Clear();
            ImprimirMatriz(matriz,tamanho);

        }
        public static void Exercicio2()
        {
            int qtdAlunos = 5;
            string[] alunos = new string[qtdAlunos];
            int[,] notasProva = new int[qtdAlunos, 4];

            for(int i = 0;i < qtdAlunos; i++)
            {
                Console.Write($"Informe o nome do aluno {i+1}º: ");
                alunos[i]= Convert.ToString(Console.ReadLine());
                for(int j = 0; j < 4; j++)
                {
                    Console.Write($"Digite a nota da {j+1}º prova: ");
                    notasProva[i, j] = Convert.ToInt32(Console.ReadLine());
                }
                Console.Clear();
            }
            ImprimirNomeNota(alunos, notasProva,qtdAlunos);
            ImprimirTudo(alunos, notasProva, qtdAlunos);
        }

        // Métodos Exercicio 1 --------------------------------------------
        public static void ProcurarNum(int[,] matriz,int tamanho, int num)
        {
            if(VerificarNum(matriz, num))
            {
                Console.WriteLine("Número não encontrado!");
            }
            else
            {
                for (int i = 0; i < tamanho; i++)
                {
                    for (int j = 0; j < tamanho; j++)
                    {
                        if (matriz[i,j] == num)
                        {
                            Console.WriteLine($"O número: {num} existe na linha {i+1} na coluna {j+1}");
                        }
                    }
                }
            }
        }
        public static void ImprimirMatriz(int[,] matriz, int tamanho)
        {
            for( int i = 0;i < tamanho; i++)
            {
                for(int j =0;j < tamanho; j++)
                {
                    if(matriz[i, j] < 10)
                    {
                        Console.Write($"{matriz[i, j]}   ");
                    }
                    else if(matriz[i, j] < 100)
                    {
                        Console.Write($"{matriz[i, j]}  ");
                    }
                    else
                    {
                        Console.Write($"{matriz[i, j]} ");
                    }
                    
                }
                Console.WriteLine("\n");
            }
        }

        public static bool VerificarNum(int[,] matriz, int num)
        {
            foreach (int item in matriz)
            {
                if (item == num)
                {
                    return false;
                }
            }
            return true;
        }

        // Métodos Exercicio 2 ----------------------------------------------

        public static void ImprimirNomeNota(string[] nomes, int[,] notas,int qtdAlunos)
        {
            for(int i = 0; i < qtdAlunos; i++)
            {
                Console.Write($"{nomes[i]}    ");
                for(int j =0; j < 4; j++)
                {
                    Console.Write($"{notas[i,j]}  ");
                }
                Console.WriteLine("\n");
            }
        }

        public static double[] CalcularMediaAluno(int[,] notas,int qtdAlunos)
        {
            double[] media = new double[qtdAlunos];
            for (int i = 0; i < qtdAlunos; i++)
            {
                for(int j =0; j < 4; j++)
                {
                    if(j == 0)
                    {
                        media[i] = notas[i, j];
                    }
                    else
                    {
                        media[i] = media[i] + notas[i, j];
                    }
                    
                }
                media[i] = media[i] / 4;
            }

            return media;
        }



        public static double[] CalcularMediaProva(int[,] notas, int qtdAlunos)
        {
            double[] media = new double[4];
            
            for(int i = 0; i < 4; i++)
            {
                for(int j = 0; j < qtdAlunos; j++)
                {
                    if(j == 0)
                    {
                        media[i] = notas[j, i];
                    }
                    else
                    {
                        media[i] = media[i] + notas[j, i];
                    }
                }
                media[i] = media[i] / qtdAlunos;
            }
            
            return media;
        }

        public static void ImprimirTudo(string[] nomes, int[,] notas,int qtdAlunos)
        {
            double[] mediaAluno = CalcularMediaAluno(notas, qtdAlunos);
            double[] mediaProvas = CalcularMediaProva(notas, qtdAlunos);

            for (int i = 0; i < qtdAlunos; i++)
            {
                Console.Write($"{nomes[i]}    ");
                for (int j = 0; j < 4; j++)
                {
                    Console.Write($"{notas[i, j]}  ");
                }
                Console.Write($"Media: {mediaAluno[i]}");
                Console.WriteLine("\n");
            }
            for(int i = 0;i< 4; i++)
            {
                Console.WriteLine($"Media da {i+1}º prova: {mediaProvas[i]}");
            }
        }
    }
}
