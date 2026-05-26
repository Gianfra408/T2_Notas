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
            double notaMaxima = double.MinValue;
            double notaMinima = double.MaxValue;
            string listaNotas = "";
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
                    Console.Write($"Ingrese la nota {i + 1}: ");
                    string entrada = Console.ReadLine();

                    if (double.TryParse(entrada, out nota) && nota >= 0 && nota <= 20)
                    {
                        notaValida = true;
                        suma += nota;
                        if (nota > notaMaxima) notaMaxima = nota;
                        if (nota < notaMinima) notaMinima = nota;
                        if (listaNotas == "")
                        {
                            listaNotas = nota.ToString();
                        }
                        else
                        {
                            listaNotas += ", " + nota.ToString();
                        }
                    }
                    else
                    {
                        Console.WriteLine("Nota inválida, ingresa entre 0 y 20");
                    }
                }
            }
            Console.WriteLine("--- Reporte del Salón ---"); 
            Console.WriteLine($"Notas ingresadas: {cantidad}");
            double promedio = suma / cantidad;
            Console.WriteLine($"Promedio: {promedio:F2}");
            Console.WriteLine($"Nota máxima: {notaMaxima}");
            Console.WriteLine($"Nota mínima: {notaMinima}");
            Console.WriteLine($"Lista de notas: {listaNotas}");
        }
    }
}