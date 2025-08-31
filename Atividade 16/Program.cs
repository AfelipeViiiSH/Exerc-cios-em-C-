// Peça um numero inteiro, em seguida crie uma estrutura de repetição 
// que deverá se inicar pelo numero 1 e finalizar pelo numero informado
// Retorne a quantidade de pares e ímpares

// Contadores
int pares = 0;
int impares = 0;

// Obter um numero
Console.WriteLine("Digite um numero inteiro");
int numero = Convert.ToInt16(Console.ReadLine());

// Estrutura de repetição
for (int indice = 1; indice <= numero; indice++)
{
    // Condicional
    if (indice % 2 == 0)
    {
        pares++;
    }
    else
    {
        impares++;
    }

}
// Exibir a quantidade de pares e impares

Console.WriteLine("Numeros pares: " + pares);
Console.WriteLine("Numeros impares: " + impares);

