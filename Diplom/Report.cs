using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diplom
{
    public partial class Report
    {
        public DateTime date_in;
        public DateTime date_out;
        public string type;

        public Report() 
        {
            type = "zero";
        }
    }
}
