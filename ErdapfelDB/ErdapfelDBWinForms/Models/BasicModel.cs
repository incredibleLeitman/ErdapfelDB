using System;
using System.Collections.Generic;

namespace ErdapfelDBWinForms.Models
{
    public class BasicModel
    {
        public int Id { get; set; }

        public override string ToString()
        {
            return Id + " - " + GetType();
        }

        public static string ToString(List<BasicModel> i_list)
        {
            string retVal = "";
            foreach (BasicModel model in i_list)
            {
                retVal += model.ToString() + Environment.NewLine;
            }
            return retVal;
        }
    }
}
