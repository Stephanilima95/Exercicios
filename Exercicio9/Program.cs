// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

//altere o exercício anterior para que cada opção escolhida pelo usuário seja respondida por uma função, ou seja, cada opção deve dar um Console.WriteLine() da opção escolhida.

Console.WriteLine($"Digite seu nome:");//pede o nome do usuário
string nomeUsuario = Console.ReadLine();//guarda o nome na variável
Cumprimento(nomeUsuario);//chama a função e passa o nome

string opcao = -1;

do
{//todo o programa aqui dentro
//desenha um menu de opções
    Console.WriteLine("Escolha uma opção no menu abaixo:");
    Console.WriteLine("1 - Opção 1");
    Console.WriteLine("2 - Opção 2");
    Console.WriteLine("3 - Opção 3");
    Console.WriteLine("0 - Sair");

 opcao = Console.ReadLine();

//escolhe a opção indicada pelo usuário
switch (opcao)
{
case 1:
    opcao1();
    break;
case 2:
    opcao2();
    break;
case 3:
    opcao3();
    break;
case 4:
    opcao4();
    break;
case 0:
    opcao0();
    break;
}

} while (opcao != 0);

Console.Clear();
Console.WriteLine($"FIM DO PROGRAMA");


// tipoDeDado Nome (parâmetros){corpo}

void opcao1() { Console.WriteLine($"voce escolheu a opção 1 - Opção 1"); }
void opcao2() { Console.WriteLine($"Voce escolheu a opção 2 - Opção 2"); }
void opcao3() { Console.WriteLine($"Voce escolheu a opção 3 - Opção 3 ");}
void opcao4() {Console.WriteLine($"Voce escolheu a opção 0 - Sair");}
void opcao0() {Console.WriteLine($"Nao temos essa Opção");}
