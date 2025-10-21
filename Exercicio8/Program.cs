// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

//Faça uma alteração no programa acima do menu para que ele funcione em loop. Pra isso utilize o laço do while do c#.

string opcao; // Declaração da variável como string para receber a entrada
do
{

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

 opcao = Console.ReadLine();
   

    switch (opcao)
    {
        case "1":
            Console.WriteLine($"Voce escolheu a opção 1 - Opção 1");
            break;
        case "2":
            Console.WriteLine($"Voce escolheu a opção 2 - Opção 2 ");
            break;
        case "3":
            Console.WriteLine($"Voce escolheu a opção 3 - Opção 3 ");
            break;
        case "0":
            Console.WriteLine($"Voce escolheu a opção 0 - Sair ");
            break;
        default:
            Console.WriteLine("Nao temos essa Opção ");
            break;
    }
} while (opcao != "0"); // Continua o loop enquanto a opção não for "0"
