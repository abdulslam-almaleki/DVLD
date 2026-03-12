using System;
using System.Data;
using System.Data.SqlClient;
using DataAccessSettings;
namespace DriverDataAccess
{
    public static class DriversDataAccess
    {
        public static bool GetDriversInfoByID(int DriverID, ref int PersonID, ref int CreatedByUserID, ref object CreatedDate)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString))
            {
                string query = "SELECT * FROM Drivers WHERE DriverID = @DriverID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@DriverID", DriverID);
                try
                {
                    connection.Open(); SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        isFound = true;
                        PersonID = (int)reader["PersonID"];
                        CreatedByUserID = (int)reader["CreatedByUserID"];
                        CreatedDate = (object)reader["CreatedDate"];
                    }
                    reader.Close();
                }
                catch { isFound = false; }
            }
            return isFound;
        }
        public static bool GetDriversInfoByPersonID(ref int DriverID, int PersonID, ref int CreatedByUserID, ref object CreatedDate)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString))
            {
                string query = "SELECT * FROM Drivers WHERE PersonID = @PersonID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@PersonID", PersonID);
                try
                {
                    connection.Open(); SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        isFound = true;
                        DriverID = (int)reader["DriverID"];
                        CreatedByUserID = (int)reader["CreatedByUserID"];
                        CreatedDate = (object)reader["CreatedDate"];
                    }
                    reader.Close();
                }
                catch { isFound = false; }
            }
            return isFound;
        }

        public static int AddNew(int PersonID, int CreatedByUserID, object CreatedDate)
        {
            int ID = -1;
            using (SqlConnection conn = new SqlConnection(ConnectionString.ConnectingString))
            {
                string q = @"INSERT INTO Drivers (PersonID,CreatedByUserID,CreatedDate) VALUES (@PersonID,@CreatedByUserID,@CreatedDate); SELECT SCOPE_IDENTITY();";
                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@PersonID", (object)PersonID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedByUserID", (object)CreatedByUserID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedDate", (object)CreatedDate ?? DBNull.Value);
                try { conn.Open(); object res = cmd.ExecuteScalar(); if (res != null && int.TryParse(res.ToString(), out int insID)) ID = insID; } catch { }
            }
            return ID;
        }

        public static bool Update(int DriverID, int PersonID, int CreatedByUserID, object CreatedDate)
        {
            int rows = 0;
            using (SqlConnection conn = new SqlConnection(ConnectionString.ConnectingString))
            {
                string q = "UPDATE Drivers SET PersonID=@PersonID,CreatedByUserID=@CreatedByUserID,CreatedDate=@CreatedDate WHERE DriverID=@DriverID";
                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@DriverID", (object)DriverID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PersonID", (object)PersonID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedByUserID", (object)CreatedByUserID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedDate", (object)CreatedDate ?? DBNull.Value);
                try { conn.Open(); rows = cmd.ExecuteNonQuery(); } catch { return false; }
            }
            return rows > 0;
        }

        public static DataTable GetAll() { DataTable dt = new DataTable(); using (SqlConnection conn = new SqlConnection(ConnectionString.ConnectingString)) { SqlCommand cmd = new SqlCommand("SELECT * FROM Drivers_View order by FullName", conn); try { conn.Open(); SqlDataReader reader = cmd.ExecuteReader(); if (reader.HasRows) dt.Load(reader); reader.Close(); } catch { } } return dt; }

        public static bool Delete(int DriverID) { int rows = 0; using (SqlConnection conn = new SqlConnection(ConnectionString.ConnectingString)) { SqlCommand cmd = new SqlCommand("DELETE FROM Drivers WHERE DriverID=@DriverID", conn); cmd.Parameters.AddWithValue("@DriverID", DriverID); try { conn.Open(); rows = cmd.ExecuteNonQuery(); } catch { } } return rows > 0; }
    }
}
