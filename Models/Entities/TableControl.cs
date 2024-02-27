using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace TsaEnergy.Models.Entities
{
    public class TableControl : _Base.Entity
    {
        [DisplayName("Nome da Tabela")]
        public string NameTable { get; set; }

        [DisplayName("Nome da Coluna X")]
        public string NameColumnsX { get; set; }

        [DisplayName("Nome da Coluna Y")]
        public string NameColumnsY { get; set; }

        [DisplayName("Tipo de Gráfico")]
        public string typeGraph { get; set; }

        [DisplayName("TagName da Tabela")]
        public string tagName { get; set; }

        //public int type { get; set; } // 1 - coluna /2 - tabela
    }
}
