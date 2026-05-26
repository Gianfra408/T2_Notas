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
                bool notaValida = false;

                while (!notaValida)
                {
                    Console.Write("Ingrese la nota {0}: ", i + 1);
                    string entrada = Console.ReadLine();

                    if (double.TryParse(entrada, out nota) && nota >= 0 && nota <= 20)
                    {
                        notaValida = true;
                        suma += nota;
                    }
                    else
                    {
                        Console.WriteLine("Nota inválida, ingresa entre 0 y 20");
                    }
                }
            }

            double promedio = suma / cantidad;
            Console.WriteLine("El promedio es: {0}", promedio);
        }
    }
}