using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace TsaEnergy.Models.Entities
{
    public class DataSourceModel : _Base.Entity
    {
        [DisplayName("Nome da Fonte de Dados")]
        [ScaffoldColumn(false)]
        public string dataSourceName { get; set; }

        [DisplayName("Tipo do Banco de Dados")]
        [ScaffoldColumn(false)]
        public string dataBaseType { get; set; }

        [DisplayName("Tipo de Dado")]
        [ScaffoldColumn(false)]
        public string dataSourceType { get; set; }

        [DisplayName("Descrição")]
        [ScaffoldColumn(false)]
        public string dataSourceDescription { get; set; }

        [ScaffoldColumn(false)]
        public string dataType { get; set; }

        [ScaffoldColumn(false)]
        public List<DataSourceModel> listDataSource { get; set; }

        #region campos repetidos
     
        [DisplayName("Ip do Servidor")]
        public string opcDaServer { get; set; }

        [DisplayName("Nome do Servidor")]
        public string opcDaTypeName { get; set; }

        [DisplayName("Nome do Grupo")]
        public string opcDaName { get; set; }

        [DisplayName("Prog Id")]
        public string opcDaProgId { get; set; }
    

        
        #endregion

    }
}
