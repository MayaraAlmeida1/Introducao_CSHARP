using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace introducaoC_; 

class Program //Classe pirncipal do projeto 
{
    static void Main(string[] args)
    {
        Console.WriteLine("Bem vindo(a) ao sistema."); //Como se fosse um print no console 

        //* ENTRADA DE DADOS - receber dados do usuário
        Console.Write("Digite seu nome: ");
        string nome = Console.ReadLine(); //variavel que recebe o dado passado pelo usuário

        Console.Write("Digite sua idade: ");
        int idade = int.Parse(Console.ReadLine()); //.Parse - para transformar a informção recebida em número inteiro

        Console.WriteLine($"\nOlá, {nome}! Você tem {idade} anos.");

        if(idade < 18){
            Console.WriteLine("Você ainda é menor de idade.");
        } else {
            Console.WriteLine("Você já é menor de idade");
        }

        // //* CRIAÇÃO DE MENU
        Console.WriteLine("\nEscolha uma opção: ");
        Console.WriteLine("1 - Ver a tabuada de um número: ");
        Console.WriteLine("2 - Contar até um número: ");
        Console.WriteLine("3 - Sequência de Fibonacci: ");
        Console.WriteLine("4 - Sair");
        Console.Write("\nDigite a sua opção: "); //Somente o Write não pula a linha, WriteLine pula

        int opcao = int.Parse(Console.ReadLine());

        switch(opcao){

            case 1:
                Console.Write("\nDigite o número desejado: ");
                int numerotabuada = int.Parse(Console.ReadLine());
                Console.WriteLine($"Tabuado do {numerotabuada}:");

                for(int i = 1; i<= 10; i++){
                    Console.WriteLine($"{numerotabuada} x {i} = {numerotabuada*i}");
                }
            break;

            case 2: 
                Console.Write("\nDigite o número desejado: ");
                int numeroSequencia = int.Parse(Console.ReadLine());
                Console.WriteLine($"Sequência até {numeroSequencia}");

                for(int i = 1; i <= numeroSequencia; i++){
                    Console.WriteLine(i);
                }
            break;

            case 3:
                Console.WriteLine("\nOlá, montaremos a sequência de Fibonacci até o número digitado!");
                Console.Write("Digite o número: ");

                int numeroLimite = int.Parse(Console.ReadLine());
                int numeroAnterior = 0;
                int numeroAtual = 1;
                int resultado = 0;

                Console.WriteLine(resultado);
                while(resultado <= numeroLimite){
                    
                    Console.WriteLine(numeroAtual);
                    resultado = numeroAnterior + numeroAtual;
                    numeroAnterior = numeroAtual;
                    numeroAtual = resultado;
                }
            break;

            case 4:
                Console.WriteLine("Até a próxima!");
            break;
        }
    }
}
