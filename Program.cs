// See https://aka.ms/new-console-template for more information
Console.WriteLine("Digite um número:");
string numero = Console.ReadLine();
 int N1 = int.Parse(numero);



    string resultado = N1 % 2 == 0 ? "Número par" : "Número ímpar";
Console.WriteLine(resultado);
