using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaEnlazada
{
    // Nodo de la lista enlazada
    public class Nodo
    {
        public int Dato;
        public Nodo Siguiente;

        public Nodo(int dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }

    // Clase Pila
    public class Pila
    {
        private Nodo cima;

        public Pila()
        {
            cima = null;
        }

        // Insertar (Push)
        public void Push(int valor)
        {
            Nodo nuevo = new Nodo(valor);
            nuevo.Siguiente = cima;
            cima = nuevo;
        }

        // Extraer (Pop)
        public int Pop()
        {
            if (cima == null)
                throw new InvalidOperationException("La pila está vacía.");

            int valor = cima.Dato;
            cima = cima.Siguiente;
            return valor;
        }

        // Consultar cima (Peek)
        public int Peek()
        {
            if (cima == null)
                throw new InvalidOperationException("La pila está vacía.");

            return cima.Dato;
        }

        // Verificar si está vacía
        public bool IsEmpty()
        {
            return cima == null;
        }

        // Mostrar todos los elementos (sin alterar la pila)
        public List<int> MostrarElementos()
        {
            List<int> lista = new List<int>();
            Nodo actual = cima;
            while (actual != null)
            {
                lista.Add(actual.Dato);
                actual = actual.Siguiente;
            }
            return lista;
        }
    }
}
