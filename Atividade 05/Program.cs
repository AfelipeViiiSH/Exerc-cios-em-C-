// Retornar ano bissexto

Console.WriteLine("Digite o ano");
int ano = Convert.ToInt16(Console.ReadLine());  // Variável será digitada pelo usuário

// Verificação ppr operador ternário

Console.WriteLine(ano % 4 ==0? "Ano bixessto" : "Ano não bissexto");
