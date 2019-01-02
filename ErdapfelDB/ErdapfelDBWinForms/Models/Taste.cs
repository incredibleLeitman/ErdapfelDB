using System;
using System.Collections.Generic;

namespace ErdapfelDBWinForms.Models
{
    public class Taste : BasicModel
    {
        public string Name { get; set; }
        public List<Sorte> Sortes { get; set; }

        public Taste(System.Data.SqlClient.SqlDataReader i_rd, bool i_readDetails = false, int i_idx = 0)
        {
            Id = i_rd.GetInt32(i_idx++);
            Name = i_rd.GetString(i_idx++);
            if (i_readDetails)
            {
            }

            Sortes = new List<Sorte>();
        }

        public override string ToString()
        {
            return Name;
        }

        public static string ToString(Taste i_taste)
        {
            string retVal = "ID: " + i_taste.Id + Environment.NewLine;
            retVal += "Name: " + i_taste.Name + Environment.NewLine;
            retVal += "Sortes:\r\n" + Sorte.ToString(i_taste.Sortes) + Environment.NewLine;
            return retVal;
        }

        public static string ToString(List<Taste> i_list)
        {
            string retVal = "";
            foreach (Taste taste in i_list)
            {
                retVal += Taste.ToString(taste) + Environment.NewLine;
            }
            return retVal;
        }
    }
}
