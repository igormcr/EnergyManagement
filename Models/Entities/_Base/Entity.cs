using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace TsaEnergy.Models.Entities._Base
{
    public class Entity
    {
        [Key]
        public int id { get; set; }

        [DisplayName("Criado por")]
        [ScaffoldColumn(false)]
        public string createdBy { get; set; }

        [DisplayName("Modificado por")]
        [ScaffoldColumn(false)]
        public string? modifiedBy { get; set; }

        [DisplayName("Data de Criação")]
        [ScaffoldColumn(false)]
        public DateTime createdDate { get; set; }

        [DisplayName("Data de modificação")]
        [ScaffoldColumn(false)]
        public DateTime? modifiedDate { get; set; }
    }
}
