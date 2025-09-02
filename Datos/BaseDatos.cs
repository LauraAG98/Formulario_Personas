using Datos.entities;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Datos
{

    public class BaseDatos : ConexionDB
    {
        List<PersonasEntity> listaPersonas;

        public BaseDatos()
        {
            listaPersonas = new List<PersonasEntity>();
            InicializarBaseDatos();
        }

        private void InicializarBaseDatos()
        {

            string cadenaServidor = $"server={cadenaConexion.Server};user={cadenaConexion.UserID};password={cadenaConexion.Password};";
            using (MySqlConnection connection = new MySqlConnection(cadenaServidor))
            {
                connection.Open();
                MySqlCommand command = connection.CreateCommand();

                command.CommandText = "CREATE DATABASE IF NOT EXISTS formulario;";
                command.ExecuteNonQuery();

                command.CommandText = "USE formulario;";
                command.ExecuteNonQuery();

                command.CommandText = @"CREATE TABLE IF NOT EXISTS personas (
                                            id VARCHAR(50) PRIMARY KEY,
                                            nombre VARCHAR(100),
                                            edad VARCHAR(10),
                                            telefono VARCHAR(20)
                                        );";
                command.ExecuteNonQuery();
            }
        }

        public string GuardarDatos(string id,string nombre, string edad, string telefono)
        {

            string resultado = "";

            MySqlConnection connection = new MySqlConnection(cadenaConexion.ConnectionString);
            connection.Open();

            MySqlCommand command = connection.CreateCommand();

            command.CommandText = "INSERT INTO personas (id,nombre,edad,telefono) values ('" + id + "', '" + nombre + "', '" + edad + "', '" + telefono + "')";

            int numeroFilas = command.ExecuteNonQuery();

            if (numeroFilas > 0)
            {
                resultado = "Guardado";
            }
            else
            {
                resultado = "No se guardo";
            }

            connection.Close();

            return resultado;

        }

        public List<PersonasEntity> VerPersonas()
        {

            listaPersonas = new List<PersonasEntity>();
            MySqlConnection connection = new MySqlConnection(cadenaConexion.ConnectionString);

            connection.Open();

            MySqlCommand command = connection.CreateCommand();

            command.CommandText = "SELECT * FROM personas";

            MySqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                PersonasEntity personaActual = new PersonasEntity();

                personaActual.id = reader.GetString(0);
                personaActual.nombre = reader.GetString(1);
                personaActual.edad = reader.GetString(2);
                personaActual.telefono = reader.GetString(3);

                listaPersonas.Add(personaActual);
            }
            return listaPersonas;
        }

        public PersonasEntity buscarDatos(string id)
        {

            PersonasEntity personaActual = new PersonasEntity();
            MySqlConnection connection = new MySqlConnection(cadenaConexion.ConnectionString);

            connection.Open();

            MySqlCommand command = connection.CreateCommand();

            command.CommandText = "SELECT * FROM personas WHERE id = '" + id + "'";

            MySqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                personaActual = new PersonasEntity();

                personaActual.id = reader.GetString(0);
                personaActual.nombre = reader.GetString(1);
                personaActual.edad = reader.GetString(2);
                personaActual.telefono = reader.GetString(3);

            }

            return personaActual;
        }

        public string actualizarDatos(string id,string nombre, string edad, string telefono)
        {

            MySqlConnection connection = new MySqlConnection(cadenaConexion.ConnectionString);

            connection.Open();

            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "UPDATE personas SET Nombre = '" + nombre + "', Edad = '" + edad + "', Telefono = '" + telefono + "' WHERE id = '" + id + "'";

            int filas = command.ExecuteNonQuery();

            connection.Close();

            if (filas > 0)
            {
                return "Persona actualizada correctamente";
            }
            else
            {
                return "No se encontró una persona con ese id";
            }

        }

        public string eliminarDatos(string id)
        {
            MySqlConnection connection = new MySqlConnection(cadenaConexion.ConnectionString);

            connection.Open();

            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "DELETE FROM personas WHERE id = '" + id + "'";

            int filas = command.ExecuteNonQuery();

            connection.Close();

            if (filas > 0)
            {
                return "Persona eliminada correctamente";
            }
            else
            {
                return "No se encontró una persona con ese id";
            }
        }
    }
}
