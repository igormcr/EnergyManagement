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
        [DisplayName("Nome do Data Source")]
        public string sqlDataSource { get; set; }
        [DisplayName("Endpoint")]
        public string sqlEndPoint { get; set; }
        [DisplayName("Data Item")]
        public string sqlDataItem { get; set; }
        [DisplayName("Usuario")]
        public string sqlUser { get; set; }
        [DisplayName("Senha")]
        public string sqlPw { get; set; }
        [DisplayName("Autentication")]
        public string sqlAutentication { get; set; }    

        [DisplayName("Server Ip")]
        public string questServerIp { get; set; }

        [DisplayName("Nome da Tabela")]
        public string questTableName { get; set; }

        [DisplayName("Usuário")]
        public string questDbUser { get; set; }

        [DisplayName("Senha")]
        public string questDbPass { get; set; }

        [DisplayName("Server Ip")]
        public string sqlServerIp { get; set; }

        [DisplayName("Nome da Tabela")]
        public string sqlTableName { get; set; }

        [DisplayName("Usuário")]
        public string sqlDbUser { get; set; }

        [DisplayName("Senha")]
        public string sqlDbPass { get; set; }
        [DisplayName("Nome da Variável (SysVar)")]
        public string VariableName { get; set; }

        [DisplayName("Expressao SysVar")]
        public string ExpressionString { get; set; }

        [DisplayName("Tabela SysVar")]
        public string TableName { get; set; }

        public string name { get; set; }

        public string ipEndpointName { get; set; }

        public string commandInCSV { get; set; }


        [NotMapped]
        public string QuerySysVar { get; set; }

        public List<string> QuestDBName;
        public List<string> QuestDBReturnValue;
        public List<string> QuestDBDatetime;
        #endregion

    }
}
