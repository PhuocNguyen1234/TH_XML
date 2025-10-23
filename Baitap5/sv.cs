using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baitap5
{
    public class sv
    {
        public string name { get; set; }
        public string group { get; set; }
        public string address { get; set; }

        public sv() { }

        public sv(string name, string group, string address)
        {
            this.name = name;
            this.group = group;
            this.address = address;
        }
    }
}
