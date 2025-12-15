using System;

namespace RegistroEstudiantes
{
    public class GestorEstudiante
    {
        public void RegistrarYMostrarEstudiante()
        {
            Console.WriteLine("--- Registro de Nuevo Estudiante ---");

            // 1. Solicitar datos básicos
            Console.Write("ID del estudiante (Número): ");
            // Usamos int.Parse para convertir la entrada a entero
            int id = int.Parse(Console.ReadLine()); 

            Console.Write("Nombres: ");
            string nombres = Console.ReadLine();

            Console.Write("Apellidos: ");
            string apellidos = Console.ReadLine();

            Console.Write("Dirección: ");
            string direccion = Console.ReadLine();

            // 2. Solicitar los 3 números de teléfono y almacenarlos en un array
            string[] telefonosArray = new string[3];
            
            for (int i = 0; i < 3; i++)
            {
                Console.Write($"Número de teléfono {i + 1}: ");
                telefonosArray[i] = Console.ReadLine();
            }

            // 3. Crear el objeto Estudiante
            Estudiante nuevoEstudiante = new Estudiante(id, nombres, apellidos, direccion, telefonosArray);

            // 4. Mostrar el registro
            Console.WriteLine("\n--- Registro Creado Exitosamente ---");
            MostrarDetalles(nuevoEstudiante);
        }

        private void MostrarDetalles(Estudiante estudiante)
        {
            Console.WriteLine($"ID: {estudiante.Id}");
            Console.WriteLine($"Nombre Completo: {estudiante.GetNombreCompleto()}");
            Console.WriteLine($"Dirección: {estudiante.Direccion}");
            Console.WriteLine($"--- Teléfonos Registrados ({estudiante.Telefonos.Length}) ---");

            // Iterar sobre el array de teléfonos
            for (int i = 0; i < estudiante.Telefonos.Length; i++)
            {
                Console.WriteLine($"Teléfono {i + 1}: {estudiante.Telefonos[i]}");
            }
            Console.WriteLine("--------------------------------------");
        }
    }
}