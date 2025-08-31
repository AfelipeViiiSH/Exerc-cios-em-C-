/* Crie um sistema de votação
Haverá quatro opçoes pra o eleitor escolher, sendo 3 candidatos e 
uma opçâo para finalizar a votação, exemplo:
1) Ana
2) Robson
3) Evandro
4) Sair

Ao finalizar a votação, exiba a quantidade de votos de cada 
candidato.
*/

// Variáveis
int ana = 0;
int robson = 0;
int evandro = 0;
int voto = 0;

// Estrutura de repetição
do
{
    // Obter o voto
    Console.WriteLine("Selecione um candidato");
    Console.WriteLine("1) Ana");
    Console.WriteLine("2) Robson");
    Console.WriteLine("3) Evandro");
    Console.WriteLine("4) Sair");
    voto = Convert.ToInt16(Console.ReadLine());

    // Estrutura de escolha
    switch (voto)
    {
        case 1:
            ana++;
            break;
        case 2:
            robson++;
            break;
        case 3:
            evandro++;
            break;
    }
}
while (voto != 4);

// Exibir a quantidade de votos

Console.WriteLine($"Ana teve: {ana} voto(s)");
Console.WriteLine($"Robson teve: {robson} voto(s)");
Console.WriteLine($"Evandro teve: {evandro} voto(s)");