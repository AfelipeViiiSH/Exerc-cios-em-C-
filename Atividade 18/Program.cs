/* Sistema para gerenciar médias escolaes
 Em uma estrutura de repetição, peça duas notas.
 Após obter as notas, retorne a média e a situação (>=7 aprovado e <7 reprovado)
 Depois de exibir a situação, pergunte se deseja cadastrar mais algum aluno.
 Ao sair do laço derepetição, exiba a quantidade de alunos aprovados e reprovados.
*/

// Variaveis

int aprovados = 0;
int reprovados = 0;
int continuar = 0;

// Estrutura de repetição
do
{
    // Obter a primeira nota
    Console.WriteLine("Informe a primeira nota");
    double nota1 = Convert.ToDouble(Console.ReadLine());

    // Obter a segunda nota
    Console.WriteLine("Informe a segunda nota");
    double nota2 = Convert.ToDouble(Console.ReadLine());

    // Média das notas
    double media = (nota1 + nota2) / 2;

    // Verificação

    if (media >= 7)
    {
        aprovados++;
        Console.WriteLine($"Aprovado com média {media}");
    }
    else
    {
        reprovados++;
        Console.WriteLine($"Reprovado com média {media}");
    }

    // Verificar se deseja continuar
    Console.WriteLine("Deseja cadastrar um novo aluno?");
    Console.WriteLine("1 - Cadastrar novo aluno");
    Console.WriteLine("2 - Finalizar");

    continuar = Convert.ToInt16(Console.ReadLine());

}
while (continuar != 2);

// Exibir quantidade de aprovados e reprovados
Console.WriteLine("Aprovados: " + aprovados);
Console.WriteLine("Reprovados: " + reprovados);

