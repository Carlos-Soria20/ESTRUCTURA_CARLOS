using System;
using RegistroEstudiantes;

// El archivo principal es el punto de inicio de la aplicación
class Program
{
    static void Main(string[] args)
    {
        // Creamos una instancia del GestorEstudiante
        GestorEstudiante gestor = new GestorEstudiante();

        // Llamamos al método que realiza el registro y muestra los datos
        try
        {
            gestor.RegistrarYMostrarEstudiante();
        }
        catch (FormatException)
        {
            // Manejo de error si el usuario no ingresa un número válido para el ID
            Console.WriteLine("\n¡ERROR! El ID debe ser un número entero válido. Intente de nuevo.");
        }
        catch (Exception ex)
        {
            // Manejo de cualquier otra excepción
            Console.WriteLine($"\nOcurrió un error inesperado: {ex.Message}");
        }

        Console.WriteLine("\nPresione cualquier tecla para salir...");
        Console.ReadKey();
    }
}
