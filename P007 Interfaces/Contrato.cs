using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P007_Interfaces
{
    internal class Contrato: IContrato1
    {
        List<Auto> listalumno = new List<Auto>();
        Auto auto = new Auto();
        public void Actualizar()
        {
            Console.WriteLine("Ingrese la marca del auto a actualizar:");       
            string marca = Console.ReadLine();
            var autoActualizar = listalumno.FirstOrDefault(a => a.Marca == marca);
            if (autoActualizar != null)
            {
                Console.WriteLine("Ingrese el nuevo modelo:");
                autoActualizar.Modelo = Console.ReadLine();
                Console.WriteLine("Ingrese el nuevo año:");
                autoActualizar.Año = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese el nuevo número de puertas:");
                autoActualizar.Puestas = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese el nuevo precio:");
                autoActualizar.Precio = int.Parse(Console.ReadLine());
                Console.WriteLine("Auto actualizado correctamente.");
            }
            else
            {
                Console.WriteLine("Auto no encontrado.");
            }

        }
        public void Agregar()
        {
            Console.WriteLine("Ingrese la marca:");
            string marca = Console.ReadLine();
            Console.WriteLine("Ingrese el modelo:");
            string modelo = Console.ReadLine();
            Console.WriteLine("Ingrese el año:");
            int año = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el número de puertas:");
            int puertas = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el precio:");
            int precio = int.Parse(Console.ReadLine());

            Auto nuevoAuto = new Auto(marca, modelo, año, puertas, precio);
            listalumno.Add(nuevoAuto);
            Console.WriteLine("Auto agregado exitosamente.");
        }
        public void Consultar()
        {
            if (listalumno.Count == 0)
            {
                Console.WriteLine("No hay autos registrados.");
                return;
            }
            foreach (var a in listalumno)
            {
                Console.WriteLine($"Marca: {a.Marca}, Modelo: {a.Modelo}, Año: {a.Año}, Puertas: {a.Puestas}, Precio: {a.Precio}");
            }
        }
        public void Eliminar()
        {
            Console.WriteLine("Ingrese la marca del auto a eliminar:");
            string marca = Console.ReadLine();
            var autoEliminar = listalumno.FirstOrDefault(a => a.Marca == marca);
            if (autoEliminar != null)
            {
                listalumno.Remove(autoEliminar);
                Console.WriteLine("Auto eliminado correctamente.");
            }
            else
            {
                Console.WriteLine("Auto no encontrado.");
            }

        }
        public void ExportarExcel()
        {
            if (listalumno == null || listalumno.Count == 0)
            {
                Console.WriteLine("No hay autos para exportar");
                return;
            }

            // Ruta fija al escritorio del usuario
            string ruta = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + @"\autos.xlsx";

            // Sintaxis clásica de using
            using (var wb = new XLWorkbook())
            {
                var ws = wb.AddWorksheet("Autos");

                // Encabezados
                ws.Cell(1, 1).Value = "Marca";
                ws.Cell(1, 2).Value = "Modelo";
                ws.Cell(1, 3).Value = "Año";
                ws.Cell(1, 4).Value = "Puertas";
                ws.Cell(1, 5).Value = "Precio";

                // Datos
                for (int i = 0; i < listalumno.Count; i++)
                {
                    var a = listalumno[i];
                    ws.Cell(i + 2, 1).Value = a.Marca;
                    ws.Cell(i + 2, 2).Value = a.Modelo;
                    ws.Cell(i + 2, 3).Value = a.Año;
                    ws.Cell(i + 2, 4).Value = a.Puestas;
                    ws.Cell(i + 2, 5).Value = a.Precio;
                }

                // Estilos
                ws.Row(1).Style.Font.Bold = true;
                ws.Column(5).Style.NumberFormat.Format = "$ #,##0.00"; // Precio
                ws.Column(3).Style.NumberFormat.Format = "0";          // Año
                ws.Columns().AdjustToContents();
                ws.RangeUsed().SetAutoFilter();

                // Guardar en escritorio
                wb.SaveAs(ruta);
            }

            Console.WriteLine($"Archivo exportado correctamente en: {ruta}");
        }
    
    
    }
}
