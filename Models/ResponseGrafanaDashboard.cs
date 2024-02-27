using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TsaEnergy.Models
{
    public class ResponseGrafanaDashboard
    {
        public int id { get; set; }
        public string slug { get; set; } //titulo
        public string status { get; set; }
        public string uid { get; set; }
        public string url { get; set; }
        public int version { get; set; }
    }
}
