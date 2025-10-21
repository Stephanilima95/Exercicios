// See https://aka.ms/new-console-template for more information

// Faça um programa que o usuário informe o salário recebido e o total gasto. Deverá ser exibido na tela “Gastos dentro do orçamento” caso o valor gasto não ultrapasse o valor do salário e “Orçamento estourado” se o valor gasto ultrapassar o valor do salário.

int salario;
int gasto;

Console.WriteLine("Qual o seu salário?");
salario = int.Parse(Console.ReadLine());  

Console.WriteLine("Quanto voce gastou?");
gasto = int.Parse(Console.ReadLine());

int valor = 0;

if (salario < gasto) 
{
    Console.WriteLine("Esse gasto ultrapassou o seu limite");
}
else
{
    Console.WriteLine("Voce ainda tem limite");
}

