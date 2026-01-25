using System;
using System.Collections.Generic;

class Ejemplo2
{
    static void Main()
    {
        string formula = "{7 + (8 * 5)}";
        List<char> listaPila = new List<char>();
        bool balanceado = true;

        foreach (char c in formula)
        {
            if (c == '(' || c == '[' || c == '{')
            {
                listaPila.Add(c); // Simulamos el Push
            }
            else if (c == ')' || c == ']' || c == '}')
            {
                if (listaPila.Count == 0)
                {
                    balanceado = false;
                    break;
                }

                // Obtenemos el último elemento de la lista
                char ultimo = listaPila[listaPila.Count - 1];
                
                // Verificamos si son pareja
                if ((c == ')' && ultimo == '(') || (c == ']' && ultimo == '[') || (c == '}' && ultimo == '{'))
                {
                    listaPila.RemoveAt(listaPila.Count - 1); // Simulamos el Pop
                }
                else
                {
                    balanceado = false;
                    break;
                }
            }
        }

        if (balanceado && listaPila.Count == 0) Console.WriteLine("Fórmula balanceada.");
        else Console.WriteLine("Fórmula NO balanceada.");
    }
}