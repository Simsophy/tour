using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace WindowsFormsApp2.Data
{
    public class TransportRepository
    {
        private readonly string connectionString = "server=localhost;user=root;database=tour_db;port=3306;password=;";

        public List<Transport> GetAll()
        {
            var list = new List<Transport>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM transports";
                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Transport
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Type = reader["type"].ToString(),
                            Company = reader["company"].ToString(),
                            Status = reader["status"].ToString(),
                            Capacity = Convert.ToInt32(reader["capacity"]),
                            RegistrationNumber = reader["registrationnumber"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public void Add(Transport t)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO transports (type, company, status, capacity, registrationnumber) VALUES (@type, @comp, @stat, @cap, @reg)";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@type", t.Type);
                    cmd.Parameters.AddWithValue("@comp", t.Company);
                    cmd.Parameters.AddWithValue("@stat", t.Status);
                    cmd.Parameters.AddWithValue("@cap", t.Capacity);
                    cmd.Parameters.AddWithValue("@reg", t.RegistrationNumber);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Transport t)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE transports SET type=@type, company=@comp, status=@stat, capacity=@cap, registrationnumber=@reg WHERE id=@id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", t.Id);
                    cmd.Parameters.AddWithValue("@type", t.Type);
                    cmd.Parameters.AddWithValue("@comp", t.Company);
                    cmd.Parameters.AddWithValue("@stat", t.Status);
                    cmd.Parameters.AddWithValue("@cap", t.Capacity);
                    cmd.Parameters.AddWithValue("@reg", t.RegistrationNumber);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM transports WHERE id=@id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}