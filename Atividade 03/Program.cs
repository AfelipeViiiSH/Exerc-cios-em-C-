/* ATIVIDADE 03

Peça duas notas, em seguida realize a média e retorne a situação

7 - 10 = Aprovado(a)
5 - 6.9 = Em recuperação
0 - 4.9 = Reprovado(a)

*/

// Obter o valor das notas

Console.WriteLine("Digite a primeira nota");
double nota1 = Convert.ToDouble(Console.ReadLine()); 


// Obter o valor da segunda nota

Console.WriteLine("Digite a segunda nota");
double nota2 = Convert.ToDouble(Console.ReadLine());

// Realizar a média

double media = (nota1 + nota2) / 2;

// Situação 

if (media >= 7)
{
    Console.WriteLine($"Aprovado(a) com média {media}");
}
else if (media <= 5)
{
    Console.WriteLine($"Em recuperação com média{media}");
}
else 
{
    Console.WriteLine($"Reprovado com média{media}");
}