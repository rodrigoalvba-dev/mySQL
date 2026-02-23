using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;

namespace mySQL.clases
{
    internal class datos
    {
        string cadenaConexion = "server=localhost; user=prueba; Uid=root; pwd=1234;";
        MySqlConnection conexion;
        private void conectar()
        {
            try
            {
                conexion = new MySqlConnection(cadenaConexion);
                conexion.Open();
                Console.WriteLine("Conexión exitosa a la base de datos.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al conectar a la base de datos: " + ex.Message);
            }
        }
        private void desconectar()
        {
            try
            {
                if (conexion != null)
                {
                    conexion.Close();
                    Console.WriteLine("Conexión cerrada.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al desconectar de la base de datos: " + ex.Message);
            }
        }



















    }
}
