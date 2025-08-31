/* ATIVIDADE 02

Peça um número e retorne se é par ou ímpar 

*/

// Obter o número
Console.WriteLine("Escreva um número");
int numero = Convert.ToInt16(Console.ReadLine());

// Verificação

Console.WriteLine(numero % 2 == 0? "Par" : "Impar");  // Operador ternário