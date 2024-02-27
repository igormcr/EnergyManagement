using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace TsaEnergy.Models.Entities
{
    public class PanelsGrafana : _Base.Entity
    {
        [DisplayName("Tipo")]
        public string type { get; set; }

        [DisplayName("Titulo do Grafico")]
        public string title { get; set; }
        [NotMapped]
        public string aggregation { get; set; }
        [NotMapped]
        public string aggregationvar { get; set; }
        [NotMapped]
        public string groupby { get; set; }
        [NotMapped]
        public string groupbyvar { get; set; }
        [NotMapped]
        public string orderby { get; set; }
        [NotMapped]
        public string orderbyvar { get; set; }
        [NotMapped]
        public string limit { get; set; }
        [NotMapped]
        public string variable { get; set; }
        [NotMapped]
        public string ordenation { get; set; }

        public string uid{ get; set; }

        [DisplayName("Margem")]
        public GridPos gridPos { get; set; }

        public string mode { get; set; }
        public string content { get; set; } // title
        [DisplayName("Editavél")]
        public bool editable { get; set; }
        [DisplayName("DataSource")]
        public string datasource { get; set; }

        [DisplayName("Anotações")]
        public bool annotate { get; set; }

        [DisplayName("Nome do Equipamento")]
        public string dashboard { get; set; }

        [DisplayName("Nome da Tabela")]
        public string table { get; set; }


        [DisplayName("Quantidade de elementos para exibir")]
        public int amount { get; set; }

        [DisplayName("Coluna em X")]
        public string columnsX { get; set; }

        [DisplayName("Coluna em Y")]
        public string columnsY { get; set; }

        public int? GrafanaId { get; set; }
        public Grafanas grafana { get; set; }
    }
    [Owned]
    public class GridPos
    {
        [Description("Posição horizontal do Painel 1-24")]
        public int x { get; set; } //The x position, in same unit as w
        [Description("Posição Vertical do Painel 1-24")]
        public int y { get; set; } //The y position, in same unit as h
        [Description("Coluna do painel 1-24")]
        public int w { get; set; } //1-24 (the width of the dashboard is divided into 24 columns)
        [Description("Altura da grade")]
        public int h { get; set; } //In grid height units, each represents 30 pixels
    }
}
