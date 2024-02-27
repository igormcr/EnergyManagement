using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace TsaEnergy.Models.Entities
{
    public class SqlDataSource : _Base.Entity
    {
        [DisplayName("Nome do Data Source")]
        public string sqlDataSource { get; set; }
        [DisplayName("Endpoint")]
        public string sqlEndPoint { get; set; }
        [DisplayName("Usuario")]
        public string sqlUser { get; set; }
        [DisplayName("Senha")]
        public string sqlPw { get; set; }
        [DisplayName("Autentication")]
        public string sqlAutentication { get; set; }
        [DisplayName("SqlDataItem")]
        public string sqlDataItem { get; set; }
    }
}
