using AccesoDatos.Models;
using AccesoDatos.Operaciones;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api")]
    [ApiController]
    public class ProfesorController : ControllerBase
    {
        public ProfesorDAO profesorDAO = new ProfesorDAO();

        [HttpPost("autenticacion")]
        public string Login([FromBody] Profesor profe)
        {
            var profesor = profesorDAO.login(profe.Usuario, profe.Pass);

            if (profesor != null)
            {
                return profesor.Usuario;
            }
            else
            {
                return null;
            }
        }
    }
}
