using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P007_Interfaces
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Contrato contrato = new Contrato();

            while (true)
            {
                switch (Menu())
                {
                    case 1:
                        contrato.Agregar();
                        break;
                    case 2:
                        contrato.Eliminar();
                        break;
                    case 3:
                        contrato.Consultar();
                        break;
                    case 4:
                        contrato.Actualizar();
                        break;
                    case 5:
                        contrato.ExportarExcel();
                        break;


                    default:
                        break;
                }
            }
        }
        static int Menu()
        {
            Console.WriteLine("1-Agregar ");
            Console.WriteLine("2-Eliminar ");
            Console.WriteLine("3-Consultar ");
            Console.WriteLine("4-Exportar");
            Console.WriteLine("5-Exportar a excel ");
            Console.WriteLine("7-Salir");
            int opc = int.Parse(Console.ReadLine());
            return opc;
        }
    }

}
