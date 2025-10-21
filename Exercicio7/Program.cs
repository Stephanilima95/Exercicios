// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

//7) Crie um menu de console igual ao exibido abaixo, utilizando a estrutra switch do c#:
//-------------------------------------------------------
//        Bem Vindo, Usuário
//-------------------------------------------------------
//Escolha uma opção no menu abaixo:
// 1) Opção 1
// 2) Opção 2
// 3) Opção 3
//0) Sair
//O programa deve exibir uma mensagem informando a opção que o usuário escolheu ou uma mensagem de opção Inválida.

// Variáveis
int opcao = -1;

    Console.WriteLine("|------------------------------|");
    Console.WriteLine("|                              |");
    Console.WriteLine("|      Bem Vindo, Usuário      |");
    Console.WriteLine("|                              |");
    Console.WriteLine("|------------------------------|");

    Console.WriteLine("Escolha uma opção no menu abaixo:");
    Console.WriteLine("1 - Opção 1");
    Console.WriteLine("2 - Opção 2");
    Console.WriteLine("3 - Opção 3");
    Console.WriteLine("0 - Sair");

opcao = int.Parse(Console.ReadLine());

switch (opcao)
{
    case 1:
    Console.WriteLine($"Voce escolheu a opção 1 - Opção 1");
    break;

    case 2:
    Console.WriteLine($"Voce escolheu a opção 2 - Opção 2");
    break;

    case 3:
    Console.WriteLine($"Voce escolheu a opção 3 - Opção 3");
    break;

    case 0:
    Console.WriteLine($"Voce escolheu a opção 0 - Sair");
        break;
    
    default:
    Console.WriteLine("Nao temos essa Opção");
    break;
}