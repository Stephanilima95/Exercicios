// See https://aka.ms/new-console-template for more information

// Faça um programa que o usuário informe o salário recebido e o total gasto. Deverá ser exibido na tela “Gastos dentro do orçamento” caso o valor gasto não ultrapasse o valor do salário e “Orçamento estourado” se o valor gasto ultrapassar o valor do salário.

{
        Console.Write("Qual o seu salário? ");
        double salario = double.Parse(Console.ReadLine());

        Console.Write("Quanto você gastou? ");
        double gasto = double.Parse(Console.ReadLine());

        if (gasto > salario)
            Console.WriteLine("Esse gasto ultrapassou o seu limite.");
        else
            Console.WriteLine("Você ainda tem limite.");
    }

