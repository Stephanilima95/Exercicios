// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

// Escreva     um     programa que leia     as     medidas     dos     lados     de     um     triângulo     e    escreva    se    ele    é    Equilátero,    Isósceles    ou    Escaleno.    Sendo    que:     
// − Triângulo    Equilátero:    possui    os    3    lados    iguais.
//− Triângulo    Isóscele:    possui    2    lados    iguais.     
//− Triângulo    Escaleno:    possui    3    lados    diferentes.

double lado1, lado2, lado3;

        Console.Write("Digite a medida do primeiro lado: ");
        lado1 = double.Parse(Console.ReadLine());

        Console.Write("Digite a medida do segundo lado: ");
        lado2 = double.Parse(Console.ReadLine());

        Console.Write("Digite a medida do terceiro lado: ");
        lado3 = double.Parse(Console.ReadLine());


if ((lado1 + lado2 <= lado3) || (lado1 + lado3 <= lado2) || (lado2 + lado3 <= lado1))
{
    Console.WriteLine("Os lados informados não formam um triângulo.");
}

else
{
    // Verifica se é equilátero
    if (lado1 == lado2 && lado2 == lado3)
    {
        Console.WriteLine("O triângulo é Equilátero.");
    }
    // Verifica se é isósceles
    else if (lado1 == lado2 || lado1 == lado3 || lado2 == lado3);
  }
