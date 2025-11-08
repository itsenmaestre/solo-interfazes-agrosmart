using DAL;
using Entidades;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class PersonaService : IcrudEscritura<Persona>, IcrudLectura<Persona>
    {
        PersonaRepository personaRepository;
        public PersonaService()
        {
            personaRepository = new PersonaRepository(utils.ARC_prueba);
        }
        public ReadOnlyCollection<Persona> Consultar()
        {
            var lista = personaRepository.Consultar();

            return new ReadOnlyCollection<Persona>(lista);
        }

        public string Guardar(Persona entidad)
        {
           
            if (ObtenerPorId(entidad.Id) != null)
            {
                return "ya existe";
            }
            if (entidad.Nombre == string.Empty)
            {
                return "nombre invalido, no puede ser vacio o nulo";
            }
            if (entidad.Apellido == string.Empty)
            {
                return "apellido invalido, no puede ser vacio o nulo";
            }
            if (entidad.Email == string.Empty || !entidad.Email.Contains("@"))
            {
                return "email invalido, no puede ser vacio o nulo y debe contener @";
            }
            if (entidad.Contraseña == string.Empty || entidad.Contraseña.Length < 6)
            {
                return "contraseña invalida, no puede ser vacio o nulo y debe tener al menos 6 caracteres";
            }
            else
            {
                return personaRepository.Guardar(entidad);
            }
        }

        public Persona ObtenerPorId(int id)
        {
            return personaRepository.ObtenerPorId(id);
        }
    }
}
