using DeliveryManager.Data;
using DeliveryManager.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeliveryManager.Repositories
{
    public class ColetRepository
    {
        public List<Colet> GetAllColete()
        {
            var lista = new List<Colet>();
            using (var connection = DBManager.GetConnection())
            {
                connection.Open();
                string sql = @"SELECT c.IdColet, c.AWB, c.Valoare, c.Greutate, c.DataLivrare, c.DataPlasare,
                                      ed.Nume AS NumeExp, ed.Prenume AS PrenumeExp,
                                      de.Nume AS NumeDest, de.Prenume AS PrenumeDest
                               FROM Colete c
                               INNER JOIN Clienti ed ON c.IdExpeditor = ed.IdClient
                               INNER JOIN Clienti de ON c.IdDestinatar = de.IdClient";

                using (var command = new SqlCommand(sql, connection))
                {
                    var reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        var colet = new Colet();
                        colet.AWB = reader.GetString(reader.GetOrdinal("AWB"));
                        colet.Valoare = reader.GetDecimal(reader.GetOrdinal("Valoare"));
                        colet.Greutate = reader.GetDouble(reader.GetOrdinal("Greutate"));
                        colet.DataLivrare = reader.GetDateTime(reader.GetOrdinal("DataLivrare"));
                        colet.DataPlasare = reader.GetDateTime(reader.GetOrdinal("DataPlasare"));

                        colet.Expeditor = new Client
                        {
                            Nume = reader.GetString(reader.GetOrdinal("NumeExp")),
                            Prenume = reader.GetString(reader.GetOrdinal("PrenumeExp"))
                        };

                        colet.Destinatar = new Client
                        {
                            Nume = reader.GetString(reader.GetOrdinal("NumeDest")),
                            Prenume = reader.GetString(reader.GetOrdinal("PrenumeDest"))
                        };

                        lista.Add(colet);
                    }
                }
            }
            return lista;
        }
    }
}
