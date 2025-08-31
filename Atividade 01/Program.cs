/* ATIVIDADE 01 - Peça dois números inteiros, 
se forem iguais, realize a soma,
se forem diferentes, realize a multiplicação */

// Obter o primeiro valor
Console.WriteLine("Informe o primeiro numero");

int numero1 = Convert.ToInt16(Console.ReadLine());


// Obter o segundo valor
Console.WriteLine("Informe o segundo numero");

int numero2 = Convert.ToInt16(Console.ReadLine());

// Condicional

if (numero1 == numero2)
{
    Console.WriteLine($"O valor é {numero1 + numero2}");
}
else 
{
    Console.WriteLine($"O valor é {numero1 * numero2}"); 
}