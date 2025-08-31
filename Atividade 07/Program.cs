// Pedir 3 numeros inteiros e retornar qual deles é o menor


// Primeiro numero
Console.WriteLine("Digite o primeiro numero");
int numero1 = Convert.ToInt16(Console.ReadLine());

// Segundo numero
Console.WriteLine("Digite o segundo numero");
int numero2 = Convert.ToInt16(Console.ReadLine());

// Terceiro numero
Console.WriteLine("Digite o terceiro numero");
int numero3 = Convert.ToInt16(Console.ReadLine());


int menor = numero1;

if (numero2 < menor)
{
    menor = numero2;
}

if (numero3 < menor)
{
    menor = numero3;
}

// Retorno
Console.WriteLine($"O numero é 5{menor}");