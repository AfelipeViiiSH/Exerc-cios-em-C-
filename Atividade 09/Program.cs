// Peça um horário referente do de Brasília "0 até 23"
// Em seguida, liste 3 cidades e selecione uma.
// Retorne o horário da cidade selecionada.

using System.Diagnostics.Tracing;

Console.WriteLine("Digite um horário de 0 á 23h");
int hora = Convert.ToInt16(Console.ReadLine());

Console.WriteLine("Escolha uma cidade");
Console.WriteLine("1) Toquio");
Console.WriteLine("2) Lisboa");
Console.WriteLine("3) Paris");

int cidade = Convert.ToInt16(Console.ReadLine());


// Verificação usando estrutura de escolha SWITCH

switch (cidade)
{
    case 1:
        hora += 12;
        break;
    case 2:
        hora += 4;
        break;
    default:
        hora += 5;
        break;
}

// Verificação de horario fora 
if (hora > 23)
{
    Console.WriteLine(hora - 24);
}
else
{
    Console.WriteLine(hora);
}

