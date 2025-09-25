using AccesoDatos.Models;
using AccesoDatos.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos.Operaciones
{
    public class DistribucionCalificacionesDAO
    {
        private ProyectoContext contexto = new ProyectoContext();
        // Obtener la distribución de calificaciones para una asignatura específica
        public List<DistribucionCalificaciones> ObtenerTodos()
        {
            return contexto.DistribucionCalificaciones.ToList();
        }
    }
}
