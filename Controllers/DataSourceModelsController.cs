using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using TsaEnergy.Data;
using TsaEnergy.Models.Entities;

namespace TsaEnergy.Controllers
{
    public class DataSourceModelsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DataSourceModelsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: DataSourceModels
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
            //return View(await _context.DatasourceModel.ToListAsync());
        }

        // GET: DataSourceModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dataSourceModel = await _context.DatasourceModel
                .FirstOrDefaultAsync(m => m.id == id);
            if (dataSourceModel == null)
            {
                return NotFound();
            }

            return View(dataSourceModel);
        }

        // GET: DataSourceModels/Create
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

        // POST: DataSourceModels/Create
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
                        opcDa.modifiedBy= "";                        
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
                    sqlDS.sqlDataSource = dataSourceModel.sqlDataSource;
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

            //return View(dataSourceModel);
        }

        // GET: DataSourceModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dataSourceModel = await _context.DatasourceModel.FindAsync(id);
            if (dataSourceModel == null)
            {
                return NotFound();
            }
            return View(dataSourceModel);
        }

        // POST: DataSourceModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("opcDaServer,opcDaTypeName,opcDaName,opcDaProgId,sqlDataSource,sqlEndPoint,sqlDataItem,sqlUser,sqlPw,sqlAutentication,questServerIp,questTableName,questDbUser,questDbPass,sqlServerIp,sqlTableName,sqlDbUser,sqlDbPass,VariableName,ExpressionString,TableName,name,ipEndpointName,commandInCSV,id")] DataSourceModel dataSourceModel)
        {
            if (id != dataSourceModel.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(dataSourceModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DataSourceModelExists(dataSourceModel.id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(dataSourceModel);
        }

        // GET: DataSourceModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dataSourceModel = await _context.DatasourceModel
                .FirstOrDefaultAsync(m => m.id == id);
            if (dataSourceModel == null)
            {
                return NotFound();
            }

            return View(dataSourceModel);
        }

        // POST: DataSourceModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dataSourceModel = await _context.DatasourceModel.FindAsync(id);
            if (dataSourceModel != null)
            {
                _context.DatasourceModel.Remove(dataSourceModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DataSourceModelExists(int id)
        {
            return _context.DatasourceModel.Any(e => e.id == id);
        }
        ///END DO DEFAULT CONTROLLER
        ///CUSTOM METHODS::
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
    }
}
