using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exercicio_2_struct
{
    internal class Program
    {
        public struct  aluno
        {
            public string nome;
            public double media;
            public double[] notas;
           
        }


        static void Main(string[] args)
        {

            aluno[] alunos = new aluno[15];
            for (int i = 0; i < alunos.Length; i++)
            {
                alunos[i].notas = new double[2];

                Console.Write("digite o nome do aluno:");
                alunos[i].nome = Console.ReadLine();
                for (int a = 0; a < alunos[i].notas.Length; a++)
                { 
                    Console.Write($"digite a {a+1} nota do aluno:");    
                    alunos[i].notas[a] =double.Parse(Console.ReadLine());
                    
                }
                alunos[i].media = (alunos[i].notas[0] + alunos[i].notas[1]) / 2.0;

            }
            Console.WriteLine("-----Boletim-----");
            Console.WriteLine($"  {"nome",-10} {"nota1",-10} {"nota2",-10} {"media",-10} {"situação",-10}");
            for (int i = 0; i < alunos.Length; i++)
            {
                if (alunos[i].media >= 7.00)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine($"    {alunos[i].nome,-10} {alunos[i].notas[0],-10} {alunos[i].notas[1],-10} {alunos[i].media,-9}{"Aprovado",-10} ");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"    {alunos[i].nome,-10} {alunos[i].notas[0],-10} {alunos[i].notas[1],-10} {alunos[i].media,-9}{"Reprovado",-10} ");
                }
            }



            Console.ReadKey(); 
        }

    }
}
