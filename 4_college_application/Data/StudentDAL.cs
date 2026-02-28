using System.Data;
using System.Data.SqlClient;
using form.Models;

namespace form.Data;

public class StudentDAL
{
    private readonly string _connectionString;

    public StudentDAL(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }

    private string CalculateGrade(int m1, int m2, int m3, int m4)
    {
        if (m1 < 35 || m2 < 35 || m3 < 35 || m4 < 35)
            return "Fail";

        int total = m1 + m2 + m3 + m4;
        
        if (total >= 240 && m1 >= 50 && m2 >= 50 && m3 >= 50 && m4 >= 50)
            return "First";
        
        if (total >= 192)
            return "Second";
        
        return "Fail";
    }

    // Get all students
    public List<Student> GetAllStudents()
    {
        List<Student> students = new List<Student>();

        using (SqlConnection conn = new SqlConnection(_connectionString))
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM [college master]", conn);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                students.Add(new Student
                {
                    Id = Convert.ToInt64(reader["id"]),
                    Name = reader["name"].ToString(),
                    Dob = reader["Dob"].ToString(),
                    PinCode = Convert.ToInt32(reader["pincode"]),
                    Address = reader["address"].ToString(),
                    Gender = reader["gender"].ToString(),
                    M1 = Convert.ToInt32(reader["m1"]),
                    M2 = Convert.ToInt32(reader["m2"]),
                    M3 = Convert.ToInt32(reader["m3"]),
                    M4 = Convert.ToInt32(reader["m4"]),
                    Grade = reader["grade"].ToString(),
                    PhoneNo = Convert.ToInt64(reader["phoneNo"]),
                    Department = reader["department"].ToString(),
                    Photo = reader["photo"] != DBNull.Value ? reader["photo"].ToString() : null
                });
            }
        }

        return students;
    }

    // Get student by ID
    public Student GetStudentById(long id)
    {
        Student student = null;

        using (SqlConnection conn = new SqlConnection(_connectionString))
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM [college master] WHERE id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                student = new Student
                {
                    Id = Convert.ToInt64(reader["id"]),
                    Name = reader["name"].ToString(),
                    Dob = reader["Dob"].ToString(),
                    PinCode = Convert.ToInt32(reader["pincode"]),
                    Address = reader["address"].ToString(),
                    Gender = reader["gender"].ToString(),
                    M1 = Convert.ToInt32(reader["m1"]),
                    M2 = Convert.ToInt32(reader["m2"]),
                    M3 = Convert.ToInt32(reader["m3"]),
                    M4 = Convert.ToInt32(reader["m4"]),
                    Grade = reader["grade"].ToString(),
                    PhoneNo = Convert.ToInt64(reader["phoneNo"]),
                    Department = reader["department"].ToString(),
                    Photo = reader["photo"] != DBNull.Value ? reader["photo"].ToString() : null
                };
            }
        }

        return student;
    }

    // Add new student
    public bool AddStudent(Student student)
    {
        try
        {
            // Check for duplicate phone number
            if (IsPhoneNumberExists(student.PhoneNo))
            {
                throw new Exception("A student with this phone number already exists");
            }

            // Calculate grade before saving
            student.Grade = CalculateGrade(student.M1, student.M2, student.M3, student.M4);

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO [college master] (name, Dob, pincode, address, gender, m1, m2, m3, m4, phoneNo, department, photo, grade) VALUES (@Name, @Dob, @PinCode, @Address, @Gender, @M1, @M2, @M3, @M4, @PhoneNo, @Department, @Photo, @Grade)", 
                    conn);
                
                cmd.Parameters.AddWithValue("@Name", student.Name);
                cmd.Parameters.AddWithValue("@Dob", student.Dob);
                cmd.Parameters.AddWithValue("@PinCode", student.PinCode);
                cmd.Parameters.AddWithValue("@Address", student.Address ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Gender", student.Gender ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@M1", student.M1);
                cmd.Parameters.AddWithValue("@M2", student.M2);
                cmd.Parameters.AddWithValue("@M3", student.M3);
                cmd.Parameters.AddWithValue("@M4", student.M4);
                cmd.Parameters.AddWithValue("@PhoneNo", student.PhoneNo);
                cmd.Parameters.AddWithValue("@Department", student.Department ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Photo", student.Photo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Grade", student.Grade);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Database error while adding student: {ex.Message}", ex);
        }
    }

    // Update student
    public bool UpdateStudent(Student student)
    {
        try
        {
            // Check for duplicate phone number (excluding current student)
            if (IsPhoneNumberExists(student.PhoneNo, student.Id))
            {
                throw new Exception("A student with this phone number already exists");
            }

            // Calculate grade before updating
            student.Grade = CalculateGrade(student.M1, student.M2, student.M3, student.M4);

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE [college master] SET name = @Name, Dob = @Dob, pincode = @PinCode, address = @Address, gender = @Gender, m1 = @M1, m2 = @M2, m3 = @M3, m4 = @M4, phoneNo = @PhoneNo, department = @Department, photo = @Photo, grade = @Grade WHERE id = @Id", 
                    conn);
                
                cmd.Parameters.AddWithValue("@Id", student.Id);
                cmd.Parameters.AddWithValue("@Name", student.Name);
                cmd.Parameters.AddWithValue("@Dob", student.Dob);
                cmd.Parameters.AddWithValue("@PinCode", student.PinCode);
                cmd.Parameters.AddWithValue("@Address", student.Address ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Gender", student.Gender ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@M1", student.M1);
                cmd.Parameters.AddWithValue("@M2", student.M2);
                cmd.Parameters.AddWithValue("@M3", student.M3);
                cmd.Parameters.AddWithValue("@M4", student.M4);
                cmd.Parameters.AddWithValue("@PhoneNo", student.PhoneNo);
                cmd.Parameters.AddWithValue("@Department", student.Department ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Photo", student.Photo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Grade", student.Grade);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }
        catch (SqlException ex) when (ex.Message.Contains("trigger") || ex.Message.Contains("cannot update"))
        {
            throw new Exception("Update failed: The table has restrictions. The grade may be auto-calculated by the database.", ex);
        }
        catch (Exception ex)
        {
            throw new Exception($"Database error while updating student: {ex.Message}", ex);
        }
    }

    // Delete student
    public bool DeleteStudent(long id)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM [college master] WHERE id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }
        catch (SqlException ex) when (ex.Message.Contains("REFERENCE constraint") || ex.Message.Contains("FK_"))
        {
            throw new Exception("Cannot delete this student. This record is referenced in other tables (like hostel, library, etc.). Delete those records first.", ex);
        }
        catch (Exception ex)
        {
            throw new Exception($"Database error while deleting student: {ex.Message}", ex);
        }
    }

    // Check if phone number already exists (for duplicate prevention)
    public bool IsPhoneNumberExists(long phoneNo, long? excludeId = null)
    {
        using (SqlConnection conn = new SqlConnection(_connectionString))
        {
            string query = "SELECT COUNT(*) FROM [college master] WHERE phoneNo = @PhoneNo";
            
            // Exclude current student when updating
            if (excludeId.HasValue)
                query += " AND id != @Id";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@PhoneNo", phoneNo);
            
            if (excludeId.HasValue)
                cmd.Parameters.AddWithValue("@Id", excludeId.Value);

            conn.Open();
            int count = (int)cmd.ExecuteScalar();
            return count > 0;
        }
    }
}

