// Peça dois numeros e exiba os valores informados
// EX: Se informados 2 e 5, o retorno será 2345



// Primeiro número
    Console.WriteLine("Digite o primeiro número");
    int numero1 = Convert.ToInt16(Console.ReadLine());

// Segundo número
    Console.WriteLine("Digite o segundo numero");
    int numero2 = Convert.ToInt16(Console.ReadLine());

//Estrutura de condição
if (numero1 < numero2)
{
    while (numero1 <= numero2)
    {

        Console.WriteLine(numero1);

        numero1++;

    }
}
else
{
    while (numero1 >= numero2)
    {

        Console.WriteLine(numero1);

        numero1--;

    }
}