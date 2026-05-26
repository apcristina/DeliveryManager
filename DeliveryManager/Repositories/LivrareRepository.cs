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
    public class LivrareRepository
    {
        public List<Livrare> GetAllLivrari()
        {
            var lista = new List<Livrare>();
            using (var connection = DBManager.GetConnection())
            {
                connection.Open();

                string sql = @"SELECT l.IdLivrare, l.Status,
                                      col.AWB, col.Valoare, col.Greutate, col.DataLivrare, col.DataPlasare,
                                      cr.IdCurier, cr.Nume AS NumeCurier, cr.Telefon AS TelefonCurier, cr.Zona AS ZonaCurier,
                                      cd.Nume AS NumeDest, cd.Prenume AS PrenumeDest,
                                      ad.Localitate, ad.Strada, ad.Numar, ad.Judet, ad.CodPostal
                               FROM Livrari l
                               INNER JOIN Colete col ON l.IdColet = col.IdColet
                               INNER JOIN Curieri cr ON l.IdCurier = cr.IdCurier
                               INNER JOIN Clienti cd ON col.IdDestinatar = cd.IdClient
                               INNER JOIN Adrese ad ON l.IdAdresaLivrare = ad.IdAdresa";

                using (var command = new SqlCommand(sql, connection))
                {
                    var reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        var livrare = new Livrare();
                        livrare.IdLivrare = reader.GetInt32(reader.GetOrdinal("IdLivrare"));
                        livrare.Status = (Status)reader.GetInt32(reader.GetOrdinal("Status"));

                        livrare.Comanda = new Colet();
                        livrare.Comanda.AWB = reader.GetString(reader.GetOrdinal("AWB"));
                        livrare.Comanda.Valoare = reader.GetDecimal(reader.GetOrdinal("Valoare"));
                        livrare.Comanda.Greutate = reader.GetDouble(reader.GetOrdinal("Greutate"));
                        livrare.Comanda.DataLivrare = reader.GetDateTime(reader.GetOrdinal("DataLivrare"));
                        livrare.Comanda.DataPlasare = reader.GetDateTime(reader.GetOrdinal("DataPlasare"));

                        livrare.Comanda.Destinatar = new Client
                        {
                            Nume = reader.GetString(reader.GetOrdinal("NumeDest")),
                            Prenume = reader.GetString(reader.GetOrdinal("PrenumeDest"))
                        };

                        livrare.Curier = new Curier();
                        livrare.Curier.IdCurier = reader.GetInt32(reader.GetOrdinal("IdCurier"));
                        livrare.Curier.Nume = reader.GetString(reader.GetOrdinal("NumeCurier"));
                        livrare.Curier.Telefon = reader.GetString(reader.GetOrdinal("TelefonCurier"));
                        livrare.Curier.Zona = reader.GetInt32(reader.GetOrdinal("ZonaCurier"));

                        livrare.AdresaLivrare = new Adresa();
                        livrare.AdresaLivrare.Localitate = reader.GetString(reader.GetOrdinal("Localitate"));
                        livrare.AdresaLivrare.Strada = reader.GetString(reader.GetOrdinal("Strada"));
                        livrare.AdresaLivrare.Numar = reader.GetString(reader.GetOrdinal("Numar"));
                        livrare.AdresaLivrare.Judet = reader.GetString(reader.GetOrdinal("Judet"));
                        livrare.AdresaLivrare.CodPostal = reader.GetString(reader.GetOrdinal("CodPostal"));

                        lista.Add(livrare);
                    }
                }
            }

            return lista;
        }

        public void AddLivrare(Livrare livrare, int idDestinatar, int idExpeditor)
        {
            string awbUnic = livrare.Comanda.AWB;
            int idCurier = livrare.Curier.IdCurier;
            int statusLivrare = (int)livrare.Status;

            using (var connection = DBManager.GetConnection())
            {
                connection.Open();

                int idColetGenerat = 0;
                string sqlColet = @"INSERT INTO Colete (AWB, IdDestinatar, IdExpeditor, Valoare, Greutate, DataLivrare, DataPlasare)
                            VALUES (@awb, @idDest, @idExp, @valoare, @greutate, @dataLiv, @dataPlas);
                            SELECT SCOPE_IDENTITY();";

                using (var cmdColet = new SqlCommand(sqlColet, connection))
                {
                    cmdColet.Parameters.AddWithValue("awb", awbUnic);
                    cmdColet.Parameters.AddWithValue("idDest", idDestinatar);
                    cmdColet.Parameters.AddWithValue("idExp", idExpeditor);
                    cmdColet.Parameters.AddWithValue("valoare", livrare.Comanda.Valoare);
                    cmdColet.Parameters.AddWithValue("greutate", livrare.Comanda.Greutate);
                    cmdColet.Parameters.AddWithValue("dataLiv", livrare.Comanda.DataLivrare);
                    cmdColet.Parameters.AddWithValue("dataPlas", livrare.Comanda.DataPlasare);

                    idColetGenerat = Convert.ToInt32(cmdColet.ExecuteScalar());
                }

                string sqlLivrare = @"INSERT INTO Livrari (IdColet, IdCurier, IdAdresaLivrare, Status) 
                             VALUES (@idColet, @idCurier, (SELECT TOP 1 IdAdresa FROM Clienti WHERE IdClient = @idDest), @status)";

                using (var cmdLivrare = new SqlCommand(sqlLivrare, connection))
                {
                    cmdLivrare.Parameters.AddWithValue("idColet", idColetGenerat);
                    cmdLivrare.Parameters.AddWithValue("idCurier", idCurier);
                    cmdLivrare.Parameters.AddWithValue("idDest", idDestinatar);
                    cmdLivrare.Parameters.AddWithValue("status", statusLivrare);

                    cmdLivrare.ExecuteNonQuery();
                }
            }
        }

        public void UpdateLivrare(Livrare livrare)
        {
            using (var connection = DBManager.GetConnection())
            {
                connection.Open();
                string sql = "UPDATE Livrari SET Status = @status WHERE IdLivrare = @id";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("id", livrare.IdLivrare);
                    command.Parameters.AddWithValue("status", (int)livrare.Status);

                    command.ExecuteNonQuery();
                }

                if (livrare.Status == Status.Finalizat && livrare.Comanda != null)
                {
                    string sqlColet = @"UPDATE Colete 
                                        SET DataLivrare = @dataLivrare 
                                        WHERE IdColet = (SELECT IdColet FROM Livrari WHERE IdLivrare = @idLivrare)";

                    using (var cmdColet = new SqlCommand(sqlColet, connection))
                    {
                        cmdColet.Parameters.AddWithValue("idLivrare", livrare.IdLivrare);
                        cmdColet.Parameters.AddWithValue("dataLivrare", livrare.Comanda.DataLivrare);
                        cmdColet.ExecuteNonQuery();
                    }
                }
            }
        }

        public void DeleteLivrare(int id)
        {
            using (var connection = DBManager.GetConnection())
            {
                connection.Open();

                int idColetDeSters = 0;
                using (var cmdAfla = new SqlCommand("SELECT IdColet FROM Livrari WHERE IdLivrare = @id", connection))
                {
                    cmdAfla.Parameters.AddWithValue("id", id);
                    var obj = cmdAfla.ExecuteScalar();
                    if (obj != null) idColetDeSters = Convert.ToInt32(obj);
                }

                using (var command = new SqlCommand("DELETE FROM Livrari WHERE IdLivrare = @id", connection))
                {
                    command.Parameters.AddWithValue("id", id);
                    command.ExecuteNonQuery();
                }

                if (idColetDeSters > 0)
                {
                    using (var commandColet = new SqlCommand("DELETE FROM Colete WHERE IdColet = @idColet", connection))
                    {
                        commandColet.Parameters.AddWithValue("idColet", idColetDeSters);
                        commandColet.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}