// See https://aka.ms/new-console-template for more information

Console.WriteLine("Hello, World!");

//As maçãs custam R$ 0,30 cada se forem compradas menos do que uma dúzia, e R$ 0,25 se forem compradas pelo menos doze. Escreva um programa que leia o número de maçãs compradas, calcule e escreva o valor total da compra.
{
        Console.Write("Digite o número de maçãs compradas: ");
        int quantidade = int.Parse(Console.ReadLine());

    decimal valorTotal = (quantidade < 12)
            ? quantidade * 0.30m
            : quantidade * 0.25m;

        Console.WriteLine($"O valor total da compra é: R$ {valorTotal:F2}");
    }

