using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ErdapfelDBWinForms.Models
{
    class Sorte
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Attribute { get; set; }
        public int Weight { get; set; }
        public int Size { get; set; }
        public Area Area { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}
