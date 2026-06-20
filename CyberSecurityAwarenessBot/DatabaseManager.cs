using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace CyberSecurityAwarenessBot
{
    public class DatabaseManager
    {
        private string connectionString =
            "server=localhost;database=CyberSecurityBotDB;uid=root;pwd=Faizaan101.;";

        public void AddTask(string title)
        {
            using (MySqlConnection conn =
                new MySqlConnection(connectionString))
            {
                conn.Open();

                string query =
                    "INSERT INTO Tasks (Title) VALUES (@title)";

                MySqlCommand cmd =
                    new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@title",
                    title);

                cmd.ExecuteNonQuery();
            }
        }

        public List<string> LoadTasks()
        {
            List<string> tasks =
                new List<string>();

            using (MySqlConnection conn =
                new MySqlConnection(connectionString))
            {
                conn.Open();

                string query =
                    "SELECT Title FROM Tasks";

                MySqlCommand cmd =
                    new MySqlCommand(query, conn);

                MySqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    tasks.Add(
                        reader["Title"].ToString());
                }
            }

            return tasks;
        }

        public void DeleteTask(int taskNumber)
        {
            using (MySqlConnection conn =
                new MySqlConnection(connectionString))
            {
                conn.Open();

                string query =
                    @"DELETE FROM Tasks
              ORDER BY Id
              LIMIT 1 OFFSET @offset";

                MySqlCommand cmd =
                    new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@offset",
                    taskNumber - 1);

                cmd.ExecuteNonQuery();
            }
        }

        public void CompleteTask(int taskNumber)
        {
            using (MySqlConnection conn =
                new MySqlConnection(connectionString))
            {
                conn.Open();

                string query =
                    @"UPDATE Tasks
              SET IsCompleted = 1
              ORDER BY Id
              LIMIT 1 OFFSET @offset";

                MySqlCommand cmd =
                    new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@offset",
                    taskNumber - 1);

                cmd.ExecuteNonQuery();
            }
        }
    }
}