using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace TsaEnergy.Models.Entities
{
    public class Dashboard: _Base.Entity
    {
        [DisplayName("Nome Do Dashboard")]
        public string name { get; set; }
       
        [DisplayName("Url/Uid Grafana")]
        public string grafanaCode { get; set; }

        [DisplayName("Nome do Ativo")]
        public string nameAsset { get; set; }

        public int? AssetId { get; set; }
    }
}
