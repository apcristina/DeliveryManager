using DeliveryManager.Data;
using DeliveryManager.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeliveryManager.Repositories
{
    public class ClientRepository
    {
        public List<Client> GetAllClienti()
        {
            List<Client> listaClienti = new List<Client>();

            using (SqlConnection conn = DBManager.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT 
                        c.IdClient, 
                        c.Nume, 
                        c.Prenume, 
                        c.Telefon, 
                        c.Email, 
                        a.Localitate, 
                        a.Strada, 
                        a.Numar,
                        a.Judet, a.CodPostal
                       FROM Clienti c LEFT JOIN Adrese a ON c.IdAdresa = a.IdAdresa";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Client client = new Client();
                            
                                client.IdClient = reader.GetInt32(reader.GetOrdinal("IdClient"));
                                client.Nume = reader.GetString(reader.GetOrdinal("Nume"));
                                client.Prenume = reader.GetString(reader.GetOrdinal("Prenume"));
                                client.Telefon = reader.GetString(reader.GetOrdinal("Telefon"));

                                int emailOrdinal = reader.GetOrdinal("Email");
                                client.Email = !reader.IsDBNull(emailOrdinal) ? reader.GetString(emailOrdinal) : null;

                                client.Adresa = new Adresa
                                {
                                    Localitate = reader.GetString(reader.GetOrdinal("Localitate")),
                                    Strada = reader.GetString(reader.GetOrdinal("Strada")),
                                    Numar = reader.GetString(reader.GetOrdinal("Numar")),
                                    Judet = reader.GetString(reader.GetOrdinal("Judet")),
                                    CodPostal = reader.GetString(reader.GetOrdinal("CodPostal"))
                                };

                             listaClienti.Add(client);

                        }
                    }
                }
            }

            return listaClienti;
        }

        public void AddClient(Client client)
        {
            using (SqlConnection conn = DBManager.GetConnection())
            {
                conn.Open();

                string sqlAdresa = @"INSERT INTO Adrese (Strada, Numar, Localitate, Judet, CodPostal, Zona) 
                                     OUTPUT INSERTED.IdAdresa 
                                     VALUES (@Strada, @Numar, @Localitate, @Judet, @CodPostal, @Zona)";

                int idAdresaGenerat;

                using (SqlCommand cmdAdresa = new SqlCommand(sqlAdresa, conn))
                {
                    cmdAdresa.Parameters.AddWithValue("@Strada", client.Adresa.Strada);
                    cmdAdresa.Parameters.AddWithValue("@Numar", client.Adresa.Numar);
                    cmdAdresa.Parameters.AddWithValue("@Localitate", client.Adresa.Localitate);
                    cmdAdresa.Parameters.AddWithValue("@Judet", client.Adresa.Judet);
                    cmdAdresa.Parameters.AddWithValue("@CodPostal", client.Adresa.CodPostal);
                    cmdAdresa.Parameters.AddWithValue("@Zona", client.Adresa.Zona);

                    idAdresaGenerat = (int)cmdAdresa.ExecuteScalar();
                }

                string sqlClient = @"INSERT INTO Clienti (Nume, Prenume, Telefon, Email, IdAdresa) 
                                     VALUES (@Nume, @Prenume, @Telefon, @Email, @IdAdresa)";

                using (SqlCommand cmdClient = new SqlCommand(sqlClient, conn))
                {
                    cmdClient.Parameters.AddWithValue("@Nume", client.Nume);
                    cmdClient.Parameters.AddWithValue("@Prenume", client.Prenume);
                    cmdClient.Parameters.AddWithValue("@Telefon", client.Telefon);
                    cmdClient.Parameters.AddWithValue("@Email", (object)client.Email ?? DBNull.Value);
                    cmdClient.Parameters.AddWithValue("@IdAdresa", idAdresaGenerat);

                    cmdClient.ExecuteNonQuery();
                }
            }
        }

        public void UpdateClient(Client client)
        {
            using (SqlConnection conn = DBManager.GetConnection())
            {
                conn.Open();
                string sqlAdresa = @"UPDATE Adrese 
                             SET Strada = @Strada, Numar = @Numar, CodPostal = @CodPostal, Zona = @Zona
                             WHERE IdAdresa = (SELECT IdAdresa FROM Clienti WHERE IdClient = @IdClient)";

                using (SqlCommand cmdAdresa = new SqlCommand(sqlAdresa, conn))
                {
                    cmdAdresa.Parameters.AddWithValue("@Strada", client.Adresa.Strada);
                    cmdAdresa.Parameters.AddWithValue("@Numar", client.Adresa.Numar);
                    cmdAdresa.Parameters.AddWithValue("@CodPostal", client.Adresa.CodPostal);
                    cmdAdresa.Parameters.AddWithValue("@Zona", client.Adresa.Zona);
                    cmdAdresa.Parameters.AddWithValue("@IdClient", client.IdClient); 

                    cmdAdresa.ExecuteNonQuery();
                }

                string sqlClient = @"UPDATE Clienti 
                             SET Nume = @Nume, Prenume = @Prenume, Telefon = @Telefon, Email = @Email
                             WHERE IdClient = @IdClient";

                using (SqlCommand cmdClient = new SqlCommand(sqlClient, conn))
                {
                    cmdClient.Parameters.AddWithValue("@Nume", client.Nume);
                    cmdClient.Parameters.AddWithValue("@Prenume", client.Prenume);
                    cmdClient.Parameters.AddWithValue("@Telefon", client.Telefon);
                    cmdClient.Parameters.AddWithValue("@Email", (object)client.Email ?? DBNull.Value);
                    cmdClient.Parameters.AddWithValue("@IdClient", client.IdClient);

                    cmdClient.ExecuteNonQuery();
                }
            }
        }
    }
}
