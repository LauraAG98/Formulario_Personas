using Datos;
using Datos.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public class PersonaController
    {
        BaseDatos baseDatos;

        public PersonaController()
        {
            baseDatos = new BaseDatos();
        }

        public string GuardarDatos(string id,string nombre, string edad, string telefono)
        {
            string resultado = "";

            resultado = baseDatos.GuardarDatos(id,nombre, edad, telefono);

            return resultado;
        }

        public List<PersonasEntity> VerPersonas()
        {
            List<PersonasEntity> listaPersonas = baseDatos.VerPersonas();

            return listaPersonas;
        }

        public PersonasEntity buscarDatos(string id)
        {
            return baseDatos.buscarDatos(id);
        }

        public string actualizarDatos(string id,string nombre, string edad, string telefono)
        {

            return baseDatos.actualizarDatos(id,nombre,edad,telefono);
        }

        public string eliminarDatos(string id)
        {
            return baseDatos.eliminarDatos(id);
        }
    }
}