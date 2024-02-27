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
        [DisplayName("AllenBradleyClx Nome")]
        public string allenBradleyClxName { get; set; }

        [DisplayName("AllenBradleyClx Item")]
        public string allenBradleyClxItem { get; set; }

        [DisplayName("AllenBradleyPlc5 Nome")]
        public string allenBradleyPlc5Name { get; set; }

        [DisplayName("AllenBradleyPlc5 Item")]
        public string allenBradleyPlc5Item { get; set; }

        [DisplayName("AllenBradleySlc Nome")]
        public string allenBradleySlcName { get; set; }

        [DisplayName("AllenBradleySlc Item")]
        public string allenBradleySlcItem { get; set; }

        [DisplayName("ModbusRegister")]
        public string modbusRegister { get; set; }

        [DisplayName("ModbusTcpSlave")]
        public string modbusTcpSlave { get; set; }

        [DisplayName("ModbusReadHoldingRegister")]
        public string modbusReadHoldingRegister { get; set; }

        [DisplayName("ModbusTcpMaster")]
        public string modbusTcpMaster { get; set; }

        [DisplayName("ModbusWriteHoldingRegister")]
        public string modbusWriteHoldingRegister { get; set; }

        [DisplayName("MQTTBroker")]
        public string mqttBroker { get; set; }

        [DisplayName("MQTTTConnection")]
        public string mqttConnection { get; set; }

        [DisplayName("MQTTPublisher")]
        public string mqttPublisher { get; set; }

        [DisplayName("MQTTSubscriber")]
        public string mqttSubscriber { get; set; }

        [DisplayName("Navtech Radar ")]
        public string navtechRadar { get; set; }

        [DisplayName("NavtechRadar 2D")]
        public string navtechRadar2D { get; set; }

        [DisplayName("Radar Configuration")]
        public string radarConfiguration { get; set; }

        [DisplayName("Oem6 GPS")]
        public string oem6Gps { get; set; }

        [DisplayName("Oem6 Simulator")]
        public string oem6Simulator { get; set; }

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

        [DisplayName("Nome do Cip")]
        public string cipName { get; set; }
        [DisplayName("Nome do Cip")]
        public string cipIpEndPoint { get; set; }
        [DisplayName("Nome do Cip")]
        public string cipEnableDataItem { get; set; }

        [DisplayName("cipItemTag")]
        public string cipItemTag { get; set; }

        [DisplayName("cipItemType")]
        public string cipItemType { get; set; }

        //[DisplayName("cipItemDataItem")]
        //public string cipItemDataItem { get; set; }

        [DisplayName("cipItemDimension")]
        public int cipItemDimension { get; set; }

        [DisplayName("SiemensDecodedBytes ")]
        public string siemensDecodedBytes { get; set; }

        [DisplayName("SiemensPlc")]
        public string siemensPlc { get; set; }

        [DisplayName("SiemensSingleVariable")]
        public string siemensSingleVariable { get; set; }

        [DisplayName("Laser Scanner PS250")]
        public string laserScanner { get; set; }

        [DisplayName("VMS Controller")]
        public string vmsController { get; set; }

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

        //[DisplayName("Name")]
        //public string Name { get; set; }
        [DisplayName("Address")]
        public string Address { get; set; }
        [DisplayName("Port")]
        public string Port { get; set; }

        public string abClxName { get; set; }
        public string abClxIpEndPoint { get; set; }
        public string abClxEnableDataItem { get; set; }
        public int abClxProcessorSlot { get; set; }
        public int readTimeMS { get; set; }
        public int reconnectionAttempts { get; set; }

        [NotMapped]
        public string QuerySysVar { get; set; }

        public List<string> QuestDBName;
        public List<string> QuestDBReturnValue;
        public List<string> QuestDBDatetime;

        [DisplayName("Source Name")]
        public string modbusName { get; set; }
        [DisplayName("Ip EndPoint")]
        public string modbusIpEndPoint { get; set; }
        [DisplayName("Port")]
        public string modbusPort { get; set; }
        [DisplayName("Scan Rate")]
        public string modbusScanRate { get; set; }
        [DisplayName("EnableDataItem")]
        public string modbusEnableDataItem { get; set; }
        [DisplayName("DriverConnectionDataItem")]
        public string modbusDriverConnectionDataItem { get; set; }
        #endregion

    }
}
