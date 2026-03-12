using System;
using System.Data;
using System.Data.SqlClient;
using DataAccessSettings;

namespace DVLD.DataAccess
{
    public static class TestsDataAccess
    {
        public static bool Find(
            int testID,
            ref int testAppointmentID,
            ref bool testResult,
            ref string notes,
            ref int createdByUserID)
        {
            bool isFound = false;
            using (SqlConnection con = new SqlConnection(ConnectionString.ConnectingString))
            {
                string query = "SELECT * FROM Tests WHERE TestID = @TestID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TestID", testID);

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        isFound = true;
                        testAppointmentID = (int)reader["TestAppointmentID"];
                        testResult = Convert.ToBoolean(reader["TestResult"]);
                        notes = reader["Notes"] != DBNull.Value ? (string)reader["Notes"] : "";
                        createdByUserID = (int)reader["CreatedByUserID"];
                    }

                    reader.Close();
                }
                catch
                {
                    isFound = false;
                }
            }
            return isFound;
        }

        public static bool FindByTestAppointmentID(int TestAppointmentID,
       ref int testID,
       ref int testAppointmentID,
       ref bool testResult,
       ref string notes,
       ref int createdByUserID)
        {
            bool isFound = false;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);


            string query = "SELECT * FROM Tests WHERE TestAppointmentID = @TestAppointmentID";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    testID = (int)reader["testID"];
                    testResult = Convert.ToBoolean(reader["TestResult"]);
                    notes = reader["Notes"] != DBNull.Value ? (string)reader["Notes"] : "";
                    createdByUserID = (int)reader["CreatedByUserID"];
                }

                reader.Close();
            }
            catch
            {
                isFound = false;
            }


            return isFound;
        }
        public static DataTable GetAll()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(ConnectionString.ConnectingString))
            {
                string query = "SELECT * FROM Tests";
                SqlCommand cmd = new SqlCommand(query, con);

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    dt.Load(reader);
                    reader.Close();
                }
                catch
                {
                }
            }
            return dt;
        }

        public static int AddNew(
            int testAppointmentID,
            bool testResult,
            string notes,
            int createdByUserID)
        {
            int newID = -1;

            using (SqlConnection con = new SqlConnection(ConnectionString.ConnectingString))
            {
                string query =
                    @"INSERT INTO Tests (TestAppointmentID, TestResult, Notes, CreatedByUserID)
                      VALUES (@TestAppointmentID, @TestResult, @Notes, @CreatedByUserID);
                         update TestAppointments set IsLocked=1
                         where TestAppointmentID=@testAppointmentID
                      SELECT SCOPE_IDENTITY();";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);
                cmd.Parameters.AddWithValue("@TestResult", testResult);
                cmd.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes);
                cmd.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

                try
                {
                    con.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int id))
                        newID = id;
                }
                catch
                {
                }
            }
            return newID;
        }
        public static bool Update(
            int testID,
            int testAppointmentID,
            bool testResult,
            string notes,int CreatedByUserID)
        {
            int rowsAffected = 0;

            using (SqlConnection con = new SqlConnection(ConnectionString.ConnectingString))
            {
                string query =
                    @"UPDATE Tests
                      SET TestAppointmentID = @TestAppointmentID,
                          TestResult = @TestResult,
                          Notes = @Notes
CreatedByUserID=@CreatedByUserID
                      WHERE TestID = @TestID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@TestID", testID);
                cmd.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);
                cmd.Parameters.AddWithValue("@TestResult", testResult);
                cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                cmd.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes);

                try
                {
                    con.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
                catch
                {
                    return false;
                }
            }
            return rowsAffected > 0;
        }

        public static bool Delete(int testID)
        {
            int rowsAffected = 0;
            using (SqlConnection con = new SqlConnection(ConnectionString.ConnectingString))
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Tests WHERE TestID = @TestID", con);
                cmd.Parameters.AddWithValue("@TestID", testID);

                try
                {
                    con.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
                catch
                {
                }
            }
            return rowsAffected > 0;
        }
        public static bool IsPassed(int AppointmentID, int TestTypeID)
        {

            bool IsFound = false;
            using (SqlConnection con = new SqlConnection(ConnectionString.ConnectingString))
            {
                SqlCommand cmd = new SqlCommand(
                    @"select found=1 from (select ta.TestTypeID,ta.LocalDrivingLicenseApplicationID,t.TestAppointmentID,t.TestID,t.TestResult from TestAppointments ta inner join Tests t on ta.TestAppointmentID=t.TestAppointmentID)
as m where m.TestTypeID=@TestTypeID and TestAppointmentID=@TestAppointmentID and TestResult=1", con);
                cmd.Parameters.AddWithValue("@AppointmentID", AppointmentID);

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    IsFound = reader.HasRows;
                }
                catch
                {
                }
            }
            return IsFound;
        }

        public static bool GetLastTestByPersonAndTestTypeAndLicenseClass
            (int PersonID, int LicenseClassID, int TestTypeID, ref int TestID,
              ref int TestAppointmentID, ref bool TestResult,
              ref string Notes, ref int CreatedByUserID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString);

            string query = @"SELECT  top 1 Tests.TestID, 
                Tests.TestAppointmentID, Tests.TestResult, 
			    Tests.Notes, Tests.CreatedByUserID, Applications.ApplicantPersonID
                FROM            LocalDrivingLicenseApplications INNER JOIN
                                         Tests INNER JOIN
                                         TestAppointments ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                                         Applications ON LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID
                WHERE        (Applications.ApplicantPersonID = @PersonID) 
                        AND (LocalDrivingLicenseApplications.LicenseClassID = @LicenseClassID)
                        AND ( TestAppointments.TestTypeID=@TestTypeID)
                ORDER BY Tests.TestAppointmentID DESC";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    // The record was found
                    isFound = true;
                    TestID = (int)reader["TestID"];
                    TestAppointmentID = (int)reader["TestAppointmentID"];
                    TestResult = (bool)reader["TestResult"];
                    if (reader["Notes"] == DBNull.Value)

                        Notes = "";
                    else
                        Notes = (string)reader["Notes"];

                    CreatedByUserID = (int)reader["CreatedByUserID"];

                }
                else
                {
                    // The record was not found
                    isFound = false;
                }

                reader.Close();


            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }
        public static byte GetPassedTestCount(
          int LocalDrivingLicenseID)
        {
            byte Count =0;

            using (SqlConnection con = new SqlConnection(ConnectionString.ConnectingString))
            {
                string query =
                    @"select PassedCount=count(*) from TestAppointments TA join Tests T
on T.TestAppointmentID=TA.TestAppointmentID
where T.TestResult=1 and TA.LocalDrivingLicenseApplicationID=@LocalDrivingLicenseID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@LocalDrivingLicenseID", LocalDrivingLicenseID);
              
                try
                {
                    con.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && byte.TryParse(result.ToString(), out byte id))
                        Count = id;
                }
                catch
                {
                }
            }
            return Count;
        }


    }
}
