using System;

namespace Ejercicio_Colas
{
    public class Nodo
    {
        public string NombreArchivo { get; set; }
        public int Paginas { get; set; }
        public string Usuario { get; set; }
        public Nodo? Siguiente { get; set; }

        public Nodo(string archivo, int paginas, string usuario)
        {
            NombreArchivo = archivo;
            Paginas = paginas;
            Usuario = usuario;
            Siguiente = null;
        }
    }


    public class ColaImpresion
    {
        private Nodo frente;
        private Nodo fin;
        private int contador;

        public void Enqueue(string archivo, int paginas, string usuario)
        {
            Nodo nuevo = new Nodo(archivo, paginas, usuario);

            if (fin == null)
            {
                frente = fin = nuevo;
            }
            else
            {
                fin.Siguiente = nuevo;
                fin = nuevo;
            }

            contador++;

            Console.WriteLine($"Trabajo agregado: {archivo} | {paginas} páginas | Usuario: {usuario}");
        }

        public Nodo Dequeue()
        {
            if (frente == null)
            {
                Console.WriteLine("No hay trabajos por procesar.");
                return null;
            }

            Nodo eliminado = frente;
            frente = frente.Siguiente;

            if (frente == null)
                fin = null;

            contador--;

            Console.WriteLine($"Procesando archivo: {eliminado.NombreArchivo}");

            return eliminado;
        }

        public int Pendientes()
        {
            return contador;
        }

        public Nodo Proximo()
        {
            return frente;
        }
    }

    public class Program
    {
        public static void Main()
        {
            ColaImpresion cola = new ColaImpresion();

            cola.Enqueue("InformeFinal.pdf", 12, "Carlos");
            cola.Enqueue("Planilla.xlsx", 3, "Ana");
            cola.Enqueue("Contrato.docx", 7, "María");
            cola.Enqueue("Presentación.pptx", 18, "Luis");
            cola.Enqueue("ReporteVentas.pdf", 5, "Karen");

            Console.WriteLine("\n--- Procesando trabajos ---");

            cola.Dequeue();
            cola.Dequeue();
            cola.Dequeue();

            Console.WriteLine("\n--- Estado actual de la cola ---");
            Console.WriteLine($"Trabajos pendientes: {cola.Pendientes()}");

            Nodo siguiente = cola.Proximo();

            if (siguiente != null)
                Console.WriteLine($"Próximo archivo: {siguiente.NombreArchivo} ({siguiente.Paginas} páginas, Usuario: {siguiente.Usuario})");
            else
                Console.WriteLine("No hay más trabajos en la cola.");
        }
    }
}
