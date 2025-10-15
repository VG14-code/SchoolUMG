using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos.Models;
public class Producto
{
   
    public int IdProducto { get; set; }
    public string? Descripcion { get; set; }
    public int Stock { get; set; }
    public decimal Precio { get; set; } 
    public int IdCategoria { get; set; } 
    public DateTime FechaIngreso { get; set; }
    public DateTime FechaCaducidad { get; set; }

}
