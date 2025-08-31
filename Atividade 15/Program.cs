// Será gerado um numero aleatorio entre 1 e 10, enquanto o usuario não acertar o numero, peça para informar o valor

Random random = new Random();

// Armazenar numero de 1 á 10
int numeroAleatorio = random.Next(1, 11);

// Exbição
Console.WriteLine(numeroAleatorio);

// Variável palpite
int palpite = 0;

// Estrutura de repetição
do
{
    Console.WriteLine("Informe um número");
    palpite = Convert.ToInt16(Console.ReadLine());
}
while (palpite != numeroAleatorio); // != significa diferente
