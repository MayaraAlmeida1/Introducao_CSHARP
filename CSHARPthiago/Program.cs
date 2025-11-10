//* PONTEIROS - Endereços de memória das variáveis (onde eles estão apontando - para um endereço de memória)

namespace CSHARPthiago;

class Program
{
    static unsafe void Main(string[] args) // "unsafe" - tira a segurança desse programa - manipulação de valores direto na memória ram
    {
        int variavelA = 10;
        Console.WriteLine($"variavel: {variavelA}");

        int* ponteiro = &variavelA; //crianção do ponteiro utilizando o asterisco "*", que amarzena o endereço "&" da variávelA
        Console.WriteLine($"Endereço da memória {(ulong)ponteiro}"); // "(ulong)" - faz um casting no ponteiro mudando seu tipo, para poder imprimir no console

        Console.WriteLine($"A variável {variavelA} está amarzenada no endereço de memória {(ulong)ponteiro}.");

        *ponteiro = 75; // mudou o conteúdo (valor) da variável pelo ponteiro
        Console.WriteLine($"variavel: {variavelA}");

        int[] numeros = {10, 20, 30, 40}; // Criação de vetor
        
        fixed (int* pArray = numeros) // Fixou o endereço da memória do array "numeros" criando o ponteiro "pArray" e utilizando o fixed para fixar, enqunato o ponteiro estiver em uso no bloco de códigos
        {
            Console.WriteLine($"Endereço do array: {(ulong)pArray}");
            Console.WriteLine($"pArray[0] = {*(pArray)}"); // Ver a posição 0 do array "numeros"
            Console.WriteLine($"pArray[1] = {*(pArray + 1)}"); // Para ver a posição 1 desse array soma a posição original(0) com 1
            Console.WriteLine($"pArray[2] = {*(pArray + 2)}");
            Console.WriteLine($"pArray[3] = {*(pArray + 3)}");
            Console.WriteLine($"pArray[4] = {*(pArray + 4)}"); // Essa posição não existe portanto resulta em 0
        }
    }
}
