/*using System;

class Program
{
    static void Main()
    {
        char opcion;

        do
        {
            Console.Write("Ingrese el primer número: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese el segundo número: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            double resultado = Producto(num1, num2);

            Console.WriteLine($"El producto es: {resultado}");

            Console.Write("¿Desea continuar? (S/N): ");
            opcion = Convert.ToChar(Console.ReadLine().ToUpper());
            Console.WriteLine();

        } while (opcion == 'S');
    }

    static double Producto(double a, double b)
    {
        return a * b;
    }
}
*/

       
/*using System;

class Program
{
    static void Main()
    {
        char opcion;

        do
        {
            Console.Write("Ingrese el ancho del rectángulo: ");
            double ancho = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese el alto del rectángulo: ");
            double alto = Convert.ToDouble(Console.ReadLine());

            double area = CalcularArea(ancho, alto);

            Console.WriteLine($"El área del rectángulo es: {area}");

            Console.Write("¿Desea continuar? (S/N): ");
            opcion = Convert.ToChar(Console.ReadLine().ToUpper());
            Console.WriteLine();

        } while (opcion == 'S');
    }

    static double CalcularArea(double ancho, double alto)
    {
        return ancho * alto;
    }
}
*/



/*using System;

class Program
{
    static void Main()
    {
        char opcion;

        do
        {
            Console.Write("Ingrese un número: ");
            int numero = Convert.ToInt32(Console.ReadLine());

            string resultado = ParImpar(numero);

            Console.WriteLine($"El número {numero} es {resultado}");

            Console.Write("¿Desea continuar? (S/N): ");
            opcion = Convert.ToChar(Console.ReadLine().ToUpper());
            Console.WriteLine();

        } while (opcion == 'S');
    }

    static string ParImpar(int n)
    {
        if (n % 2 == 0)
        {
            return "par";
        }
        else
        {
            return "impar";
        }
    }
}
*/



/*
using System;

class Program
{
    static void Main()
    {
        char opcion;

        do
        {
            Console.Write("Ingrese la descripción del producto: ");
            string descripcion = Console.ReadLine();

            Console.Write("Ingrese el precio del producto: ");
            double precio = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese la cantidad: ");
            int cantidad = Convert.ToInt32(Console.ReadLine());

            double total = CalcularTotal(precio, cantidad);

            Console.WriteLine($"Producto: {descripcion}");
            Console.WriteLine($"Valor total a pagar: {total}");

            Console.Write("¿Desea continuar? (S/N): ");
            opcion = Convert.ToChar(Console.ReadLine().ToUpper());
            Console.WriteLine();

        } while (opcion == 'S');
    }

    static double CalcularTotal(double precio, int cantidad)
    {
        return precio * cantidad;
    }
}
*/