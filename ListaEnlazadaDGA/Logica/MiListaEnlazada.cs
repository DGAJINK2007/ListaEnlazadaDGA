using System;
using System.Collections.Generic;
using System.Text;

namespace ListaEnlazadaDGA.Logica
{
    public class MiListaEnlazada
    {
        // Campos
        private Nodo _inicio;
        private Nodo _fin;
        private int _cantidad;

        // Constructor
        public MiListaEnlazada()
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;
        }
        // Propiedades
        public bool EstaVacia => _cantidad == 0;
        public int Cantidad => _cantidad;
    }
}
