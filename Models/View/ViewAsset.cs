using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TsaEnergy.Models.Entities;

namespace TsaEnergy.Models.View
{
    public class ViewAsset
    {
        public Asset Asset { get; set; }
        public string positionX { get; set; }
        public string positionY { get; set; }
        public int zoom { get; set; }
        public List<string> assettypes { get; set; }   
    }
}
