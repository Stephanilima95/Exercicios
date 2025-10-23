// See https://aka.ms/new-console-template for more information

using System;

class Program
{
    static void Main()
    {
        int opcao;

        do
        {
            Console.WriteLine("\nEscolha o exercício para executar:");
            Console.WriteLine("1) Orçamento");
            Console.WriteLine("2) Jogo de Futebol");
            Console.WriteLine("3) Triângulo");
            Console.WriteLine("4) Senha");
            Console.WriteLine("5) Maçãs");
            Console.WriteLine("6) Média e Frequência");
            Console.WriteLine("0) Sair");

            Console.Write("Digite sua opção: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1: Ex1(); break;
                case 2: Ex2(); break;
                case 3: Ex3(); break;
                case 4: Ex4(); break;
                case 5: Ex5(); break;
                case 6: Ex6(); break;
                case 0:
                    Console.WriteLine("Você escolheu sair - Obrigado por usar o programa!");
                    break;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }

        } while (opcao != 0);
    }

    // Exercício 1
    static void Ex1()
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

    // Exercício 2
    static void Ex2()
    {
        Console.Write("Digite o número de gols do Time A: ");
        int golsA = int.Parse(Console.ReadLine());

        Console.Write("Digite o número de gols do Time B: ");
        int golsB = int.Parse(Console.ReadLine());

        if (golsA == golsB)
            Console.WriteLine("O resultado foi um EMPATE!");
        else if (golsA > golsB)
            Console.WriteLine("O Time A venceu o jogo!");
        else
            Console.WriteLine("O Time B venceu o jogo!");
    }

    // Exercício 3
    static void Ex3()
    {
        Console.Write("Digite a medida do primeiro lado: ");
        double lado1 = double.Parse(Console.ReadLine());

        Console.Write("Digite a medida do segundo lado: ");
        double lado2 = double.Parse(Console.ReadLine());

        Console.Write("Digite a medida do terceiro lado: ");
        double lado3 = double.Parse(Console.ReadLine());

        if ((lado1 + lado2 <= lado3) || (lado1 + lado3 <= lado2) || (lado2 + lado3 <= lado1))
        {
            Console.WriteLine("Os lados informados não formam um triângulo.");
        }
        else if (lado1 == lado2 && lado2 == lado3)
        {
            Console.WriteLine("O triângulo é Equilátero.");
        }
        else if (lado1 == lado2 || lado1 == lado3 || lado2 == lado3)
        {
            Console.WriteLine("O triângulo é Isósceles.");
        }
        else
        {
            Console.WriteLine("O triângulo é Escaleno.");
        }
    }

    // Exercício 4
    static void Ex4()
    {
        const int senhaCorreta = 1234;

        Console.Write("Digite a senha: ");
        int senhaDigitada = int.Parse(Console.ReadLine());

        if (senhaDigitada == senhaCorreta)
            Console.WriteLine("ACESSO PERMITIDO");
        else
            Console.WriteLine("ACESSO NEGADO");
    }

    // Exercício 5
    static void Ex5()
    {
        Console.Write("Digite o número de maçãs compradas: ");
        int quantidade = int.Parse(Console.ReadLine());

        decimal valorTotal = (quantidade < 12)
            ? quantidade * 0.30m
            : quantidade * 0.25m;

        Console.WriteLine($"O valor total da compra é: R$ {valorTotal:F2}");
    }

    // Exercício 6
    static void Ex6()
    {
        Console.Write("Digite a média do aluno: ");
        double media = double.Parse(Console.ReadLine());

        Console.Write("Digite a frequência do aluno (em %): ");
        double frequencia = double.Parse(Console.ReadLine());

        if (frequencia < 75)
            Console.WriteLine("Aluno REPROVADO por frequência.");
        else if (media >= 7.0)
            Console.WriteLine("Aluno APROVADO.");
        else if (media >= 3.0)
            Console.WriteLine("Aluno em RECUPERAÇÃO.");
        else
            Console.WriteLine("Aluno REPROVADO por média.");
    }
}

