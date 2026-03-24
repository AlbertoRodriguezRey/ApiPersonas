using ApiPersonas.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiPersonas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonasController : ControllerBase
    {
        private List<Persona> personas;

        public PersonasController()
        {
            this.personas = new List<Persona>
            {
                new Persona { IdPersona = 1, Nombre = "Juan", Email = "example@mail.com", Edad = 30 },
                new Persona { IdPersona = 2, Nombre = "Maria", Email = "ejemplo@email.com", Edad = 25 },
                new Persona { IdPersona = 3, Nombre = "Pedro", Email = "pedro@gmail.com", Edad = 35 },
                new Persona { IdPersona = 4, Nombre = "Ana", Email = "ana@gmail.com", Edad = 28 },
                new Persona { IdPersona = 5, Nombre = "Luis", Email = "luis@gmail.com", Edad = 40 }
            };
        }

        [HttpGet]
        public ActionResult<List<Persona>> Get()
        {
            return this.personas;
        }
        [HttpGet("{id}")]
        public ActionResult<Persona> Find([FromRoute] int id)
        {
            return this.personas.FirstOrDefault(z => z.IdPersona == id);
        }
    }
}
