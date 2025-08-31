// Peça os 3 lados de um triângulo e retorne seus tipos
// Equilátero, Isósceles ou Escaleno

Console.WriteLine("Digite o primeiro ângulo");
int lado1 = Convert.ToInt16(Console.ReadLine());

Console.WriteLine("Digite o segundo ângulo");
int lado2 = Convert.ToInt16(Console.ReadLine());

Console.WriteLine("Digite o terceiro ângulo");
int lado3 = Convert.ToInt16(Console.ReadLine());

// Condicionais

if (lado1 == lado2 && lado2 == lado3) // Use && para separar duas condições na mesma linha
{
    Console.WriteLine("Triângulo equilátero");
}

else if (lado1 == lado2 || lado1 == lado3 || lado3 == lado2) // O || significa "ou"
    Console.WriteLine("Triângulo Isósceles");

else
{
    Console.WriteLine("Triângulo Escaleno");
}