using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace GymSystem_DataAccess
{
    public class clsMembersAttendanceLogData
    {
        public static int AddNewAttendanceLog(int memberID, DateTime checkInDate)
        {
            int newLogID = -1;

            string query = @"INSERT INTO AttendanceLog (MemberID, CheckInDate)
                             VALUES (@MemberID, @CheckInDate);
                             SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MemberID", memberID);
                    command.Parameters.AddWithValue("@CheckInDate", checkInDate);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && int.TryParse(result.ToString(), out int insertedID))
                        {
                            newLogID = insertedID;
                        }
                    }
                    catch (Exception ex)
                    {
                        LoggerHelperData.LogError("MembersAttendanceLogData.AddNewAttendanceLog", ex);
                        newLogID = -1;
                    }
                }
            }

            return newLogID;
        }

        public static bool DeleteAttendanceLog(int logID)
        {
            int rowsAffected = 0;

            string query = "DELETE FROM MembersAttendanceLog WHERE LogID = @LogID;";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@LogID", logID);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        LoggerHelperData.LogError("MembersAttendanceLogData.DeleteAttendanceLog", ex);
                        rowsAffected = 0;
                    }
                }
            }

            return (rowsAffected > 0);
        }
        public static DataTable GetAllAttendanceLogs()
        {
            DataTable dt = new DataTable();

            string query = @"SELECT *
                             FROM MembersAttandanceLogView
                             ORDER BY CheckInDate DESC, LogID DESC;";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dt.Load(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LoggerHelperData.LogError("MembersAttendanceLogData.GetAllAttendanceLogs", ex);
                    }
                }
            }

            return dt;
        }
    }
}
