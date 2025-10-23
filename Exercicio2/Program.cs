// See https://aka.ms/new-console-template for more information

// Desenvolva um programa que recebe do usuário, o placar de um jogo de futebol (os gols de cada time) e informa se o resultado foi um empate, se a vitória foi do primeiro time ou do segundo time.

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



