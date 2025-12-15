namespace RegistroEstudiantes
{
    public class Estudiante
    {
        // Propiedades del estudiante
        public int Id { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Direccion { get; set; }
        
        // Array para almacenar exactamente 3 números de teléfono
        public string[] Telefonos { get; set; } 
        
        // Constructor para inicializar el objeto
        public Estudiante(int id, string nombres, string apellidos, string direccion, string[] telefonos)
        {
            Id = id;
            Nombres = nombres;
            Apellidos = apellidos;
            Direccion = direccion;
            // Aseguramos que el array tenga exactamente 3 elementos al crearlo
            Telefonos = telefonos ?? new string[3]; 
        }

        // Método para obtener el nombre completo
        public string GetNombreCompleto()
        {
            return $"{Nombres} {Apellidos}";
        }
    }
}