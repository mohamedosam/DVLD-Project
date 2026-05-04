using DataLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Busniss_Layer
{
    public class ClsTestAndAppointmentsBUS
    {
        public enum enMode { AddnewMode = 0, UpdateMode = 1 };

        public int _TestAppointmentID { set; get; }
        public int _TestTypeID { get; set; }
        public int _LocalDrivingLicenseApplicationID { get; set; }
        public DateTime _AppointmentDate { get; set; }
        public decimal _PaidFees { get; set; }
        public int _CreatedByUserID { get; set; }
        public bool _IsLocked { get; set; }
         enMode  _Mode { get; set; }

        public ClsTestAndAppointmentsBUS()
        {

            _TestAppointmentID = 0;
            _TestTypeID = 0;
            _LocalDrivingLicenseApplicationID = 0;
            _AppointmentDate = DateTime.Now;
            _PaidFees = 0;
            _CreatedByUserID = 0;
            _IsLocked = true;
            _Mode = enMode.AddnewMode;

        }
        public ClsTestAndAppointmentsBUS(int TestAppointmentID ,int TestTypeID , int LocalDrivingLicenseApplicationID , DateTime AppointmentDate , decimal PaidFees , int CreatedByUserID , bool IsLocked)
        {

            _TestAppointmentID = TestAppointmentID;
            _TestTypeID = TestTypeID;
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _AppointmentDate = AppointmentDate;
            _PaidFees = PaidFees;
            _CreatedByUserID = CreatedByUserID;
            _IsLocked = IsLocked;
            _Mode = enMode.UpdateMode;
        }




        public static decimal GetFeesByTestType(int TestTypeID)
        {
            return ClsTestsAndAppointmentsData.GetFeesByTestType(TestTypeID);
        }


        public static int GetNumberOfTestTrials (int TestTypeID, int LocalDrivingLicenseApplicationID)
        {
            return ClsTestsAndAppointmentsData.GetTrailsByTestIDAndLDLAppID(TestTypeID, LocalDrivingLicenseApplicationID);
        }
        public static ClsTestAndAppointmentsBUS FindAppointmentByID(int AppointmentID)
        {

            int testTypeID = 0, localDrivingLicenseApplicationID = 0, createdByUserID = 0;
            DateTime appointmentDate = DateTime.MinValue;
            decimal paidFees = 0;
            bool isLocked = false;

            ClsTestsAndAppointmentsData.FindAppointmentByID(AppointmentID,ref testTypeID, ref localDrivingLicenseApplicationID, ref appointmentDate, ref paidFees, ref createdByUserID, ref isLocked);

           return new ClsTestAndAppointmentsBUS(AppointmentID, testTypeID, localDrivingLicenseApplicationID, appointmentDate, paidFees, createdByUserID, isLocked);
        }

        public static DataTable GetAppointmentOfApplicant(int LocalDrivingLicenseApplicationID , int TestTypeID)
        {
            return ClsTestsAndAppointmentsData.GetAppointmentsListByLocalDrivingLicenseApplicationIDandTestTypeID(LocalDrivingLicenseApplicationID, TestTypeID);
        }


       public static bool TakeTest(int TestAppointmentID, bool TestResult , int CreatedByUserID, string Notes = "No Notes")
        {
            int TestID = ClsTestsAndAppointmentsData.AddNewTest(TestAppointmentID, TestResult, CreatedByUserID, Notes);
            return (TestID != -1);
        }


        private bool _AddApplication()
        {

            this._TestAppointmentID = ClsTestsAndAppointmentsData.AddNewAppointment(this._TestTypeID, this._AppointmentDate, this._LocalDrivingLicenseApplicationID, this._PaidFees, this._CreatedByUserID, this._IsLocked);




            return (this._TestAppointmentID != -1);



        }

        private bool _UpdateApplicaiton()
        {

            return (ClsTestsAndAppointmentsData.UpdateAppointmentDate(this._TestAppointmentID, this._AppointmentDate ,this._IsLocked));
        }




        public bool Save()
        {

            switch (_Mode)
            {

                case enMode.AddnewMode:
                    if (_AddApplication())
                    {
                        _Mode = enMode.UpdateMode;
                        return true;

                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpdateMode:
                    return _UpdateApplicaiton();


                default:
                    return false;
            }



        }


    }
}
