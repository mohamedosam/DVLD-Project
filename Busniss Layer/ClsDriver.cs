using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer;

namespace Busniss_Layer
{
    public class ClsDriver
    {
        public int _DriverID;
        public int _PersonID;
        public int _CreatedByUserID;
        public DateTime _CreatedDate;



        public ClsDriver()
        {
            _DriverID = 0;
            _PersonID = 0;
            _CreatedByUserID = 0;
            _CreatedDate = DateTime.Now;
        }
        public ClsDriver(int driverID, int personID, int createdByUserID, DateTime createdDate)
        {
            _DriverID = driverID;
            _PersonID = personID;
            _CreatedByUserID = createdByUserID;
            _CreatedDate = createdDate;
        }


        public static ClsDriver Find(int DriverID)
        {
            int PersonID = 0, CreatedByUserID = 0;
            DateTime CreatedDate = DateTime.Now;
            if (ClsDriversData.GetDriverByID(DriverID, ref PersonID, ref CreatedByUserID, ref CreatedDate))
            {
                return new ClsDriver(DriverID, PersonID, CreatedByUserID, CreatedDate);
            }
            else
            {
                return null;
            }
        }



        public static int AddNewDriver(int PersonID, int CreatedByUserID, DateTime CreatedDate)
        {
            return ClsDriversData.AddNewDriver(PersonID, CreatedByUserID, CreatedDate);

        }


        public static bool CheckIfPersonIsDriver(int PersonID)
        {
            return ClsDriversData.CheckIfPersonIsDriver(PersonID);

        }


        public void GetDriverByPersonID(int PersonID)
        {
            int DriverID = 0, CreatedByUserID = 0;
            DateTime CreatedDate = DateTime.Now;
            if (ClsDriversData.GetDriverByPersonID(PersonID, ref DriverID, ref CreatedByUserID, ref CreatedDate))
            {
                _DriverID = DriverID;
                _PersonID = PersonID;
                _CreatedByUserID = CreatedByUserID;
                _CreatedDate = CreatedDate;
            }
        }
    }


    }
