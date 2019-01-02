using System;
using System.Collections.Generic;

namespace ErdapfelDBWinForms.Models
{
    public class Sorte : BasicModel
    {
        public string Name { get; set; }
        public string Attribute { get; set; }
        public int Weight { get; set; }
        public int Size { get; set; }
        public Area Area { get; set; }

        public Sorte (System.Data.SqlClient.SqlDataReader i_rd, bool i_readDetails = false, int i_idx = 0)
        {
            Id = i_rd.GetInt32(i_idx++);
            Name = i_rd.GetString(i_idx++);
            if (i_readDetails)
            {
                Attribute = i_rd.GetString(i_idx++);
                Weight = i_rd.GetInt32(i_idx++);
                Size = i_rd.GetInt32(i_idx++);
            }
        }

        public override string ToString()
        {
            return Name;
        }

        public static string ToString(Sorte i_dote)
        {
            string retVal = "ID: " + i_dote.Id + Environment.NewLine;
            retVal += "Name: " + i_dote.Name + Environment.NewLine;
            retVal += "Attribute: " + i_dote.Attribute + Environment.NewLine;
            retVal += "Weight: " + i_dote.Weight + Environment.NewLine;
            retVal += "Size: " + i_dote.Size + Environment.NewLine;
            return retVal;
        }

        public static string ToString(List<Sorte> i_list)
        {
            string retVal = "";
            foreach (Sorte sort in i_list)
            {
                retVal += Sorte.ToString(sort) + Environment.NewLine;
            }
            return retVal;
        }
    }
}
