// Retornar se o número é positivo, neutro ou negativo.

Console.WriteLine("Digite um número");
int numero = Convert.ToInt16(Console.ReadLine());

if
(numero == 0)
{
    Console.WriteLine("Numero neutro");
}

else if
(numero > 0)
{
    Console.WriteLine("Numero Positivo");
}

else
{
    Console.WriteLine("Numero negativo");
}