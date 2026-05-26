using System;
namespace notas
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("¿Cuántas notas desea ingresar?: ");
            int cantidad = int.Parse(Console.ReadLine());
            double suma = 0;
            double nota = 0;

            if (cantidad <= 0)
            {
                Console.WriteLine("Cantidad inválida. Por favor, ingrese un número mayor a cero.");
                return;
            }
            
            for (int i = 0; i < cantidad; i++)
            {
                Console.Write("Ingrese la nota {0}: ", i + 1);
                nota = double.Parse(Console.ReadLine());
                suma += nota;
            }
            if (nota < 0 || nota > 20)
            {
                Console.WriteLine("Nota inválida. Por favor, ingrese una nota entre 0 y 20.");
                return;
            }

            double promedio = suma / cantidad;
            Console.WriteLine("El promedio es: {0}", promedio);
        }
    }
}