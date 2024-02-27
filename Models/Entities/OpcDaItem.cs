using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace TsaEnergy.Models.Entities
{
    public class OpcDaItem : _Base.Entity
    {
        [DisplayName("Nome do Servidor")]
        public string opcDaName { get; set; }

        [DisplayName("Prog Id")]
        public string opcDaProgId { get; set; }

        [DisplayName("Item Id")]
        public string opcDaItemId { get; set; }

        [DisplayName("Nome da tabelada para salvar os dados")]
        public string tableName { get; set; }

        [DisplayName("Trigger de mínimo de tempo decorrido desde o ultimo evento")]
        public int triggerTimeInMilliseconds { get; set; }

        [DisplayName("Trigger de porcentagem mínima de Variância")]
        public double triggerVarianceInPercentage { get; set; }

        [DisplayName("Valor da Conversão")]
        [ScaffoldColumn(false)]
        public string opcDaConversionRate { get; set; }

        [DisplayName("Unidade da Conversão")]
        [ScaffoldColumn(false)]
        public string opcDaEU{ get; set; }

        [DisplayName("Tipo da saída da Conversão")]
        [ScaffoldColumn(false)]
        public string opcDaConversionType { get; set; }
    }
}