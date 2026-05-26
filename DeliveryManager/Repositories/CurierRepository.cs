using DeliveryManager.Data;
using DeliveryManager.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryManager.Repositories
{
    public class CurierRepository
    {
        public List<Curier> GetAllCurieri()
        {
            var lista = new List<Curier>();
            using (var connection = DBManager.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand("SELECT IdCurier, Nume, Telefon, Zona FROM Curieri", connection))
                {
                    var reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        var curier = new Curier();
                        curier.IdCurier = reader.GetInt32(reader.GetOrdinal("IdCurier"));
                        curier.Nume = reader.GetString(reader.GetOrdinal("Nume"));
                        curier.Telefon = reader.GetString(reader.GetOrdinal("Telefon"));
                        curier.Zona = reader.GetInt32(reader.GetOrdinal("Zona"));
                        lista.Add(curier);
                    }
                }
                connection.Close();
            }

            return lista;
        }

        public Curier GetCurierById(int id)
        {
            var curier = new Curier();
            using (var connection = DBManager.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand("SELECT IdCurier, Nume, Telefon, Zona FROM Curieri WHERE IdCurier = @id", connection))
                {
                    command.Parameters.AddWithValue("id", id);

                    var reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        curier.IdCurier = reader.GetInt32(reader.GetOrdinal("IdCurier"));
                        curier.Nume = reader.GetString(reader.GetOrdinal("Nume"));
                        curier.Telefon = reader.GetString(reader.GetOrdinal("Telefon"));
                        curier.Zona = reader.GetInt32(reader.GetOrdinal("Zona"));
                    }
                }
                connection.Close();
            }

            return curier;
        }

        public void AddCurier(Curier curier)
        {
            using (var connection = DBManager.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand("INSERT INTO Curieri (Nume, Telefon, Zona) VALUES (@nume, @telefon, @zona)", connection))
                {
                    command.Parameters.AddWithValue("nume", curier.Nume);
                    command.Parameters.AddWithValue("telefon", curier.Telefon);
                    command.Parameters.AddWithValue("zona", curier.Zona);

                    command.ExecuteNonQuery();
                }
                connection.Close();
            }
        }

        public void UpdateCurier(Curier curier)
        {
            using (var connection = DBManager.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand("UPDATE Curieri SET Nume = @nume, Telefon = @telefon, Zona = @zona WHERE IdCurier = @id", connection))
                {
                    command.Parameters.AddWithValue("id", curier.IdCurier);
                    command.Parameters.AddWithValue("nume", curier.Nume);
                    command.Parameters.AddWithValue("telefon", curier.Telefon);
                    command.Parameters.AddWithValue("zona", curier.Zona);

                    command.ExecuteNonQuery();
                }
                connection.Close();
            }
        }

        public void DeleteCurier(int id)
        {
            using (var connection = DBManager.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand("DELETE FROM Curieri WHERE IdCurier = @id", connection))
                {
                    command.Parameters.AddWithValue("id", id);

                    command.ExecuteNonQuery();
                }
                connection.Close();
            }
        }

        public Curier GetCurierByZona(int zona)
        {
            using (var connection = DBManager.GetConnection())
            {
                connection.Open();
                string sql = "SELECT TOP 1 IdCurier, Nume, Telefon, Zona FROM Curieri WHERE Zona = @zona";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("zona", zona);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var curier = new Curier();
                            curier.IdCurier = reader.GetInt32(reader.GetOrdinal("IdCurier"));
                            curier.Nume = reader.GetString(reader.GetOrdinal("Nume"));
                            curier.Telefon = reader.GetString(reader.GetOrdinal("Telefon"));
                            curier.Zona = reader.GetInt32(reader.GetOrdinal("Zona"));

                            return curier;
                        }
                    }
                }
            }
            return null;
        }
    }
    
}
