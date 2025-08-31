/* ATIVIDADE 04

Peça um dia do mês/ano e retorne o dia da semana

*/

Console.WriteLine("Digite a data");
int dia = Convert.ToInt16(Console.ReadLine());

// Verificação

if (dia == 6 || dia == 13 || dia == 20 || dia == 27)
{
    Console.WriteLine($"Segunda feira, dia {dia}");
}

else if (dia == 7 || dia == 14 || dia == 21 || dia == 28)
{
    Console.WriteLine($"Terça feira, dia {dia}");
}

else if (dia == 8 || dia == 15 || dia == 22 || dia == 29)
{
    Console.WriteLine($"Quarta feira, dia {dia}");
}

else if (dia == 9 || dia == 16 || dia == 23 || dia == 30)
{
    Console.WriteLine($"Quinta feira, dia {dia}");
}

else if (dia == 10 || dia == 17 || dia == 24 || dia == 31)
{
    Console.WriteLine($"Sexta feira, dia {dia}");
}

else if (dia == 11 || dia == 18 || dia == 25 || dia == 01)
{
    Console.WriteLine($"Sabado, dia {dia}");
}

else if (dia == 12 || dia == 19 || dia == 26 || dia == 02)
{
    Console.WriteLine($"Domingo, dia {dia}");
}

else
{
    Console.WriteLine("Data inválida");
}