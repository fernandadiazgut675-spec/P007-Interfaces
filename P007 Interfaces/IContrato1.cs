using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P007_Interfaces
{
    internal interface IContrato1
    {
        void Agregar();
        void Eliminar();

        void Consultar();
        void Actualizar();
        void ExportarExcel();
    }
}
