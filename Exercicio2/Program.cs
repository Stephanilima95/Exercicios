// See https://aka.ms/new-console-template for more information

// Desenvolva um programa que recebe do usuário, o placar de um jogo de futebol (os gols de cada time) e informa se o resultado foi um empate, se a vitória foi do primeiro time ou do segundo time.

using System;

        int golsTimeA, golsTimeB;

        // Solicita os gols do Time A
        Console.Write("Digite o número de gols do Time A: ");
        golsTimeA = int.Parse(Console.ReadLine());

        // Solicita os gols do Time B
        Console.Write("Digite o número de gols do Time B: ");
        golsTimeB = int.Parse(Console.ReadLine());

        // Verifica e informa o resultado
        if (golsTimeA == golsTimeB)
        {
            Console.WriteLine("O resultado foi um EMPATE!");
        }
        else if (golsTimeA > golsTimeB)
        {
            Console.WriteLine("O Time A venceu o jogo!");
        }
        else
        {
            Console.WriteLine("O Time B venceu o jogo!");
        }



