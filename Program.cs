using System;
using System.Data;
using System.Data.SqlClient;
using System.Net.NetworkInformation;
using System.Xml.Linq;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CreateStudent("Raju", 46, "Male", "Kathmandu");
            Display();
                      
            Console.ReadLine();
        }
        public static void CreateStudent(string Name, int Age, string Gender, string District)
        {
            SqlConnection conn = new SqlConnection("Data Source=(localdb)\\mssqllocaldb; Database=LG_DB; Integrated Security=True;");
            SqlCommand cmd = new SqlCommand("INSERT INTO tbinfo (Name, Age, Gender, District) VALUES (@name, @age, @gender, @district)", conn);
            cmd.Parameters.AddWithValue("@name", Name);
            cmd.Parameters.AddWithValue("@age", Age);
            cmd.Parameters.AddWithValue("@gender", Gender);
            cmd.Parameters.AddWithValue("@district", District);

            conn.Open();
            cmd.ExecuteNonQuery();
            Console.WriteLine("Data Saved Successfully");
        }

        public static void UpdateStudent(string Name, int Age, string Gender, string District, int id)
        {
            SqlConnection conn = new SqlConnection("Data Source=(localdb)\\mssqllocaldb; Database=LG_DB; Integrated Security=True;");
            SqlCommand cmd = new SqlCommand("UPDATE tbinfo SET Name=@a, Age=@b, Gender=@c, District=@d WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@a", Name);
            cmd.Parameters.AddWithValue("@b", Age);
            cmd.Parameters.AddWithValue("@c", Gender);
            cmd.Parameters.AddWithValue("@d", District);
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
            Console.WriteLine("Data Updated Successfully");
        }

        public static void DeleteStudent(int id)
        {
            SqlConnection conn = new SqlConnection("Data Source=(localdb)\\mssqllocaldb; Database=LG_DB; Integrated Security=True;");
            SqlCommand cmd = new SqlCommand("delete from tbifo WHERE Id=@id", conn);
            
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
            Console.WriteLine("Data Deleted");
        }

        public static void Display()
        {
            SqlConnection conn = new SqlConnection("Data Source=(localdb)\\mssqllocaldb; Database=LG_DB; Integrated Security=True;");
            SqlCommand cmd = new SqlCommand("SELECT * FROM  tbinfo", conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                Console.WriteLine($"{dt.Rows[i]["ID"]}      {dt.Rows[i]["Name"]}        {dt.Rows[i]["Age"]}      {dt.Rows[i]["Gender"]}     {dt.Rows[i]["District"]}");
            }
        }
    }
}
