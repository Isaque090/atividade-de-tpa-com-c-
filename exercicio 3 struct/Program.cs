using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exercicio_3_struct
{
    internal class Program
    {
        public struct carro
        {
           public string modelo,cor;
           public int ano;
        }
        static void Main(string[] args)
        {
            int menu;
            int a = 1;
            bool sair = false;
            int b = 0;

            carro[] carros = new carro[500];
            do
            {
                Console.Clear();
                Console.Write("1-cadastrar carro\n2-Consultar carro por ano de fabricação\n3-Consultar carro por modelo\n4-Consultar carro por cor\n5-Exibir todos os carros cadastrados\n6-Alterar algum dado de um carro\n7-Excluir um carro\n0-sair\n");
                Console.Write("Escolha uma opção:");
                menu = int.Parse(Console.ReadLine());

                switch (menu)
                {
                    case 1:
                        do
                        {
                            if (b < 500)
                            {
                                Console.Clear();
                                Console.Write("digite o modelo do carro:");
                                carros[b].modelo = Console.ReadLine();
                                Console.Write("digite a cor do carro:");
                                carros[b].cor = Console.ReadLine();
                                Console.Write("digite o ano do carro:");
                                carros[b].ano = int.Parse(Console.ReadLine());
                                b++;
                                Console.Write("voce deseja cadastrar mais um carro (S/N):");
                                string cadastro = Console.ReadLine();
                                if (cadastro == "N" || cadastro == "n" || cadastro == "não" || cadastro == "Não")
                                {
                                    sair = true;

                                }
                                else
                                {
                                    sair = false;
                                    a++;
                                }
                            }
                            else
                            {
                                Console.Write("O limite de 500 carros atingido!");
                                Console.ReadKey();
                                break;
                            }
                        }
                        while (sair == false);
                        sair = false;
                        break;

                    case 2:
                        bool sairano = false;
                        do
                        {
                            Console.Clear();
                            Console.Write("Qual ano do carro:");
                            int buscarano = int.Parse(Console.ReadLine());
                            bool verifica = false;
                            Console.WriteLine($"{"Nº",-5} {"Modelo",-18} {"Cor",-15} {"Ano",-6}");
                            for (int i = 0; i < b; i++)
                            {

                                if (carros[i].ano == buscarano)
                                {
                                    Console.WriteLine($"{i + 1,-5} {carros[i].modelo,-18} {carros[i].cor,-15} {carros[i].ano,-6}");
                                    verifica = true;
                                }
                            }
                            if (verifica == false)
                            {
                                Console.Clear();
                                Console.Write("\nNenhum carro encontrado");
                            }
                            Console.Write("\nvoce deseja buscar mais carros (S/N):");
                            string resposta = Console.ReadLine();
                            if (resposta == "N" || resposta == "n" || resposta == "não" || resposta == "Não")
                            {
                                sairano = true;
                            }
                            else
                            {
                                sairano = false;
                            }
                        } while (sairano == false);
                        break;

                    case 3:
                        bool sairmodelo = false;
                        do
                        {
                            Console.Clear();
                            Console.Write("Qual é o Modelo do carro:");
                            string buscarmodelo = Console.ReadLine();
                            bool verifica1 = false;

                            Console.WriteLine($"{"Nº",-5} {"Modelo",-18} {"Cor",-15} {"Ano",-6}");
                            for (int i = 0; i < b; i++)
                            {

                                if (carros[i].modelo == buscarmodelo)
                                {
                                    Console.WriteLine($"{i + 1,-5} {carros[i].modelo,-18} {carros[i].cor,-15} {carros[i].ano,-6}");
                                verifica1 = true;
                                }


                            }
                            if (verifica1 == false)
                            {
                                Console.Clear();
                                Console.Write("\nNenhum carro encontrado!");
                            }
                            Console.Write("\nvoce deseja buscar mais carros (S/N):");
                            string resposta1 = Console.ReadLine();
                            if (resposta1 == "N" || resposta1 == "n" || resposta1 == "não" || resposta1 == "Não")
                            {
                                sairmodelo = true;

                            }
                            else
                            {
                                sairmodelo = false;

                            }
                        } while (sairmodelo == false);



                        break;
                    case 4:
                        bool saircor = false;
                        do
                        {
                            Console.Clear();
                            Console.Write("Qual é a cor do carro:");
                            string buscarcor = Console.ReadLine();
                            bool verifica1 = false;

                            Console.WriteLine($"{"Nº",-5} {"Modelo",-18} {"Cor",-15} {"Ano",-6}");
                            for (int i = 0; i < b; i++)
                            {

                                if (carros[i].cor == buscarcor)
                                {
                                    Console.WriteLine($"{i + 1,-5} {carros[i].modelo,-18} {carros[i].cor,-15} {carros[i].ano,-6}");
                                verifica1 = true;
                                }


                            }
                            if (verifica1 == false)
                            {
                                Console.Clear();
                                Console.Write("\nNenhum carro encontrado!");
                            }
                            Console.Write("\nvoce deseja buscar mais carros (S/N):");
                            string resposta1 = Console.ReadLine();
                            if (resposta1 == "N" || resposta1 == "n" || resposta1 == "não" || resposta1 == "Não")
                            {
                                saircor = true;

                            }
                            else
                            {
                                saircor = false;

                            }
                        } while (saircor == false);
                        break;
                    case 5:
                        Console.Clear();
                        if (b == 0)
                        {
                            Console.Write("nenhum carro cadastrado!");
                            Console.Write("\nAperte qualquer tecla para sair...");
                            Console.ReadKey();
                            break;
                        }
                        else
                        {

                            Console.WriteLine($"{"Nº",-5} {"Modelo",-18} {"Cor",-15} {"Ano",-6}");

                            for (int i = 0; i < b; i++)
                            {
                                Console.WriteLine($"{i + 1,-5} {carros[i].modelo,-18} {carros[i].cor,-15} {carros[i].ano,-6}");
                            }
                            Console.Write("Aperte qualquer tecla para sair");
                            Console.ReadKey();
                        }
                        break;
                    case 6:
                        bool sairalterar = false;
                        do { 
                            Console.Clear();
                        int t;
                        if (b == 0)
                        {
                            Console.Write("nenhum carro cadastrado!");
                            Console.Write("\nAperte qualquer tecla para sair...");
                            Console.ReadKey();
                            break;
                        }
                        else
                        {
                                Console.WriteLine($"{"Nº",-5} {"Modelo",-18} {"Cor",-15} {"Ano",-6}");

                                for (int i = 0; i < b; i++)
                                {
                                    Console.WriteLine($"{i + 1,-5} {carros[i].modelo,-18} {carros[i].cor,-15} {carros[i].ano,-6}");
                                }

                                Console.Write("Escolha o carro de acordo com o numero:");
                            t = int.Parse(Console.ReadLine());
                            int l = t - 1;
                       
                            int alterar;
                            do
                            {
                                    Console.Clear();
                                    Console.Write("1-Modelo\n2-Cor\n3-Ano\n4-tudo\n0-Sair");
                                Console.Write("Esclha uma opção:");
                                alterar = int.Parse(Console.ReadLine());
                                switch (alterar)
                                {
                                    case 1:
                                            Console.Clear();
                                            Console.Write("Novo modelo:");
                                        carros[l].modelo = Console.ReadLine();
                                        Console.WriteLine("Modelo alterado com sucesso!");

                                        break;
                                    case 2:
                                            Console.Clear();
                                            Console.Write("Nova cor:");
                                        carros[l].cor = Console.ReadLine();
                                        Console.WriteLine("cor alterada com sucesso!");

                                        break;
                                    case 3:
                                            Console.Clear();
                                            Console.Write("Novo ano:");
                                        carros[l].ano = int.Parse(Console.ReadLine());
                                        Console.WriteLine("ano alterado com sucesso!");

                                        break;
                                    case 4:
                                            Console.Clear();
                                            Console.Write("Novo modelo:");
                                        carros[l].modelo = Console.ReadLine();
                                        Console.Write("Nova cor:");
                                        carros[l].cor = Console.ReadLine();
                                        Console.Write("Novo ano:");
                                        carros[l].ano = int.Parse(Console.ReadLine());

                                        Console.WriteLine("Dados alterados com sucesso!");


                                        break;
                                    case 0:

                                        break;

                                }
                            } while (alterar != 0);

                                Console.Clear();
                                Console.Write("\nvoce deseja alterar mais carro (S/N):");
                            string resposta6 = Console.ReadLine();
                            if (resposta6 == "S" || resposta6 == "s" || resposta6 == "sim" || resposta6 == "Sim")
                            {
                                sairalterar = false;

                            }
                            else
                            {
                                sairalterar = true;

                            }
                        }
                           
                        
                            

                        } while (sairalterar == false);
                        break;

                    case 7:              
                        do
                        {
                            Console.Clear();
                            int t;
                            if (b == 0)
                            {
                                Console.Write("nenhum carro cadastrado!");
                                Console.Write("\nAperte qualquer tecla para sair...");
                                Console.ReadKey();
                                break;
                            }
                            else
                            {
                                Console.WriteLine($"{"Nº",-5} {"Modelo",-18} {"Cor",-15} {"Ano",-6}");
                               
                                for (int i = 0; i < b; i++)
                                {
                                    Console.WriteLine($"{i + 1,-5} {carros[i].modelo,-18} {carros[i].cor,-15} {carros[i].ano,-6}");
                                }

                                Console.Write("Escolha o carro de acordo com o numero:");
                                t = int.Parse(Console.ReadLine());
                                int l = t - 1;
                                Console.Clear();
                                for (int i = l; i < b-1; i++)
                                {
                                    carros[i] = carros[i+1];
                             
                                }
                                b--;
                                Console.Write($"\nCarro Nº{t} excluido com sucesso!");




                                Console.Write("\nvoce deseja excluir mais algum carro (S/N):");
                                string resposta6 = Console.ReadLine();
                                if (resposta6 == "S" || resposta6 == "s" || resposta6 == "sim" || resposta6 == "Sim")
                                {
                                    sairalterar = false;

                                }
                                else
                                {
                                    sairalterar = true;

                                } 
                            }

                        } while (sairalterar == false);
                        break;
                }

            

            } while (menu != 0);

        }
    }
}
