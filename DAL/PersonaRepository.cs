using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades;

namespace DAL
{
    public class PersonaRepository:BaseRepository <Persona>
    {
        public PersonaRepository(string nombreArchivo) : base(nombreArchivo)
        {
        }

        public override IList<Persona> Consultar()
        {
            try
            {
                StreamReader lector = new StreamReader(ruta);
                List<Persona> lista = new List<Persona>();

                while (!lector.EndOfStream)
                {

                    lista.Add(Mappear(lector.ReadLine()));
                }
                lector.Close();
                return lista;
            }
            catch (Exception)
            {

                return null;
            }
        }
        private Persona Mappear(string linea)
        {
            Persona persona = new Persona();

            var aux = linea.Split(';');
            persona.Id = int.Parse(aux[0]);
            persona.Nombre = aux[1];
            persona.Apellido = aux[2];
            persona.Email = aux[3];
            persona.Contraseña = aux[4];
            persona.TipoUsuario = aux[5];

            return persona;
        }
        public override Persona ObtenerPorId(int id)
        {
            return Consultar().FirstOrDefault<Persona>(x => x.Id == id);
        }

    }
}
