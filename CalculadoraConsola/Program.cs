// datos de entrada
//proceso
//salida

using System.ComponentModel.Design;

float num1, num2, resultado;
char operador;

Console.WriteLine("Digite un numero  ");
num1 = float.Parse(Console.ReadLine());
Console.WriteLine("Digite otro numero  ");
num2 = float.Parse(Console.ReadLine());

Console.WriteLine("Digite la operacion");
operador = char.Parse(Console.ReadLine());

if (operador == '+')
    resultado = num1 + num2;
else if (operador == '-')




