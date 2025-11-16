using System;

namespace Ejercicios_Cola_Doble
{
    public class nodo
    {
        public string tarea;
        public nodo siguiente;
        public nodo anterior;
        public nodo(string tarea)
        {
            this.tarea = tarea;
            this.siguiente = null;
            this.anterior = null;
        }
    }
    public class ColaDoble
    {
        private nodo frente;
        private nodo fin;
        private nodo actual;
        public void Enqueue(string tarea)
        {
            nodo nuevo = new nodo(tarea);
            if (fin == null)
            {
                frente = fin = nuevo;
                actual = frente;
            }
            else
            {
                fin.siguiente = nuevo;
                nuevo.anterior = fin;
                fin = nuevo;
            }
            Console.WriteLine($"Tarea agregada: {tarea}");
        }
        public void MoverAdelante()
        {
            if (actual != null && actual.siguiente != null)
            {
                actual = actual.siguiente;
                Console.WriteLine($"Tarea actual: {actual.tarea}");
            }
            else
            {
                Console.WriteLine("No hay más tareas adelante.");
            }
        }
        public void MoverAtras()
        {
            if (actual != null && actual.anterior != null)
            {
                actual = actual.anterior;
                Console.WriteLine($"Tarea actual: {actual.tarea}");
            }
            else
            {
                Console.WriteLine("No hay más tareas atrás.");
            }
        }
    }
}