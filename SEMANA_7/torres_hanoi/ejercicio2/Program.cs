using System;

class HanoiSimple
{
    static void Main()
    {
        int n = 3; 
        Console.WriteLine("\nSolución simplificada:");
        
        // ESTA LÍNEA INICIA TODO:
        // Decimos: "Mueve 3 discos desde A hasta C, usando a B como apoyo".
        Mover(n, 'A', 'C', 'B'); 
    }

    static void Mover(int n, char origen, char destino, char auxiliar)
    {
        // CONDICIÓN DE SALIDA (Caso Base):
        // Si solo queda 1 disco, no hay que hacer cálculos, se mueve directamente.
        // Sin esto, el programa se llamaría a sí mismo infinitamente.
        if (n == 1)
        {
            Console.WriteLine($"Mover disco 1 de {origen} a {destino}");
            return; // Finaliza esta llamada específica
        }

        // PASO 1 (Recursión):
        // Para mover el disco de abajo, primero debemos quitar los n-1 discos de arriba
        // y moverlos al poste AUXILIAR. Nota que aquí el "destino" cambia a 'auxiliar'.
        Mover(n - 1, origen, auxiliar, destino);

        // PASO 2 (El movimiento real):
        // Aquí es donde realmente se imprime la acción de mover el disco más grande
        // que quedó libre en el origen hacia el destino final.
        Console.WriteLine($"Mover disco {n} de {origen} a {destino}");

        // PASO 3 (Recursión):
        // Ahora que el disco más grande ya está en el destino, tomamos la torre 
        // pequeña que dejamos en el 'auxiliar' y la movemos encima del destino.
        Mover(n - 1, auxiliar, destino, origen);
    }
}