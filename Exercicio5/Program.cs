// See https://aka.ms/new-console-template for more information

Console.WriteLine("Hello, World!");

//As maçãs custam R$ 0,30 cada se forem compradas menos do que uma dúzia, e R$ 0,25 se forem compradas pelo menos doze. Escreva um programa que leia o número de maçãs compradas, calcule e escreva o valor total da compra.
int CalculaMacas
{
   
        Console.Write("Digite o número de maçãs compradas: ");
        int.Parse(Console.ReadLine());

        decimal valorTotal;

        if (quantidadeMacas < 12)
        {
            valorTotal = quantidadeMacas * 0.30m; // Adicionado 'm' para indicar um literal decimal
        }
        else
        {
            valorTotal = quantidadeMacas * 0.25m; // Adicionado 'm' para indicar um literal decimal
        }

        Console.WriteLine($"O valor total da compra é: R$ {valorTotal:F2}");
    }

