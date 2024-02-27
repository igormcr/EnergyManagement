using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using TsaEnergy.Data;
using TsaEnergy.Migrations;
using TsaEnergy.Models;
using TsaEnergy.Models.Entities;

namespace TsaEnergy.Controllers
{
    public class DataSourceModelController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DataSourceModelController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: DataSourceModel
        public async Task<IActionResult> Index()
        {
            DataSourceModel dataSourceModel = new DataSourceModel();
            dataSourceModel.listDataSource = new();
            var listOpcDa = await _context.OpcDa.ToListAsync();

            foreach (var itemOpcDa in listOpcDa)
            {
                DataSourceModel dataSourceItem = new DataSourceModel();
                dataSourceItem.id = itemOpcDa.id;
                dataSourceItem.opcDaServer = itemOpcDa.opcDaServer;
                dataSourceItem.opcDaTypeName = itemOpcDa.opcDaTypeName;
                dataSourceItem.opcDaProgId = itemOpcDa.opcDaProgId;
                dataSourceItem.opcDaName = itemOpcDa.opcDaName;
                dataSourceItem.dataType = "opcDa";
                dataSourceModel.listDataSource.Add(dataSourceItem);
            }
          
            string QuestDBBaseUrl = "http://localhost:9000";
            var QuestDBtablelist = _context.opcDaItem.Select(item => item.tableName).Distinct().ToList();
            foreach (var table in QuestDBtablelist)
            {

                var query = $"SELECT * FROM {table} ORDER BY datetime DESC LIMIT 50;";
                var url = $"{QuestDBBaseUrl}/exec?query={Uri.EscapeUriString(query)}";
                try
                {
                    using (var httpClient = new HttpClient())
                    {
                        var response = httpClient.GetAsync(url).Result;
                        //response.EnsureSuccessStatusCode();

                        var responseBody = response.Content.ReadAsStringAsync().Result;

                        var jsonObject = JObject.Parse(responseBody);
                        var jsonRecords = jsonObject["dataset"];

                        for (int i = 0; i < jsonRecords.Count(); i++)
                        {

                            var name = jsonRecords[i][1].ToString();
                            var value = jsonRecords[i][2].ToString();
                            var datetime = jsonRecords[i][0].ToString();

                            DataSourceModel dataSourceModelfor = new DataSourceModel();


                            dataSourceModelfor.QuestDBReturnValue = new List<string>();
                            dataSourceModelfor.QuestDBName = new List<string>();
                            dataSourceModelfor.QuestDBDatetime = new List<string>();

                            dataSourceModelfor.QuestDBReturnValue.Add(value);
                            //dataSourceModelfor.QuestDBReturnValue[i] = value;
                            dataSourceModelfor.QuestDBName.Add(name);
                            //dataSourceModelfor.QuestDBName[i] = name;
                            dataSourceModelfor.QuestDBDatetime.Add(datetime);
                            //dataSourceModelfor.QuestDBDatetime[i] = datetime;

                            dataSourceModel.listDataSource.Add(dataSourceModelfor);
                        }

                    }
                }
                catch (Exception ex)
                {
                    var name = "Erro com Banco de Dados QuestDB";
                    var value = "Erro com Banco de Dados QuestDB";
                    var datetime = "Erro com Banco de Dados QuestDB";

                    DataSourceModel dataSourceModelfor = new DataSourceModel();
                    dataSourceModelfor.QuestDBReturnValue = new List<string>();
                    dataSourceModelfor.QuestDBName = new List<string>();
                    dataSourceModelfor.QuestDBDatetime = new List<string>();

                    dataSourceModelfor.QuestDBReturnValue.Add(value);
                    //dataSourceModelfor.QuestDBReturnValue[i] = value;
                    dataSourceModelfor.QuestDBName.Add(name);
                    //dataSourceModelfor.QuestDBName[i] = name;
                    dataSourceModelfor.QuestDBDatetime.Add(datetime);
                    //dataSourceModelfor.QuestDBDatetime[i] = datetime;

                    dataSourceModel.listDataSource.Add(dataSourceModelfor);
                }
            }

            return View(dataSourceModel.listDataSource);
        }

        // GET: DataSourceModel/Details/5
        public async Task<IActionResult> Details(int id, string type)
        {
            DataSourceModel dataSourceModel = new DataSourceModel();

            switch (type)
            {
          
                case "opcDa":
                    var listOpcDa = await _context.OpcDa.FirstOrDefaultAsync(m => m.id == id);
                    dataSourceModel.id = id;
                    dataSourceModel.dataType = "OpcDa";
                    dataSourceModel.opcDaServer = listOpcDa.opcDaServer;
                    dataSourceModel.opcDaProgId = listOpcDa.opcDaProgId;
                    dataSourceModel.opcDaName = listOpcDa.opcDaName;

                    break;

                case "SQLDataSource":
                    var listSqlDataSource = await _context.SqlDataSource.FirstOrDefaultAsync(m => m.id == id);
                    dataSourceModel.id = id;
                    dataSourceModel.dataType = "OpcDa";
                    dataSourceModel.sqlDataSource = listSqlDataSource.sqlDataSource;
                    dataSourceModel.sqlEndPoint = listSqlDataSource.sqlEndPoint;
                    dataSourceModel.sqlAutentication = listSqlDataSource.sqlAutentication;
                    dataSourceModel.sqlUser = listSqlDataSource.sqlUser;
                    dataSourceModel.sqlPw = listSqlDataSource.sqlPw;

                    break;
            }
            return View(dataSourceModel);

        }

        public DataSourceModel RetriveValueFromQuest(DataSourceModel dataSourceModel)
        {
            string QuestDBBaseUrl = "http://localhost:9000";
            var QuestDBtablelist = _context.opcDaItem.Select(item => item.tableName).Distinct().ToList();
            foreach (var table in QuestDBtablelist)
            {

                var query = $"SELECT * FROM {table} ORDER BY datetime DESC LIMIT 50;";
                var url = $"{QuestDBBaseUrl}/exec?query={Uri.EscapeUriString(query)}";

                using (var httpClient = new HttpClient())
                {
                    var response = httpClient.GetAsync(url).Result;
                    //response.EnsureSuccessStatusCode();

                    var responseBody = response.Content.ReadAsStringAsync().Result;

                    var jsonObject = JObject.Parse(responseBody);
                    var jsonRecords = jsonObject["dataset"];

                    for (int i = 0; i < jsonRecords.Count(); i++)
                    {

                        var name = jsonRecords[i][1].ToString();
                        var value = jsonRecords[i][2].ToString();
                        var datetime = jsonRecords[i][0].ToString();

                        DataSourceModel dataSourceModelfor = new DataSourceModel();


                        dataSourceModelfor.QuestDBReturnValue = new List<string>();
                        dataSourceModelfor.QuestDBName = new List<string>();
                        dataSourceModelfor.QuestDBDatetime = new List<string>();

                        dataSourceModelfor.QuestDBReturnValue.Add(value);
                        //dataSourceModelfor.QuestDBReturnValue[i] = value;
                        dataSourceModelfor.QuestDBName.Add(name);
                        //dataSourceModelfor.QuestDBName[i] = name;
                        dataSourceModelfor.QuestDBDatetime.Add(datetime);
                        //dataSourceModelfor.QuestDBDatetime[i] = datetime;
                        dataSourceModel.listDataSource = new List<DataSourceModel>();
                        dataSourceModel.listDataSource.Add(dataSourceModelfor);
                    }

                }
            }
            return dataSourceModel;
        }

        // GET: DataSourceModel/Create
        public IActionResult Create()
        {
            var opcDaData = _context.OpcDa.ToList();
            var opcDaSelectList = opcDaData.Select(o => new SelectListItem
            {
                Value = o.id.ToString(),
                Text = o.opcDaServer.ToString(),
            });
            if (opcDaSelectList.Count() >= 1)
            {
                ViewData["OpcDaSelectList"] = opcDaSelectList;
            }
            var opcDaDataItem = _context.opcDaItem.ToList();
            var opcDaItemSelectList = opcDaDataItem.Select(o => new SelectListItem
            {
                Value = o.id.ToString(),
                Text = o.opcDaItemId
            });

            ViewData["OpcDaItemSelectList"] = opcDaItemSelectList;
            return View();
        }

        // POST: DataSourceModel/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("dataBaseType,dataSourceType,allenBradleyClxName,allenBradleyClxItem,allenBradleyPlc5Name,allenBradleyPlc5Item,allenBradleySlcName,allenBradleySlcItem,modbusRegister,modbusTcpSlave,modbusReadHoldingRegister,modbusTcpMaster,modbusWriteHoldingRegister,mqttBroker,mqttConnection,mqttPublisher,mqttSubscriber,navtechRadar,navtechRadar2D,radarConfiguration,oem6Gps,oem6Simulator,opcDaTypeName,opcDaProgId,opcDaName,opcDaServer,siemensDecodedBytes,siemensPlc,siemensSingleVariable,laserScanner,vmsController,questServerIp,questTableName,questDbUser,questDbPass,sqlServerIp,sqlTableName,sqlDbUser,sqlDbPass,VariableName,ExpressionString,TableName,id,cipName,cipIpEndPoint,cipEnableDataItem, sqlDataSource,sqlEndPoint, sqlUser, sqlPw, sqlAutentication,name,ipEndpointName,commandInCSV,Name,Address,Port,abClxName,abClxEnableDataItem,abClxIpEndPoint,abClxProcessorSlot,modbusName,modbusIpEndPoint,modbusScanRate,modbusEnableDataitem,modbusDriverConnection,modbusPort")] DataSourceModel dataSourceModel)
        {
            //if (ModelState.IsValid)
            //{
            // var opcDaData = _context.OpcDaItem.ToList();
            //var sysVarData = _context.SystemVariable.ToList();
            //var questdbTable = sysVarData.FirstOrDefault(o => o.TableName == dataSourceModel.TableName);
            //if (dataSourceModel.VariableName != "Selecione uma opção" && dataSourceModel.VariableName != null)
            //{
            //    Models.Entities.SystemVariable sysVar = new Models.Entities.SystemVariable();
            //    sysVar.VariableName = dataSourceModel.VariableName;
            //    sysVar.ExpressionString = dataSourceModel.ExpressionString;
            //    sysVar.TableName = dataSourceModel.TableName;
            //    sysVar.createdDate = DateTime.Now;
            //    sysVar.createdBy = User.Identity.Name;
            //    sysVar.TableName = dataSourceModel.TableName;
            //    dataSourceModel.dataType = "SystemVariable";
            //    _context.Add(sysVar);

            //    await _context.SaveChangesAsync();
            //    return RedirectToAction(nameof(Index));

            //}
            switch (dataSourceModel.dataSourceType)
            {
                case "opcDa":
                    if (dataSourceModel.opcDaServer != null || dataSourceModel.opcDaTypeName != null)
                    {
                        OpcDa opcDa = new OpcDa();
                        opcDa.opcDaServer = dataSourceModel.opcDaServer;
                        opcDa.opcDaTypeName = dataSourceModel.opcDaTypeName;
                        opcDa.opcDaProgId = dataSourceModel.opcDaProgId;
                        opcDa.opcDaName = dataSourceModel.opcDaName;
                        opcDa.createdDate = DateTime.Now;
                        opcDa.createdBy = User.Identity.Name;
                        dataSourceModel.dataType = "opcDa";
                        _context.Add(opcDa);
                    }
                    //if (dataSourceModel.opcDaProgId != null || dataSourceModel.opcDaName != null)
                    //{
                    //    OpcDaGroup opcDaGroup2 = new OpcDaGroup();
                    //    opcDaGroup2.opcDaProgId = dataSourceModel.opcDaProgId;
                    //    opcDaGroup2.opcDaName = dataSourceModel.opcDaName;
                    //    opcDaGroup2.createdDate = DateTime.Now;
                    //    opcDaGroup2.createdBy = User.Identity.Name;
                    //    dataSourceModel.dataType = "opcDaGroup";
                    //    _context.Add(opcDaGroup2);
                    //}
                    break;
                case "SQLDataSource":
                    Models.Entities.SqlDataSource sqlDS = new Models.Entities.SqlDataSource();
                    sqlDS.sqlDataSource= dataSourceModel.sqlDataSource;
                    sqlDS.sqlEndPoint = dataSourceModel.sqlEndPoint;
                    sqlDS.sqlPw = dataSourceModel.sqlPw;
                    sqlDS.sqlUser = dataSourceModel.sqlUser;
                    sqlDS.sqlAutentication = dataSourceModel.sqlAutentication;
                    sqlDS.createdDate = DateTime.Now;
                    sqlDS.createdBy = User.Identity.Name;
                    dataSourceModel.dataType = "SQLDataSource";
                    _context.Add(sqlDS);
                    break;
            }
            switch (dataSourceModel.dataBaseType)
            {
                //    case "QuestDb":
                //        QuestDb questDb = new QuestDb();
                //        questDb.questServerIp = dataSourceModel.questServerIp;
                //        questDb.questTableName = dataSourceModel.questTableName;
                //        questDb.questDbUser = dataSourceModel.questDbUser;
                //        questDb.questDbPass = dataSourceModel.questDbPass;
                //        questDb.createdDate = DateTime.Now;
                //        questDb.createdBy = User.Identity.Name;
                //        dataSourceModel.dataType = "QuestDb";
                //        _context.Add(questDb);
                //        break;
                //    case "SQLServer":
                //        SqlServer sqlServer = new SqlServer();
                //        sqlServer.sqlServerIp = dataSourceModel.sqlServerIp;
                //        sqlServer.sqlDbPass = dataSourceModel.sqlDbPass;
                //        sqlServer.sqlDbUser = dataSourceModel.sqlDbUser;
                //        sqlServer.sqlDbPass = dataSourceModel.sqlDbPass;
                //        sqlServer.createdDate = DateTime.Now;
                //        sqlServer.createdBy = User.Identity.Name;
                //        dataSourceModel.dataType = "SQLServer";
                //        _context.Add(sqlServer);
                //        break;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

            return View(dataSourceModel);
        }

        // GET: DataSourceModel/Edit/5
        public async Task<IActionResult> Edit(int id, string type)
        {
            DataSourceModel dataSourceModel = new DataSourceModel();
            switch (type)
            {
                //case "AllenBradleyClx":
                //    var listAbClx = await _context.AbClx.FirstOrDefaultAsync(m => m.id == id);
                //    dataSourceModel.id = id;
                //    dataSourceModel.dataType = "AllenBradleyClx";
                //    dataSourceModel.allenBradleyClxName = listAbClx.abClxName;
                //    dataSourceModel.allenBradleyClxItem = listAbClx.abClxEnableDataItem;
                //    break;

                //case "AllenBradleyPlc":
                //    var listAbPlc = await _context.AllenBradleyPlc5.FirstOrDefaultAsync(m => m.id == id);
                //    dataSourceModel.id = id;
                //    dataSourceModel.dataType = "AllenBradleyPlc";
                //    dataSourceModel.allenBradleyPlc5Name = listAbPlc.allenBradleyPlc5Name;
                //    dataSourceModel.allenBradleyPlc5Item = listAbPlc.allenBradleyPlc5Item;
                //    break;

                //case "AllenBradleySlc":
                //    var listAbSlc = await _context.AllenBradleySlc.FirstOrDefaultAsync(m => m.id == id);
                //    dataSourceModel.id = id;
                //    dataSourceModel.dataType = "AllenBradleySlc";
                //    dataSourceModel.allenBradleySlcName = listAbSlc.allenBradleySlcName;
                //    dataSourceModel.allenBradleySlcItem = listAbSlc.allenBradleySlcItem;
                //    break;

                //case "ModbusSlave":
                //    var listModbus = await _context.Modbus.FirstOrDefaultAsync(m => m.id == id);
                //    dataSourceModel.id = id;
                //    dataSourceModel.dataType = "ModbusSlave";
                //    dataSourceModel.modbusRegister = listModbus.modbusRegister;
                //    dataSourceModel.modbusTcpSlave = listModbus.modbusTcpSlave;
                //    break;

                //case "ModBus":
                //    var listModbusMaster = await _context.ModbusSource.FirstOrDefaultAsync(m => m.id == id);
                //    dataSourceModel.id = id;
                //    dataSourceModel.dataType = "ModbusMaster";
                //    dataSourceModel.modbusName = listModbusMaster.modbusName;
                //    dataSourceModel.modbusIpEndPoint = listModbusMaster.modbusIpEndPoint;
                //    dataSourceModel.modbusPort = listModbusMaster.modbusPort;
                //    dataSourceModel.modbusScanRate = listModbusMaster.modbusScanRate;
                //    dataSourceModel.modbusEnableDataItem = listModbusMaster.modbusEnableDataItem;
                //    dataSourceModel.modbusDriverConnectionDataItem = listModbusMaster.modbusDriverConnectionDataItem;
                //    break;

                //case "MQTT":
                //    var listMQTT = await _context.MQTT.FirstOrDefaultAsync(m => m.id == id);
                //    dataSourceModel.id = id;
                //    dataSourceModel.dataType = "MQTT";
                //    dataSourceModel.mqttBroker = listMQTT.mqttBroker;
                //    dataSourceModel.mqttConnection = listMQTT.mqttConnection;
                //    dataSourceModel.mqttPublisher = listMQTT.mqttPublisher;
                //    dataSourceModel.mqttSubscriber = listMQTT.mqttSubscriber;
                //    break;

                //case "Navtech":
                //    var listNavtech = await _context.Navtech.FirstOrDefaultAsync(m => m.id == id);
                //    dataSourceModel.id = id;
                //    dataSourceModel.dataType = "Navtech";
                //    dataSourceModel.navtechRadar = listNavtech.navtechRadar;
                //    dataSourceModel.navtechRadar2D = listNavtech.navtechRadar2D;
                //    dataSourceModel.radarConfiguration = listNavtech.radarConfiguration;
                //    break;
                //case "oem6":
                //    var listOem6 = await _context.Oem6.FirstOrDefaultAsync(m => m.id == id);
                //    dataSourceModel.id = id;
                //    dataSourceModel.dataType = "oem6";
                //    dataSourceModel.oem6Gps = listOem6.oem6Gps;
                //    dataSourceModel.oem6Simulator = listOem6.oem6Simulator;
                //    break;
                case "opcDa":
                    var listOpcDa = await _context.OpcDa.FirstOrDefaultAsync(m => m.id == id);
                    dataSourceModel.id = id;
                    dataSourceModel.dataType = "opcDa";
                    dataSourceModel.opcDaTypeName = listOpcDa.opcDaTypeName;
                    dataSourceModel.opcDaServer = listOpcDa.opcDaServer;
                    dataSourceModel.opcDaProgId = listOpcDa.opcDaProgId;
                    dataSourceModel.opcDaName = listOpcDa.opcDaName;
                    break;
                //case "SQLDataSource":
                //    var listSqlDS = await _context.SqlDataSource.FirstOrDefaultAsync(m => m.id == id);
                //    dataSourceModel.id = id;
                //    dataSourceModel.dataType = "SQLDataSource";
                //    dataSourceModel.sqlDataSource = listSqlDS.sqlDataSource;
                //    dataSourceModel.sqlEndPoint = listSqlDS.sqlEndPoint;
                //    dataSourceModel.sqlPw = listSqlDS.sqlPw;
                //    dataSourceModel.sqlUser = listSqlDS.sqlUser;
                //    dataSourceModel.sqlAutentication = listSqlDS.sqlAutentication;
                //    break;
                //case "QuestDb":
                //    var listQuestDb = await _context.QuestDb.FirstOrDefaultAsync(m => m.id == id);
                //    dataSourceModel.id = id;
                //    dataSourceModel.dataType = "QuestDb";
                //    dataSourceModel.questServerIp = listQuestDb.questServerIp;
                //    dataSourceModel.questTableName = listQuestDb.questTableName;
                //    dataSourceModel.questDbUser = listQuestDb.questDbUser;
                //    dataSourceModel.questDbPass = listQuestDb.questDbPass;
                //    break;
                //case "Siemens":
                //    var listSiemens = await _context.Siemens.FirstOrDefaultAsync(m => m.id == id);
                //    dataSourceModel.id = id;
                //    dataSourceModel.dataType = "Siemens";
                //    dataSourceModel.siemensDecodedBytes = listSiemens.siemensDecodedBytes;
                //    dataSourceModel.siemensPlc = listSiemens.siemensPlc;
                //    dataSourceModel.siemensSingleVariable = listSiemens.siemensSingleVariable;
                //    break;
                //case "SQLServer":
                //    var listSqlServer = await _context.SqlServer.FirstOrDefaultAsync(m => m.id == id);
                //    dataSourceModel.id = id;
                //    dataSourceModel.dataType = "SQLServer";
                //    dataSourceModel.sqlServerIp = listSqlServer.sqlServerIp;
                //    dataSourceModel.sqlTableName = listSqlServer.sqlTableName;
                //    dataSourceModel.sqlDbUser = listSqlServer.sqlDbUser;
                //    dataSourceModel.sqlDbPass = listSqlServer.sqlDbPass;
                //    break;
                //case "TripleIn":
                //    var listTripleIn = await _context.TripleIn.FirstOrDefaultAsync(m => m.id == id);
                //    dataSourceModel.id = id;
                //    dataSourceModel.dataType = "TripleIn";
                //    dataSourceModel.vmsController = listTripleIn.vmsController;
                //    dataSourceModel.laserScanner = listTripleIn.laserScanner;
                //    break;
                //case "SystemVariable":
                //    var listSysVariable = await _context.SystemVariable.FirstOrDefaultAsync(m => m.id == id);
                //    dataSourceModel.id = id;
                //    dataSourceModel.dataType = "SystemVariable";
                //    dataSourceModel.VariableName = listSysVariable.VariableName;
                //    dataSourceModel.ExpressionString = listSysVariable.ExpressionString;
                //    dataSourceModel.TableName = listSysVariable.TableName;
                //    break;
            }


            return View(dataSourceModel);
        }

        // POST: DataSourceModel/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("dataType,allenBradleyClxName,allenBradleyClxItem,allenBradleyPlc5Name,allenBradleyPlc5Item,allenBradleySlcName,allenBradleySlcItem,modbusRegister,modbusTcpSlave,modbusReadHoldingRegister,modbusTcpMaster,modbusWriteHoldingRegister,mqttBroker,mqttConnection,mqttPublisher,mqttSubscriber,navtechRadar,navtechRadar2D,radarConfiguration,oem6Gps,oem6Simulator,opcDaName,opcDaTypeName,opcDaProgId,opcDaServer,siemensDecodedBytes,siemensPlc,siemensSingleVariable,laserScanner,vmsController,questServerIp,questTableName,questDbUser,questDbPass,sqlServerIp,sqlTableName,sqlDbUser,sqlDbPass,VariableName,ExpressionString,TableName,sysTimeStamp,id, sqlDataSource,sqlEndPoint, sqlUser, sqlPw, sqlAutentication")] DataSourceModel dataSourceModel)
        {
            if (id != dataSourceModel.id)
            {
                return NotFound();
            }
            var type = dataSourceModel.dataType;
            if (ModelState.IsValid)
            {
                switch (type)
                {
                    case "opcDa":
                        OpcDa opcDa = new OpcDa();
                        opcDa.id = dataSourceModel.id;
                        opcDa.opcDaServer = dataSourceModel.opcDaServer;
                        opcDa.opcDaProgId = dataSourceModel.opcDaProgId;
                        opcDa.opcDaName = dataSourceModel.opcDaName;
                        opcDa.opcDaTypeName = dataSourceModel.opcDaTypeName;
                        opcDa.modifiedDate = DateTime.Now;
                        opcDa.modifiedBy = User.Identity.Name;
                        dataSourceModel.dataType = "opcDa";
                        _context.Update(opcDa);
                        await _context.SaveChangesAsync();
                        break;
                    case "SQLDataSource":
                        Models.Entities.SqlDataSource sqlDS = new Models.Entities.SqlDataSource();
                        sqlDS.id = dataSourceModel.id;
                        sqlDS.sqlDataSource = dataSourceModel.sqlDataSource;
                        sqlDS.sqlEndPoint = dataSourceModel.sqlEndPoint;
                        sqlDS.sqlPw = dataSourceModel.sqlPw;
                        sqlDS.sqlUser = dataSourceModel.sqlUser;
                        sqlDS.sqlAutentication = dataSourceModel.sqlAutentication;
                        sqlDS.modifiedDate = DateTime.Now;
                        sqlDS.modifiedBy = User.Identity.Name;
                        dataSourceModel.dataType = "SQLDataSource";
                        _context.Update(sqlDS);
                        await _context.SaveChangesAsync();
                        break;

                }
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));

            }
            return View(dataSourceModel);
        }

        // GET: DataSourceModel/Delete/5
        public async Task<IActionResult> Delete(int? id, string type)
        {
            DataSourceModel dataSourceModel = new DataSourceModel();
            switch (type)
            {
        
                case "opcDa":
                    var listOpcDa = await _context.OpcDa.FirstOrDefaultAsync(m => m.id == id);
                    dataSourceModel.dataType = "opcDa";
                    dataSourceModel.opcDaServer = listOpcDa.opcDaServer;
                    dataSourceModel.opcDaProgId = listOpcDa.opcDaProgId;
                    dataSourceModel.opcDaName = listOpcDa.opcDaName;
                    break;
                case "SQLDataSource":
                    var listSqlDS = await _context.SqlDataSource.FirstOrDefaultAsync(m => m.id == id);
                    dataSourceModel.dataType = "SQLDataSource";
                    dataSourceModel.sqlDataSource = listSqlDS.sqlDataSource;
                    dataSourceModel.sqlEndPoint = listSqlDS.sqlEndPoint;
                    dataSourceModel.sqlAutentication = listSqlDS.sqlAutentication;
                    dataSourceModel.sqlPw = listSqlDS.sqlPw;
                    dataSourceModel.sqlUser = listSqlDS.sqlUser;
                    break;            
            }
            return View(dataSourceModel);
        }

        // POST: DataSourceModel/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, [Bind("dataType")] DataSourceModel dataSourceModel)
        {
            switch (dataSourceModel.dataType)
            {
            
                case "opcDa":
                    var listopcDa = await _context.OpcDa.FirstOrDefaultAsync(m => m.id == id);
                    _context.OpcDa.Remove(listopcDa);
                    await _context.SaveChangesAsync();
                    break;
                case "SQLDataSource":
                    var listsqlDS = await _context.SqlDataSource.FirstOrDefaultAsync(m => m.id == id);
                    _context.SqlDataSource.Remove(listsqlDS);
                    await _context.SaveChangesAsync();
                    break;              
            }
            return RedirectToAction(nameof(Index));
        }

        private bool DataSourceModelExists(int id)
        {
            return true;
        }

        public async Task<MessageCallBack> UpdateSysValueAndTimestamp(string name)
        {
            // não é possível pegar está informação apartir do OpcDA , terá que criar uma nova coluna
            //var questdbtablefromDatasource = _context.OpcDa.AsNoTracking().FirstOrDefaultAsync(m => m.name == name);
            var QuestDBBaseUrl = "localhost:9000";
            var QuestDBTable = "";
            var query = $"SELECT TOP 1 price FROM {QuestDBTable} WHERE symb = '{name}' ORDER BY ts DESC";
            var url = $"{QuestDBBaseUrl}/exec?query={Uri.EscapeUriString(query)}";

            using (var httpClient = new HttpClient())
            {
                var response = httpClient.GetAsync(url).Result;
                response.EnsureSuccessStatusCode();

                var responseBody = response.Content.ReadAsStringAsync().Result;

                var jsonObject = JObject.Parse(responseBody);
                var jsonRecords = jsonObject["dataset"];

                if (jsonRecords.Count() > 0)
                {
                    // Obtém a operação do registro mais recente
                    var operation = jsonRecords[0][0].ToString();
                }
            }

            //var listSysVariable = await _context.SystemVariable.AsNoTracking().FirstOrDefaultAsync(m => m.id == id);
            MessageCallBack retorno = new MessageCallBack();
            //retorno.data = listSysVariable.ExpressionString.ToString() + "," + listSysVariable.sysTimeStamp.ToString();                    
            retorno.success = true;
            return retorno;
        }
    }
}
