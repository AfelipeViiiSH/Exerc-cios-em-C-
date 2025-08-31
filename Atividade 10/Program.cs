// Peça um valor monetário e escolha a moeda de conversão e retorne o valor convertido.

Console.WriteLine("Digite um valor monetário");
double valor = Convert.ToDouble(Console.ReadLine());

// Selecionar o tipo de conversão
Console.WriteLine("Selecione o tipo de conversão");
Console.WriteLine("1 Real para dolar");
Console.WriteLine("2 Dolar para real");
int tipo = Convert.ToInt16(Console.ReadLine());

// Verificação

if (tipo == 1)
{
    Console.WriteLine($"Dolar: {valor / 5}");
}
else
{
    Console.WriteLine($"Real: {valor * 5}");
}