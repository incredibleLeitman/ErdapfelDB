using System;
using System.Collections.Generic;

namespace ErdapfelDBWinForms.Models
{
    public class Area : BasicModel
    {
        public string Region { get; set; }
        public string Country { get; set; }
        public string Affinity { get; set; }
        public List<Sorte> Sortes { get; set; }

        public Area(System.Data.SqlClient.SqlDataReader i_rd, bool i_readDetails = false, int i_idx = 0)
        {
            Id = i_rd.GetInt32(i_idx++);
            Region = i_rd.GetString(i_idx++);
            if (i_readDetails)
            {
                Country = i_rd.GetString(i_idx++);
                Affinity = i_rd.GetString(i_idx++);
            }

            Sortes = new List<Sorte>();
        }

        public override string ToString()
        {
            return Region;
        }

        public static string ToString(Area i_area)
        {
            string retVal = "ID: " + i_area.Id + Environment.NewLine;
            retVal += "Region: " + i_area.Region + Environment.NewLine;
            retVal += "Country: " + i_area.Country + Environment.NewLine;
            retVal += "Affinity: " + i_area.Affinity + Environment.NewLine;
            retVal += "Sortes:\r\n" + Sorte.ToString(i_area.Sortes) + Environment.NewLine;
            return retVal;
        }

        public static string ToString(List<Area> i_list)
        {
            string retVal = "";
            foreach (Area area in i_list)
            {
                retVal += Area.ToString(area) + Environment.NewLine;
            }
            return retVal;
        }
    }
}
