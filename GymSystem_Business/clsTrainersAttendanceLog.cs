using GymSystem_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem_Business
{
    public class clsTrainersAttendanceLog
    {
       

        public enum enAttendanceStatus { CheckedIn = 1, CheckedOut = 2 }

        public int LogID { get; set; }
        public int TrainerID { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public int CreatedByUserID { get; set; }
        public byte Status { get; set; }

        public clsTrainersAttendanceLog()
        {
            this.LogID = -1;
            this.TrainerID = -1;
            this.CheckInDate = DateTime.Now;
            this.CheckOutDate = null;
            this.CreatedByUserID = -1;
            this.Status = (byte)enAttendanceStatus.CheckedIn;

            
        }


        private bool _AddNewLog()
        {
            this.LogID = TrainersAttendanceLogData.AddNewLog(this.TrainerID, this.CheckInDate, this.CheckOutDate, this.CreatedByUserID, this.Status);
            return (this.LogID != -1);
        }

        public bool Save()
        {
              
                    if (_AddNewLog())
                    {
                       
                        return true;
                    }
                    return false;
        }

        public static bool CheckOut(int LogID)
        {
            return TrainersAttendanceLogData.CheckOutByLogID(LogID);
        }

        public static bool DeleteLog(int logID)
        {
            return TrainersAttendanceLogData.DeleteLog(logID);
        }

        public static DataTable GetAllTodayAttendanceLogs()
        {
            return TrainersAttendanceLogData.GetAllTodayAttendanceLogs();
        }

        public static DataTable GetTrainersBySpecialization(int specializationID)
        {
            return TrainersAttendanceLogData.GetTrainersBySpecialization(specializationID);
        }
    }
}
