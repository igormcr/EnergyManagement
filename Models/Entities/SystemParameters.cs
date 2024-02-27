using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using TsaEnergy.Models.Entities._Base;


namespace TsaEnergy.Models.Entities
{
    public class SystemParameters : _Base.Entity
    {
        [DisplayName("Nome")]
        [StringLength(70)]
        public string name { get; set; }

        [DisplayName("String do Parâmetro")]
        [StringLength(500)]
        public string data { get; set; }

        [DisplayName("Descrição")]
        [StringLength(500)]
        public string description { get; set; }        
    }
}
