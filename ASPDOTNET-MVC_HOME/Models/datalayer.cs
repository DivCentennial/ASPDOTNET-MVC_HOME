using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ASPDOTNET_MVC_HOME.Models
{
    public class datalayer
    {
        SqlConnection con;

        void dbconn()
        {
            con = new SqlConnection("Data Source=DIVYANSHOO\\SQLEXPRESS;Initial Catalog=Company;Integrated Security=True;");
            con.Open();
        }

        // Get all departments
        public IEnumerable<Dept> GetDepts()
        {
            List<Dept> lstdept = new List<Dept>();
            dbconn();
            SqlCommand cmd = new SqlCommand("SELECT * FROM Department_Details", con);
            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                lstdept.Add(new Dept
                {
                    Department_ID = Convert.ToInt32(rdr["Department_ID"]),
                    Department_Name = rdr["Department_Name"].ToString()
                });
            }

            con.Close();
            return lstdept;
        }

        // Get single department
        public Dept GetDeptData(int id)
        {
            Dept dpt = new Dept();
            dbconn();
            SqlCommand cmd = new SqlCommand("SELECT * FROM Department_Details WHERE Department_ID=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataReader rdr = cmd.ExecuteReader();

            if (rdr.Read())
            {
                dpt.Department_ID = Convert.ToInt32(rdr["Department_ID"]);
                dpt.Department_Name = rdr["Department_Name"].ToString();
            }

            con.Close();
            return dpt;
        }

        // Create
        public void CreateDept(Dept dpt)
        {
            dbconn();
            SqlCommand cmd = new SqlCommand("INSERT INTO Department_Details (Department_ID, Department_Name) VALUES (@id, @name)", con);
            cmd.Parameters.AddWithValue("@id", dpt.Department_ID);
            cmd.Parameters.AddWithValue("@name", dpt.Department_Name);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        // Update
        public void UpdateDept(Dept dpt)
        {
            dbconn();
            SqlCommand cmd = new SqlCommand("UPDATE Department_Details SET Department_Name=@name WHERE Department_ID=@id", con);
            cmd.Parameters.AddWithValue("@id", dpt.Department_ID);
            cmd.Parameters.AddWithValue("@name", dpt.Department_Name);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        // Delete
        public void DeleteDept(int id)
        {
            dbconn();
            SqlCommand cmd = new SqlCommand("DELETE FROM Department_Details WHERE Department_ID=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}