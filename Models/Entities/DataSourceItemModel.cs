using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Collections.Generic;

namespace TsaEnergy.Models.Entities
{
    public class DataSourceItemModel : _Base.Entity
    {
        /// <summary>
        /// opcda fields
        /// </summary>
        [DisplayName("Prog Id")]
        [ScaffoldColumn(false)]
        public string ProgId { get; set; }

        [DisplayName("Nome do Item")]
        [ScaffoldColumn(false)]
        public string DataItemName { get; set; }

        [DisplayName("Nome do Grupo")]
        [ScaffoldColumn(false)]
        public string DataItemGroup { get; set; }

        [DisplayName("Fonte de Dados do Item")]
        [ScaffoldColumn(false)]
        public DataSourceModel DataSource { get; set; }

        [DisplayName("Valor da Conversão")]
        [ScaffoldColumn(false)]
        public string EngiUnit { get; set; }

        [DisplayName("Tipo da saída da Conversão")]
        [ScaffoldColumn(false)]
        public string ConversionType { get; set; }

        #region campos repetidos
        [DisplayName("Nome do Servidor")]
        public string opcDaName { get; set; }

        [DisplayName("Prog Id")]
        public string opcDaProgId { get; set; }

        [DisplayName("Item Id")]
        public string opcDaItemId { get; set; }

        [DisplayName("Tempo de Captação de Dados")]
        public int opcDaSampleThreshold { get; set; }

        [DisplayName("Valor mínimo de Variância")]
        public string opcDaSampleValueThreshold { get; set; }

        [DisplayName("Valor da Conversão")]
        [ScaffoldColumn(false)]
        public string opcDaConversionRate { get; set; }

        [DisplayName("Nome da Tabela no QuestDB")]
        public string qstTable { get; set; }
        /// <summary>
        /// Cip fields
        /// </summary>
        /// 
        [DisplayName("cipServerName")]
        public string cipServerName { get; set; }

        [DisplayName("cipItemTag")]
        public string cipItemTag { get; set; }

        [DisplayName("cipItemType")]
        public string cipItemType { get; set; }

        [DisplayName("cipItemDataItem")]
        public string cipItemDataItem { get; set; }

        [DisplayName("cipItemDimension")]
        public int cipItemDimension { get; set; }

        [DisplayName("Nome da tabelada para salvar os dados")]
        public string tableName { get; set; }

        [DisplayName("Trigger de mínimo de tempo decorrido desde o ultimo evento")]
        public int triggerTimeInMilliseconds { get; set; }

        [DisplayName("Trigger de porcentagem mínima de Variância")]
        public double triggerVarianceInPercentage { get; set; }

        [DisplayName("Valor da Conversão")]
        [ScaffoldColumn(false)]
        public string cipConversionRate { get; set; }

        [DisplayName("Online")]
        public bool isConnected { get; set; }

        [DisplayName("abClxTag")]
        public string abClxTag { get; set; }

        [DisplayName("AllenBradleyClx Item")]
        public string abClxServerName { get; set; }

        public bool abClxIsReadOnly { get; set; }

        public int abClxLength { get; set; }

        public string abClxDataItem { get; set; }

        [DisplayName("Valor da Conversão")]
        [ScaffoldColumn(false)]
        public string itemConversionRate { get; set; }

        [DisplayName("Unidade da Conversão")]
        [ScaffoldColumn(false)]
        public string AbclxEU { get; set; }

        [DisplayName("Tipo da saída da Conversão")]
        [ScaffoldColumn(false)]
        public string AbclxConversionType { get; set; }

        [DisplayName("DataItem")]
        public string modbusDataItem { get; set; }
        [DisplayName("UnitId")]
        public string modbusUnitId { get; set; }
        [DisplayName("Start Adress")]
        public string modbusStartAdress { get; set; }
        [DisplayName("Lenght")]
        public string modbusLength { get; set; }
        [DisplayName("Trigger In Milliseconds")]
        public string modbustriggerTimeInMilliseconds { get; set; }
        [DisplayName("Variance Trigger")]
        public string modbustriggerVarianceInPercentage { get; set; }
        [DisplayName("ConversionRate")]
        public string modbusitemConversionRate { get; set; }

        #endregion


        [ScaffoldColumn(false)]
        public List<DataSourceItemModel> listaItem { get; set; }
        //para ser utilizado na ddl do index e create
        [DisplayName("Lista de Fonte de Dados")]
        [ScaffoldColumn(false)]
        public List<DataSourceModel> LstDataSource { get; set; }
    }
}