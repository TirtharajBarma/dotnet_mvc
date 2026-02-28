using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using global::MVCwithADO.Models;
using Microsoft.Extensions.Configuration;


namespace MVCwithADO.Data
{
    public class StudentRepository
    {
        private readonly string _connectionString;

        public StudentRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        public List<Student> GetAllStudents()
        {
            List<Student> students = new List<Student>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT Id, Name, Age, City FROM StudentsMaster";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    students.Add(new Student
                    {
                        Id = (int)reader["Id"],
                        Name = reader["Name"].ToString() ?? string.Empty,
                        Age = (int)reader["Age"],
                        City = reader["City"].ToString() ?? string.Empty
                    });
                }
            }

            return students;
        }
    }
}