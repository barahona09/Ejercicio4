using System;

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



       
/*using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese el ancho del rectángulo: ");
        double ancho = Convert.ToDouble(Console.ReadLine());

        Console.Write("Ingrese el alto del rectángulo: ");
        double alto = Convert.ToDouble(Console.ReadLine());

        double area = CalcularAreaRectangulo(ancho, alto);
        Console.WriteLine("El área del rectángulo es: " + area);
    }

    static double CalcularAreaRectangulo(double ancho, double alto)
    {
        return ancho * alto;
    }
}
*/
/*
using System;

class Program
{
    static void Main()
    {
        
        ParOImpar();
    }

    static void ParOImpar()
    {
        Console.Write("Ingrese un número: ");
        int numero = Convert.ToInt32(Console.ReadLine());

        if (numero % 2 == 0)
        {
            Console.WriteLine("El número es PAR");
        }
        else
        {
            Console.WriteLine("El número es IMPAR");
        }
    }
}

*/
/*using System;

class Program
{
    static void Main()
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
    }

    static double CalcularTotal(double precio, int cantidad)
    {
        return precio * cantidad;
    }
}
*/