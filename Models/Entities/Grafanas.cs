using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace TsaEnergy.Models.Entities
{
    public class Grafanas : _Base.Entity
    {
        public int id { get; set; } //é atribuido automatico quando cria um painel

        [DisplayName("Identificação")]
        public string uid { get; set; }
        [DisplayName("Titulo do Dashboard")]
        public string title { get; set; }
        //public List<object> tags { get; set; } nao vai usar ainda

        [DisplayName("Estilo: dark/light")]
        public string style { get; set; }

        [DisplayName("Horario: utc/browser")]
        public string timezone { get; set; }
        [DisplayName("Editavél")]
        public bool editable { get; set; }
        
        public bool hideControls { get; set; }
        [DisplayName("Tooltip")]
        public int graphTooltip { get; set; }
        //public Time time { get; set; }
        //public Timepicker timepicker { get; set; }
        //public Templating templating { get; set; } não vai ser usado ainda
        //public Annotations annotations { get; set; }
        [DisplayName("Atualiza automaticamente")]
        public string refresh { get; set; }

        [DisplayName("Esquema de Versões")]
        public int schemaVersion { get; set; }

        [DisplayName("Versão Inicial")]
        public int version { get; set; }
        //public List<object> links { get; set; }

        [DisplayName("Equipamento")]
        public int? AssetId { get; set; }

        #region Collection
        public ICollection<PanelsGrafana> panels { get; set; }
        #endregion
    }

}
