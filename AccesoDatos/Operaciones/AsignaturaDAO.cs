using AccesoDatos.Context;
using AccesoDatos.Models;
using System.Collections.Generic;
using System.Linq;

namespace AccesoDatos.Operaciones
{
    public class AsignaturaDAO
    {
        private readonly ProyectoContext contexto = new ProyectoContext();

        // Devuelve todas las asignaturas
        public List<object> getAsignaturas()
        {
            return contexto.Asignaturas
                .Select(a => new
                {
                    a.Id,
                    a.Nombre,
                    Creditos = (int)a.Creditos, // 👈 Conversión explícita
                    a.Profesor
                })
                .ToList<object>();
        }

        // Devuelve una asignatura por ID
        public Asignatura getAsignaturaById(int id)
        {
            return contexto.Asignaturas.FirstOrDefault(a => a.Id == id);
        }

        // Inserta una nueva asignatura
        public void insertarAsignatura(Asignatura asignatura)
        {
            asignatura.Creditos = (byte)asignatura.Creditos; // 👈 fuerza conversión correcta
            contexto.Asignaturas.Add(asignatura);
            contexto.SaveChanges();
        }

        // Actualiza una asignatura existente
        public void actualizarAsignatura(Asignatura asignatura)
        {
            var asignaturaExistente = contexto.Asignaturas.FirstOrDefault(a => a.Id == asignatura.Id);
            if (asignaturaExistente != null)
            {
                asignaturaExistente.Nombre = asignatura.Nombre;
                asignaturaExistente.Creditos = (byte)asignatura.Creditos; // 👈 conversión al tipo byte
                asignaturaExistente.Profesor = asignatura.Profesor;
                contexto.SaveChanges();
            }
        }

        // Elimina una asignatura por ID
        public void eliminarAsignatura(int id)
        {
            var asignatura = contexto.Asignaturas.FirstOrDefault(a => a.Id == id);
            if (asignatura != null)
            {
                contexto.Asignaturas.Remove(asignatura);
                contexto.SaveChanges();
            }
        }
    }
}