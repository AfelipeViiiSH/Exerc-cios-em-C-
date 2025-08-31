// Peça diversos numeros inteiros até que seja informado o numero 0
// Ao sair da estrutura de repetição, exiba a soma dos valores

int numero = 0;
int soma = 0;

// Estrutura de repetição

do
{
    Console.WriteLine("Digite um numero inteiro");
    numero = Convert.ToInt16(Console.ReadLine());

    soma += numero;

}
while (numero != 0);

// Exibição da soma
Console.WriteLine($"A soma dos valores é {soma}");