// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

//4) Escreva     um     programa     que     verifique     a     validade     de     uma     senha     fornecida pelo     usuário.     A     senha     válida     é     o     número     1234.    Devem     ser    impressas     as    seguintes     mensagens:     
// - ACESSO    PERMITIDO    caso    a    senha    seja    válida.     
//- ACESSO    NEGADO    caso    a    senha    seja    inválida  

         {
        const int senhaCorreta = 1234;

        Console.Write("Digite a senha: ");
        int senhaDigitada = int.Parse(Console.ReadLine());

        if (senhaDigitada == senhaCorreta)
            Console.WriteLine("ACESSO PERMITIDO");
        else
            Console.WriteLine("ACESSO NEGADO");
    }

