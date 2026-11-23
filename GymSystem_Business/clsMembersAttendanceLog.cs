using GymSystem_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem_Business
{
    public class clsMembersAttendanceLog
    {
        public int LogID { get; set; }
        public int MemberID { get; set; }
        public DateTime CheckInDate { get; set; }

        public clsMembersAttendanceLog()
        {
            this.LogID = -1;
            this.MemberID = -1;
            this.CheckInDate = DateTime.Now;
            
        }
        private bool _AddNewAttendanceLog()
        {
            this.LogID = clsMembersAttendanceLogData.AddNewAttendanceLog(this.MemberID, this.CheckInDate);
            return (this.LogID != -1);
        }
        public static bool DeleteAttendanceLog(int logID)
        {
            return clsMembersAttendanceLogData.DeleteAttendanceLog(logID);
        }
        public static DataTable GetAllAttendanceLogs()
        {
            return clsMembersAttendanceLogData.GetAllAttendanceLogs();
        }
        public bool Save()
        {
            if (_AddNewAttendanceLog())
            {

                return true;
            }
            return false;
        }
    }
}
