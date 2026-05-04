using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer;


namespace Busniss_Layer
{
    public class ClsCountryBUS
    {
        public static int _CountryID { get; set; }
        public static string _CountryName { get; set; }



        public static string GetCountryNameByID(int ID)
        {
            _CountryID = ID;
                
            string countryName = _CountryName;

            if (ClsCountryData.GetCountryByID(ID, ref countryName)){

                return countryName;


            }
            else {


                return string.Empty;


            }
             
        }
    }
}
