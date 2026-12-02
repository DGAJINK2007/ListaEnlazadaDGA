using System;
using System.Collections.Generic;
using System.Text;

namespace ListaEnlazadaDGA.Logica
{
    public class Nodo
    {
        //Campos
        public int Dato;
        public Nodo Siguiente;

        //Constructor
        public Nodo(int dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }
}
