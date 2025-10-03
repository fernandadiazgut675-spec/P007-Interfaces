using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P007_Interfaces
{
    internal class Auto : Vehiculos
    {
        public Auto(string marca, string modelo, int año, int puestas, int precio) : base(marca, modelo, año)
        {
            Puestas = puestas;
            Precio = precio;
        }
        public int Puestas { get; set; }
        public int Precio { get; set; }
        public Auto() { }
        
        }
    }
 
    
