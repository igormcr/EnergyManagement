using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace TsaEnergy.Models.Entities
{
    public class OpcDa : _Base.Entity
    {
        [DisplayName("Nome do OpcDa")]
        public string opcDaName { get; set; }

        [DisplayName("OpcDa Server Ip")]
        public string opcDaServer { get; set; }

        [DisplayName("OpcDa Prog Id")]
        public string opcDaProgId { get; set; }

        [DisplayName("Opc Da Typename")]
        public string opcDaTypeName { get; set; }       

    }
}
