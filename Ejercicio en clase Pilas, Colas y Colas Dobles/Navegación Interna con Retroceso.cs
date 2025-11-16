using System;

namespace Ejercicio_en_clase_Pilas__Colas_y_Colas_Dobles
{
    public class Nodo
    {
        public string Descripcion { get; set; }
        public string Prioridad { get; set; }
        public int Tiempo { get; set; }
        public Nodo Siguiente { get; set; }
        public Nodo Anterior { get; set; }

        public Nodo(string descripcion, string prioridad, int tiempo)
        {
            Descripcion = descripcion;
            Prioridad = prioridad;
            Tiempo = tiempo;
        }
    }
    public class DequeTareas
    {
        private Nodo frente;
        private Nodo fin;
        private int contador;

        public void InsertFront(string desc, string prioridad, int tiempo)
        {
            Nodo nuevo = new Nodo(desc, prioridad, tiempo);

            if (frente == null)
            {
                frente = fin = nuevo;
            }
            else
            {
                nuevo.Siguiente = frente;
                frente.Anterior = nuevo;
                frente = nuevo;
            }
            contador++;

            Console.WriteLine($"[InsertFront] {desc} | Prioridad: {prioridad} | Tiempo: {tiempo} min");
            MostrarEstado();
        }
        public void InsertRear(string desc, string prioridad, int tiempo)
        {
            Nodo nuevo = new Nodo(desc, prioridad, tiempo);

            if (fin == null)
            {
                frente = fin = nuevo;
            }
            else
            {
                fin.Siguiente = nuevo;
                nuevo.Anterior = fin;
                fin = nuevo;
            }

            contador++;

            Console.WriteLine($"[InsertRear] {desc} | Prioridad: {prioridad} | Tiempo: {tiempo} min");
            MostrarEstado();
        }

        public Nodo DeleteFront()
        {
            if (frente == null)
            {
                Console.WriteLine("No hay tareas por atender.");
                return null;
            }

            Nodo eliminado = frente;
            frente = frente.Siguiente;

            if (frente == null)
                fin = null;
            else
                frente.Anterior = null;

            contador--;

            Console.WriteLine($"\n[DeleteFront] Atendiendo tarea: {eliminado.Descripcion}");
            MostrarEstado();

            return eliminado;
        }

        public void MostrarEstado()
        {
            Console.WriteLine("Estado actual del deque:");
            if (frente == null)
            {
                Console.WriteLine("  (vacío)\n");
                return;
            }

            Nodo actual = frente;
            while (actual != null)
            {
                Console.WriteLine($"  - {actual.Descripcion} | {actual.Prioridad} | {actual.Tiempo} min");
                actual = actual.Siguiente;
            }
            Console.WriteLine();
        }

        public int TareasPendientes() => contador;
    }

    public class Program
    {
        public static void Main()
        {
            DequeTareas deque = new DequeTareas();

            Console.WriteLine("=== Inserción de tareas ===\n");

            deque.InsertFront("Apagar estufa que quedó encendida", "Alta", 2);
            deque.InsertRear("Lavar los platos", "Normal", 15);
            deque.InsertFront("Secar agua derramada en el piso", "Alta", 3);
            deque.InsertRear("Tender la cama", "Normal", 5);
            deque.InsertRear("Regar las plantas", "Normal", 10);
            deque.InsertFront("Atender fuga pequeña en el lavabo", "Alta", 8);
            deque.InsertRear("Barrar y trapear la sala", "Normal", 20);
            deque.InsertFront("Recoger vidrio roto en la cocina", "Alta", 4);

            Console.WriteLine("=== Atención de tareas ===");

            deque.DeleteFront();
            deque.DeleteFront();
            deque.DeleteFront();

            Console.WriteLine($"Tareas pendientes: {deque.TareasPendientes()}");
        }
    }
}
