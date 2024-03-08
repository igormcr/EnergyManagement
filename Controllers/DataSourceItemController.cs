using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using DevExpress.Data.Browsing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using TsaEnergy.Data;
using TsaEnergy.Migrations;
using TsaEnergy.Models;
using TsaEnergy.Models.Entities;
using TsaEnergy.Data;
using TsaEnergy.Models.Entities;

namespace TsaEnergy.Controllers
{
    public class DataSourceItemController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DataSourceItemController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: DataSourceItem
        public async Task<IActionResult> Index()
        {
            DataSourceItemModel dataSourceItemModel = new DataSourceItemModel();
            dataSourceItemModel.listaItem = new();
            dataSourceItemModel.LstDataSource = new List<DataSourceModel>();
            var listaSqlDataSource = _context.SqlDataSource.AsNoTracking().ToList();
            ViewBag.ListaSqlDataSource = listaSqlDataSource;



            //var listcipitem = await _context.CipItem.ToListAsync();
            //List<CipItem> listcip = new List<CipItem>();
            //listcipitem = _context.CipItem.Take(10).ToList();

            //var listCip = await _context.CipItem.AsNoTracking().ToListAsync();
            //var listAbclx = await _context.AbClxItem.AsNoTracking().ToListAsync();
            var listOpcDa = await _context.opcDaItem.ToListAsync();
            //var listModbus = await _context.ModbusItem.ToListAsync();
            List<OpcDa> list = new List<OpcDa>();
            list = _context.OpcDa.Take(10).ToList();

            for (int i = 0; i < list.Count; i++)
            {
                //aqui monta a lista dos servidores
                DataSourceModel dsm = new DataSourceModel();
                dsm.id = list[i].id;
                dsm.opcDaName = list[i].opcDaName;
                dsm.opcDaProgId = list[i].opcDaProgId;
                dsm.opcDaServer = list[i].opcDaServer;
                dataSourceItemModel.DataSource = dsm;
                dataSourceItemModel.DataItemGroup = list[i].opcDaName;
                dataSourceItemModel.LstDataSource.Add(dsm);
                _context.DataSourceItemModel.Add(dataSourceItemModel);
            }
            foreach (var item in listOpcDa)
            {
                //aqui monta o item de cada servidor
                DataSourceItemModel itemModel = new DataSourceItemModel();
                itemModel.id = item.id;
                itemModel.opcDaProgId = item.opcDaProgId;
                itemModel.opcDaName = item.opcDaName;
                itemModel.opcDaItemId = item.opcDaItemId;
                itemModel.opcDaSampleThreshold = item.triggerTimeInMilliseconds;
                itemModel.opcDaSampleValueThreshold = item.triggerVarianceInPercentage.ToString();
                itemModel.qstTable = item.tableName;
                itemModel.opcDaConversionRate= item.opcDaConversionRate;

                bool isConnected = await CheckItemStatusAsync(item.tableName, itemModel.opcDaItemId);
                itemModel.isConnected = isConnected;                
                dataSourceItemModel.listaItem.Add(itemModel);
            }
            //foreach (var itemCip in listCip)
            //{
            //    DataSourceItemModel itemModel = new DataSourceItemModel();
            //    itemModel.id = itemCip.id;
            //    itemModel.cipItemDataItem = itemCip.cipItemDataItem;
            //    itemModel.cipItemDimension = itemCip.cipItemDimension;
            //    itemModel.cipServerName = itemCip.cipServerName;
            //    itemModel.cipItemTag = itemCip.cipItemTag;
            //    itemModel.cipItemType = itemCip.cipItemType;
            //    itemModel.triggerTimeInMilliseconds = itemCip.triggerTimeInMilliseconds;
            //    itemModel.triggerVarianceInPercentage = itemCip.triggerVarianceInPercentage;
            //    itemModel.tableName = itemCip.tableName;
            //    itemModel.cipConversionRate = itemCip.cipConversionRate;

            //    bool isConnected = await CheckItemStatusAsync(itemModel.qstTable, itemModel.cipItemDataItem);
            //    itemModel.isConnected = isConnected;
            //    dataSourceItemModel.listaItem.Add(itemModel);
            //}            
            //foreach (var itemModbus in listModbus)
            //{
            //    DataSourceItemModel itemModel = new DataSourceItemModel();
            //    itemModel.id = itemModbus.id;
            //    itemModel.modbusDataItem = itemModbus.modbusDataItem;
            //    itemModel.modbusStartAdress = itemModbus.modbusStartAdress;
            //    itemModel.modbusUnitId = itemModbus.modbusUnitId;
            //    itemModel.modbusLength = itemModbus.modbusLength;
            //    itemModel.modbusitemConversionRate = itemModbus.modbusitemConversionRate;
            //    //itemModel.triggerTimeInMilliseconds = itemModbus.modbustriggerTimeInMilliseconds;
            //    //itemModel.triggerVarianceInPercentage = itemModbus.modbustriggerVarianceInPercentage;

            //    bool isConnected = await CheckItemStatusAsync(itemModel.qstTable, itemModel.cipItemDataItem);
            //    itemModel.isConnected = isConnected;
            //    dataSourceItemModel.listaItem.Add(itemModel);
            //}
            //foreach (var itemAbclx in listAbclx)
            //{
            //    DataSourceItemModel itemModel = new DataSourceItemModel();
            //    itemModel.id = itemAbclx.id;
            //    itemModel.abClxServerName = itemAbclx.abClxServerName;
            //    itemModel.abClxTag = itemAbclx.abClxTag;
            //    itemModel.abClxLength = itemAbclx.abClxLength;
            //    itemModel.abClxIsReadOnly = itemAbclx.abClxIsReadOnly;
            //    itemModel.abClxDataItem = itemAbclx.abClxDataItem;
            //    itemModel.AbclxEU = itemAbclx.AbclxEU;
            //    itemModel.AbclxConversionType = itemAbclx.AbclxConversionType;
            //    itemModel.triggerTimeInMilliseconds = itemAbclx.triggerTimeInMilliseconds;
            //    itemModel.triggerVarianceInPercentage = itemAbclx.triggerVarianceInPercentage;
            //    itemModel.tableName = itemAbclx.tableName;
            //    itemModel.itemConversionRate = itemAbclx.itemConversionRate;

            //    bool isConnected = await CheckItemStatusAsync(itemModel.qstTable, itemModel.cipItemDataItem);
            //    itemModel.isConnected = isConnected;
            //    dataSourceItemModel.listaItem.Add(itemModel);
            //}
            return View(dataSourceItemModel.listaItem);
        }

        private static readonly HttpClient _httpClient = new HttpClient();
        private static readonly string QuestDBBaseUrl = "http://localhost:9000";
        private async Task<bool> CheckItemStatusAsync(string tableName, string itemName)
        {
            try
            {
                var QuestDBTable = tableName + "Status";
                itemName = itemName.Replace(".", "").Replace(" ", "");
                var WhereName = itemName + "Status";

                var query = $"SELECT Value FROM {QuestDBTable} WHERE Name = '{WhereName}' ORDER BY datetime DESC LIMIT 1;";
                var url = $"{QuestDBBaseUrl}/exec?query={Uri.EscapeDataString(query)}";

                var response = await _httpClient.GetAsync(url).ConfigureAwait(false);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                    try
                    {
                        JObject jsonObject = JObject.Parse(responseBody);
                        JArray dataset = (JArray)jsonObject["dataset"];
                        JArray jsonArray = JArray.Parse(dataset.Last().ToString());
                        string fieldValue = jsonArray[0].Value<string>(); // Assuming the field index is 0
                        if (fieldValue == "1") { return true; }
                        else { return false; }
                    }
                    catch (Exception ex)
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {

                return false;
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetSqlTables(string nomeBanco)
        {
            var sqlDsName = await _context.SqlDataSource.FirstOrDefaultAsync(m => m.sqlEndPoint == nomeBanco);

            if (sqlDsName == null)
            {
                return NotFound(); // Ou outra resposta adequada caso o nome do servidor não seja encontrado.
            }

            var connectionString = $"Data Source={sqlDsName.sqlEndPoint};Initial Catalog={nomeBanco};User ID={sqlDsName.sqlUser};Password={sqlDsName.sqlPw};";

            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            using (var dbContext = new ApplicationDbContext(optionsBuilder.Options))
            {
                var tableNames = dbContext.Model.GetEntityTypes()
                                    .Where(t => t.GetTableName() != null)
                                    .Select(t => t.GetTableName())
                                    .ToList();

                return Json(tableNames);
            }
        }


        // GET: DataSourceItem/Details/5
        public async Task<IActionResult> Details(int id)
        {
            //DataSourceItemModel dataSourceItemModel = new DataSourceItemModel();
            //var listOpcDa = await _context.opcDaItem.FirstOrDefaultAsync(m => m.id == id);
            //dataSourceItemModel.id = listOpcDa.id;
            //dataSourceItemModel.opcDaName = listOpcDa.opcDaName;
            //dataSourceItemModel.opcDaProgId = listOpcDa.opcDaProgId;
            //dataSourceItemModel.opcDaItemId = listOpcDa.opcDaItemId;
            //dataSourceItemModel.opcDaSampleThreshold = listOpcDa.triggerTimeInMilliseconds;
            //dataSourceItemModel.opcDaSampleValueThreshold =  listOpcDa.triggerVarianceInPercentage.ToString();
            //dataSourceItemModel.qstTable = listOpcDa.tableName;
            //return View(dataSourceItemModel);
            return null;
        }

        // GET: DataSourceItem/Create
        public IActionResult Create()
        {

            //ViewBag.AlertMessage = "Crie uma fonte de dados para adicionar uma váriavel.";
            DataSourceItemModel dataSourceItemModel = new DataSourceItemModel();
            dataSourceItemModel.LstDataSource = new List<DataSourceModel>();

                List<OpcDa> listOpcDa = new List<OpcDa>();
            listOpcDa = _context.OpcDa.Take(10).ToList();

                for (int i = 0; i < listOpcDa.Count; i++)
                {
                    DataSourceModel dsm = new DataSourceModel();
                    dsm.opcDaName = listOpcDa[i].opcDaName;
                    dsm.opcDaProgId = listOpcDa[i].opcDaProgId;
                    dataSourceItemModel.qstTable = listOpcDa.FirstOrDefault(o => o.opcDaProgId == listOpcDa[i].opcDaProgId).opcDaTypeName;
                    dataSourceItemModel.LstDataSource.Add(dsm);
                }
            //List<Cip> listCip = new List<Cip>();
            //listCip = _context.Cip.Take(10).ToList();

            //for (int i = 0; i < listCip.Count; i++)
            //{
            //    DataSourceModel dsm = new DataSourceModel();
            //    dsm.cipName = listCip[i].cipName;
            //    dsm.cipIpEndPoint = listCip[i].cipIpEndPoint;
            //    //dataSourceItemModel.qstTable = listCip.FirstOrDefault(o => o.cipIpEndPoint == listCip[i].cipIpEndPoint).cipName;
            //    dataSourceItemModel.LstDataSource.Add(dsm);
            //}
            //List<AbClx> listAbclx = new List<AbClx>();
            //listAbclx = _context.AbClx.Take(10).ToList();

            //for (int i = 0; i < listAbclx.Count; i++)
            //{
            //    DataSourceModel dsm = new DataSourceModel();
            //    dsm.abClxName = listAbclx[i].abClxName;
            //    dsm.abClxIpEndPoint = listAbclx[i].abClxIpEndPoint;
            //    dataSourceItemModel.LstDataSource.Add(dsm);
            //}
            //List<ModbusSource> listModbus = new List<ModbusSource>();
            //listModbus = _context.ModbusSource.Take(10).ToList();

            //for (int i = 0; i < listModbus.Count; i++)
            //{
            //    DataSourceModel dsm = new DataSourceModel();
            //    dsm.modbusName = listModbus[i].modbusName;
            //    dsm.modbusIpEndPoint = listModbus[i].modbusIpEndPoint;
            //    dataSourceItemModel.LstDataSource.Add(dsm);
            //}

            return View(dataSourceItemModel);
        }

        // POST: DataSourceItem/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int id, [Bind("id,ProgId,DataItemName,DataItemGroup,opcDaName,opcDaProgId,opcDaItemId,opcDaSampleThreshold,LstDataSource,qstTable,opcDaSampleValueThreshold,triggerTimeInMilliseconds,triggerVarianceInPercentage,tableName,cipItemTag,cipItemType,cipItemDataItem,cipItemDimension,cipServerName,ConversionRate,cipConversionRate,opcDaConversionRate,EngiUnit,cipEU,opcDaEU,ConversionType,cipConversionType,opcDaConversionType,allenBradleyClxItem,allenBradleyClxName,abClxDataItem,abClxServerName,itemConversionRate,abClxTag,abClxIsReadOnly,abClxLength,AbclxEU,modbusDataItem,modbusUnitId,modbusLength")] DataSourceItemModel dataSourceItemModel)
        {
            DataSourceAndItem DSAI = new DataSourceAndItem();   
            if (!string.IsNullOrEmpty(dataSourceItemModel.cipItemDataItem))
            {
                //try
                //{
                //    CipItem cipItem = new CipItem();
                //    dataSourceItemModel.createdDate = DateTime.Now;
                //    dataSourceItemModel.DataItemGroup = dataSourceItemModel.LstDataSource.FirstOrDefault().cipName;
                //    dataSourceItemModel.ProgId = dataSourceItemModel.LstDataSource.FirstOrDefault().cipIpEndPoint;                    
                //    dataSourceItemModel.createdBy = this.User.FindFirstValue(ClaimTypes.Name);

                //    cipItem.cipServerName = dataSourceItemModel.DataItemGroup;
                //    //cipItem.cipServerName = dataSourceItemModel.cipServerName;// a view pega do DataItemGroup
                //    cipItem.cipItemType = dataSourceItemModel.cipItemType;
                //    cipItem.tableName = dataSourceItemModel.tableName;
                //    cipItem.cipItemDataItem = dataSourceItemModel.cipItemDataItem;
                //    cipItem.cipItemDimension = dataSourceItemModel.cipItemDimension;
                //    cipItem.cipItemTag = dataSourceItemModel.cipItemTag;
                //    cipItem.triggerTimeInMilliseconds = dataSourceItemModel.triggerTimeInMilliseconds;
                //    cipItem.cipConversionRate = dataSourceItemModel.cipConversionRate;
                //    cipItem.cipEU = dataSourceItemModel.EngiUnit;
                //    cipItem.cipConversionType = dataSourceItemModel.ConversionType;
                //    //cipItem.triggerVarianceInPercentage = dataSourceItemModel.triggerVarianceInPercentage;
                //    DSAI.DataSource = dataSourceItemModel.LstDataSource.FirstOrDefault().cipName;
                //    DSAI.DataItem = dataSourceItemModel.cipItemDataItem;
                //    DSAI.Type = "Cip";

                //    try
                //    {
                //        cipItem.triggerVarianceInPercentage = double.Parse(dataSourceItemModel.triggerVarianceInPercentage.ToString().Replace(",", "."), System.Globalization.CultureInfo.InvariantCulture);
                //    }
                //    catch (Exception ex)
                //    {
                //        Console.WriteLine(ex.ToString());
                //    }
                    
                //    //cipItem.triggerVarianceInPercentage = double.Parse(dataSourceItemModel.triggerVarianceInPercentage.ToString().Replace(",", "."));
                //    if (ModelState.IsValid)
                //    {
                //        _context.Add(cipItem);
                //        _context.Add(DSAI);
                //        await _context.SaveChangesAsync();
                //        return RedirectToAction(nameof(Index));
                //    }
                //}
                //catch (Exception ex) { }

            }
                if (!string.IsNullOrEmpty(dataSourceItemModel.opcDaItemId))
                {
                bool progIdExists = await _context.opcDaItem.AnyAsync(item => item.opcDaItemId == dataSourceItemModel.opcDaItemId);

                if (!progIdExists)
                {
                    try
                    {
                        OpcDaItem opcItem = new OpcDaItem();
                        dataSourceItemModel.createdDate = DateTime.Now;
                        dataSourceItemModel.DataItemGroup = dataSourceItemModel.LstDataSource.FirstOrDefault().opcDaName;
                        dataSourceItemModel.ProgId = dataSourceItemModel.LstDataSource.FirstOrDefault().opcDaProgId;
                        opcItem.tableName = dataSourceItemModel.qstTable;
                        dataSourceItemModel.createdBy = this.User.FindFirstValue(ClaimTypes.Name);
                        opcItem.createdBy = this.User.FindFirstValue(ClaimTypes.Name);
                        opcItem.modifiedBy = this.User.FindFirstValue(ClaimTypes.Name);
                        opcItem.opcDaName = dataSourceItemModel.DataItemGroup;
                        opcItem.opcDaProgId = dataSourceItemModel.ProgId;
                        opcItem.opcDaItemId = dataSourceItemModel.opcDaItemId;
                        opcItem.triggerTimeInMilliseconds = dataSourceItemModel.opcDaSampleThreshold;
                        opcItem.opcDaConversionRate = dataSourceItemModel.opcDaConversionRate;
                        opcItem.opcDaEU = dataSourceItemModel.EngiUnit;
                        opcItem.opcDaConversionType = dataSourceItemModel.ConversionType;
                        DSAI.DataSource = dataSourceItemModel.LstDataSource.FirstOrDefault().opcDaName;
                        DSAI.DataItem = dataSourceItemModel.opcDaItemId;
                        DSAI.createdBy = this.User.FindFirstValue(ClaimTypes.Name);
                        DSAI.modifiedBy = this.User.FindFirstValue(ClaimTypes.Name);
                        DSAI.Type = "OpcDa";
                        try { 
                            opcItem.triggerVarianceInPercentage = double.Parse(dataSourceItemModel.opcDaSampleValueThreshold.ToString().Replace(",", "."), System.Globalization.CultureInfo.InvariantCulture); 
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.ToString());
                        }
                        //if (ModelState.IsValid)
                        //{
                            _context.Add(opcItem);
                            _context.Add(DSAI);
                            await _context.SaveChangesAsync();
                            return RedirectToAction(nameof(Index));
                        //}
                    }
                    catch(Exception ex) {  }
                }
                else { TempData["message"] = "Erro, ItemId já existe."; }
            }
            //else { TempData["message"] = "Erro, ItemId precisa de um valor."; }   
                ///ABCLX Logic
            //if (!string.IsNullOrEmpty(dataSourceItemModel.abClxTag))
            //    {
            //    bool IdExists = await _context.AbClxItem.AnyAsync(item => item.id == dataSourceItemModel.id);

            //    if (!IdExists)
            //    {
            //        try
            //        {
            //            //AbClxItem abclx = new AbClxItem();
            //            //dataSourceItemModel.createdDate = DateTime.Now;
            //            //dataSourceItemModel.DataItemGroup = dataSourceItemModel.LstDataSource.FirstOrDefault().abClxName;
            //            //dataSourceItemModel.ProgId = dataSourceItemModel.LstDataSource.FirstOrDefault().abClxIpEndPoint;
            //            //dataSourceItemModel.createdBy = this.User.FindFirstValue(ClaimTypes.Name);
            //            //abclx.abClxServerName = dataSourceItemModel.abClxServerName;
            //            ////abClxDataItem requested to be same value
            //            //abclx.abClxDataItem = dataSourceItemModel.abClxTag;
            //            //abclx.abClxTag = dataSourceItemModel.abClxTag;
            //            //abclx.tableName = dataSourceItemModel.LstDataSource.FirstOrDefault().abClxName;
            //            //abclx.triggerTimeInMilliseconds = dataSourceItemModel.triggerTimeInMilliseconds;
            //            //abclx.itemConversionRate = dataSourceItemModel.itemConversionRate;
            //            //abclx.abClxIsReadOnly = dataSourceItemModel.abClxIsReadOnly;
            //            //abclx.abClxLength = dataSourceItemModel.abClxLength;
            //            //abclx.AbclxEU = dataSourceItemModel.EngiUnit;
            //            //abclx.AbclxConversionType = dataSourceItemModel.ConversionType;
            //            //DSAI.DataSource = dataSourceItemModel.LstDataSource.FirstOrDefault().abClxName;
            //            //DSAI.DataItem = dataSourceItemModel.abClxServerName;
            //            //DSAI.Type = "Abclx";
            //            try { 
            //                //abclx.triggerVarianceInPercentage = double.Parse(dataSourceItemModel.triggerVarianceInPercentage.ToString().Replace(",", "."), System.Globalization.CultureInfo.InvariantCulture); 
            //            }
            //            catch (Exception ex)
            //            {
            //                Console.WriteLine(ex.ToString());
            //            }
            //            if (ModelState.IsValid)
            //            {
            //                //_context.Add(abclx);
            //                _context.Add(DSAI);
            //                await _context.SaveChangesAsync();
            //                return RedirectToAction(nameof(Index));
            //            }
            //        }
            //        catch(Exception ex) {  }
            //    }
            //    else { TempData["message"] = "Erro, ItemId já existe."; }
            //}
            //if (!string.IsNullOrEmpty(dataSourceItemModel.modbusDataItem))
            //{
            //    bool IdExists = await _context.ModbusItem.AnyAsync(item => item.id == dataSourceItemModel.id);

            //    if (!IdExists)
            //    {
            //        try
            //        {
            //            //ModbusItem modbus= new ModbusItem();
            //            //dataSourceItemModel.createdDate = DateTime.Now;
            //            ////dataSourceItemModel.DataItemGroup = dataSourceItemModel.LstDataSource.FirstOrDefault().modbusName;
            //            ////dataSourceItemModel.ProgId = dataSourceItemModel.LstDataSource.FirstOrDefault().abClxIpEndPoint;
            //            //dataSourceItemModel.createdBy = this.User.FindFirstValue(ClaimTypes.Name);
            //            //modbus.modbusDataItem = dataSourceItemModel.modbusDataItem;
            //            ////abClxDataItem requested to be same value
            //            //modbus.modbusUnitId = dataSourceItemModel.modbusUnitId;
            //            //modbus.modbusLength = dataSourceItemModel.modbusLength;
            //            ////modbus.tableName = dataSourceItemModel.LstDataSource.FirstOrDefault().modbusName;
            //            //modbus.modbustriggerTimeInMilliseconds = dataSourceItemModel.triggerTimeInMilliseconds.ToString();
            //            //modbus.modbusitemConversionRate = dataSourceItemModel.itemConversionRate;
            //            //modbus.modbusStartAdress = dataSourceItemModel.modbusStartAdress;
            //            //modbus.modbusEngiUnit = dataSourceItemModel.EngiUnit;
            //            //modbus.modbusConversionType = dataSourceItemModel.ConversionType;
            //            //DSAI.DataSource = dataSourceItemModel.LstDataSource.FirstOrDefault().modbusName;
            //            //DSAI.DataItem = dataSourceItemModel.modbusDataItem;
            //            //DSAI.Type = "Modbus";
            //            //try
            //            //{
            //            //    modbus.modbustriggerVarianceInPercentage = dataSourceItemModel.triggerVarianceInPercentage.ToString();
            //            //}
            //            //catch (Exception ex)
            //            //{
            //            //    Console.WriteLine(ex.ToString());
            //            //}
            //            //if (ModelState.IsValid)
            //            //{
            //            //    _context.Add(modbus);
            //            //    _context.Add(DSAI);
            //            //    await _context.SaveChangesAsync();
            //            //    return RedirectToAction(nameof(Index));
            //            //}
            //        }
            //        catch (Exception ex) { }
            //    }
            //    else { TempData["message"] = "Erro, ItemId já existe."; }
            //}
            else { TempData["message"] = "Erro, ItemId precisa de um valor."; }

            return View(dataSourceItemModel);
        }

        // GET: DataSourceItem/Edit/56
        public async Task<IActionResult> Edit(int id)
        {
            DataSourceModel dataSourceModel = new DataSourceModel();
            DataSourceItemModel dataSourceItemModel = new DataSourceItemModel();
            dataSourceItemModel.LstDataSource = new List<DataSourceModel>();
            dataSourceItemModel.listaItem = new();
            var listOpcDa = _context.opcDaItem.Where(a => a.id == id).FirstOrDefault(); ;
            List<OpcDa> list = new List<OpcDa>();
            list = _context.OpcDa.Take(10).ToList();
            for (int i = 0; i < list.Count; i++)
            {
                dataSourceModel.opcDaName = list[i].opcDaName;
                dataSourceModel.opcDaProgId = list[i].opcDaProgId;
                dataSourceItemModel.LstDataSource.Add(dataSourceModel);
            }

                DataSourceItemModel itemModel = new DataSourceItemModel();
                dataSourceItemModel.id = listOpcDa.id;
                dataSourceItemModel.opcDaName = listOpcDa.opcDaName;
                dataSourceItemModel.opcDaProgId = listOpcDa.opcDaProgId;
                dataSourceItemModel.opcDaItemId = listOpcDa.opcDaItemId;
                dataSourceItemModel.opcDaSampleThreshold = listOpcDa.triggerTimeInMilliseconds;
                dataSourceItemModel.opcDaSampleValueThreshold = listOpcDa.triggerVarianceInPercentage.ToString();
                dataSourceItemModel.qstTable = listOpcDa.tableName;
            return View(dataSourceItemModel);
        }

        // POST: DataSourceItem/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,ProgId,DataItemName,DataItemGroup,opcDaName,opcDaProgId,opcDaItemId,opcDaSampleThreshold,LstDataSource,opcDaSampleValueThreshold,tableName,qstTable")] DataSourceItemModel dataSourceItemModel)
        {
            if (id != dataSourceItemModel.id)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {   
                OpcDaItem opc = new OpcDaItem();;
                opc.id = dataSourceItemModel.id;
                opc.opcDaName = dataSourceItemModel.opcDaName;
                opc.opcDaProgId = dataSourceItemModel.opcDaProgId;
                opc.opcDaItemId = dataSourceItemModel.opcDaItemId;
                opc.triggerTimeInMilliseconds = dataSourceItemModel.opcDaSampleThreshold;
                try
                {
                    opc.triggerVarianceInPercentage = double.Parse(dataSourceItemModel.opcDaSampleValueThreshold.ToString().Replace(",", "."), System.Globalization.CultureInfo.InvariantCulture);
                }
                catch { opc.triggerVarianceInPercentage = 0; }
                opc.tableName = dataSourceItemModel.qstTable;
                opc.modifiedDate = DateTime.Now;
                opc.modifiedBy = User.Identity.Name;
                _context.Update(opc);
                await _context.SaveChangesAsync();
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }


        // GET: DataSourceItem/Delete/5
        public async Task<IActionResult> Delete(int id,string type)
        {
            DataSourceItemModel dataSourceItemModel = new DataSourceItemModel();
            switch (type)
            {
                case "OpcDa":
                    var listOpcDa = await _context.opcDaItem.FirstOrDefaultAsync(m => m.id == id);
                    dataSourceItemModel.id = id;
                    dataSourceItemModel.opcDaName = listOpcDa.opcDaName;
                    dataSourceItemModel.opcDaProgId = listOpcDa.opcDaProgId;
                    dataSourceItemModel.opcDaItemId = listOpcDa.opcDaItemId;
                    break;

                //case "Cip":
                //    var listCip = await _context.CipItem.FirstOrDefaultAsync(m => m.id == id);
                //    dataSourceItemModel.id = id;
                //    dataSourceItemModel.cipItemTag = listCip.cipItemTag;
                //    dataSourceItemModel.cipServerName = listCip.cipServerName;
                //    dataSourceItemModel.cipItemDataItem= listCip.cipItemDataItem;
                //    dataSourceItemModel.cipItemDimension = listCip.cipItemDimension;
                //    break;

                default:
                    // Handle the default case if needed
                    break;
            }
            return View(dataSourceItemModel);
        }

        // POST: DataSourceItem/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, string type)
        {
            switch (type ) {
                case "OpcDa":
                var listOpcDa = await _context.opcDaItem.FirstOrDefaultAsync(m => m.id == id);
                _context.opcDaItem.Remove(listOpcDa);
                break;
                //case "Cip":
                //    var listCip = await _context.CipItem.FirstOrDefaultAsync(m => m.id == id);
                //    _context.CipItem.Remove(listCip);
                //    break;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DataSourceItemModelExists(int id)
        {
            return _context.DataSourceItemModel.Any(e => e.id == id);
        }

        //[HttpPost]
        //public ActionResult CreateSqlGraph(string selectedBanco, string selectedValue)
        //{
        //    return Content("Recebido com sucesso!");
        //}
    }
}
