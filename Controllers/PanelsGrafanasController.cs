///Controller importado do TsaOne
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TsaEnergy.Data;
using TsaEnergy.Models.View;
using TsaEnergy.Models;
using TsaEnergy.Models.Entities;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.HttpsPolicy;
using System.Text;
//bibliotecas
using System.Net.Http;
using System.Net.Http.Json;
using Newtonsoft.Json;
using RestSharp;
using RestSharp.Authenticators;
using Grafana.Models;
using System.Text.Json;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using System.Security.Cryptography;
using TsaEnergy.Models.Entities;
using TsaEnergy.Models.View;
using System.Net.Http.Formatting;

namespace TsaEnergy.Controllers
{
    public class PanelsGrafanasController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly HttpClient httpClient;
        private string _selectedValue;
        private string selectedUid;
        private int selectedGraph;

        public PanelsGrafanasController(ApplicationDbContext context)
        {
            _context = context;
            this.httpClient = new HttpClient();
        }

        // GET: PanelsGrafanas
        public async Task<IActionResult> Index()
        {
            var panels = await _context.PanelsGrafana.Where(panel => panel.title != "Trend").ToListAsync();
            return View(panels);
        }


        // GET: PanelsGrafanas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var panelsGrafana = await _context.PanelsGrafana
                .FirstOrDefaultAsync(m => m.id == id);
            if (panelsGrafana == null)
            {
                return NotFound();
            }

            return View(panelsGrafana);
        }
        public IActionResult GetOpcDaItems(string opcDaName)
        {
            var opcDaDataItem = _context.DataSourceAndItem
                .Where(o => o.DataSource== opcDaName)
                .ToList();

            var opcDaTableList = opcDaDataItem.Select(o => new SelectListItem
            {
                Value = o.DataItem?.ToString() ?? "Item ID não registrado",
                Text = o.DataItem?.ToString() ?? "Item ID não registrado"
            });

            ViewData["OpcDaTableList"] = opcDaTableList;

            return PartialView("_OpcDaItemsPartial"); // Nome da partial view que exibe as opções do segundo select
        }
        // GET: PanelsGrafanas/Create
        public async Task<IActionResult> Create(string id)
        {            
            var grafanaUid = await _context.Grafana.FirstOrDefaultAsync(g => g.uid == id);

            if (grafanaUid == null)
            {
                // Se o dashboard com o ID especificado não for encontrado, trate aqui.
                grafanaUid = new Grafanas();
                grafanaUid.title = "Nome não registrado";
            }
            var dashList = new List<SelectListItem>
            {
                new SelectListItem
                {
                    Value = grafanaUid.title?.ToString() ?? "Nome não registrado",
                    Text = grafanaUid.title?.ToString() ?? "Nome não registrado"
                }
            };

            ViewData["dashboardId"] = dashList;

            var opcDaData = _context.DataSourceAndItem.ToList(); 
            var opcDaSelectList = opcDaData.Select(o => new SelectListItem
            {
                Value = o.DataSource?.ToString() ?? "Nome não registrado",
                Text = o.DataSource?.ToString() ?? "Nome não registrado"
            });
            ViewData["OpcDaSelectList"] = opcDaSelectList;

            var opcDaDataItem = _context.DataSourceAndItem.ToList();
            if (opcDaDataItem != null)
            {
                var opcDaTableList = opcDaDataItem.Select(o => new SelectListItem
                {
                    Value = o.DataItem?.ToString() ?? "Item não registrado",
                    Text = o.DataItem?.ToString() ?? "Item não registrado"
                });
                ViewData["variableId"] = opcDaTableList;
            }
           string preview = GetPreviewUrl("preview");
            string panel = TransformUrl(preview);
            ViewBag.PreviewSrc = panel + "&theme=light&panelId=1";
            return View();
        }
        static string TransformUrl(string inputUrl)
        {
            string pattern = @"http://localhost:3000/d/([a-f0-9-]+)/preview\?orgId=1";
            string replacement = "http://localhost:3000/d-solo/$1/preview?orgId=1";
            string outputUrl = Regex.Replace(inputUrl, pattern, replacement);
            return outputUrl;
        }
        public ActionResult UpdateIframeSrc()
        {
            string preview = GetPreviewUrl("preview");
            string panel = TransformUrl(preview);
            ViewBag.PreviewSrc = panel + "&theme=light&panelId=1";
            return PartialView("_PreviewPartial", new { PreviewSrc = ViewBag.PreviewSrc });
        }

        [HttpPost]
        public async Task<IActionResult> CreatePreview(string title, string type, string dashboard, string table, string variable, string aggregation, string aggregationvar, string groupby, string groupbyvar, string limit, string orderbyvar, string ordenation)
        {
            var panelsGrafana = new PanelsGrafana();
            try
            {
                    panelsGrafana.createdDate = DateTime.Now;
                    panelsGrafana.createdBy = User.Identity.Name;
                    panelsGrafana.datasource = "PostgreSQL";
                    panelsGrafana.title = title;
                    panelsGrafana.type = type;

                    if (aggregation != null)
                    {
                        panelsGrafana.aggregation = PerformAggregation(aggregation, aggregationvar);
                    }
                    if (groupby != null)
                    {
                        panelsGrafana.groupby = $" GROUP BY {groupbyvar}";
                    }
                    if (limit != null)
                    {
                        panelsGrafana.limit = $" LIMIT {limit}";
                    }
                    if (orderbyvar != null)
                    {
                        panelsGrafana.orderby = $" ORDER BY {orderbyvar} {ordenation}";
                    }

                    using (HttpClient client = new HttpClient())
                     {
                                string bearer = await GetFromSystemParameters("grafana");
                                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearer);
                                string grafanaUrl = GetGrafanaUrl("servidor");
                                client.BaseAddress = new Uri(grafanaUrl);
                                string query = "select Name, Datetime, cast(Value as float) as Value from " + table + "  where name = \'" + variable + "\' and $__timeFilter(datetime)";
                                string panelJson = await BuildDefaultPanelJsonAsync(panelsGrafana, query, null);
                                 if (panelJson != null)
                                 {
                                            TempData["Mensagem"] = "Gráfico criado com sucesso!";
                                 }
                                 else
                                 {
                                     TempData["Mensagem"] = "Erro ao criar gráfico.";
                                 }
                     }
                    if (ViewBag.PreviewSrc == null)
                    {
                        string preview = GetPreviewUrl("preview");
                        string prev = preview + "?orgId=1&from=NaN&to=NaN&theme=light&kiosk=tv&viewPanel=1";
                        string transformedView = Transform2View(prev);
                        ViewBag.PreviewSrc = transformedView;
                    }
                    return PartialView("_PreviewPartial", new { PreviewSrc = ViewBag.PreviewSrc });
                    }
            catch (Exception ex)
            {
                //Common.ExceptionLogTxt(ex, "CreatePreview");

            }
            return PartialView("_PreviewPartial", new { PreviewSrc = ViewBag.PreviewSrc });
        }

        public async Task<List<string>> GetChartNamesInPanel(string uid)
        {
            using (HttpClient httpClient = new HttpClient())
            {
                string grafanaUrl = GetGrafanaUrl("servidor");
                httpClient.BaseAddress = new Uri(grafanaUrl);
                var bearer = await GetFromSystemParameters("grafana");
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearer);

                HttpResponseMessage response = await httpClient.GetAsync($"/api/dashboards/uid/{uid}");

                if (response.IsSuccessStatusCode)
                {
                    var dashboard = await response.Content.ReadAsAsync<GrafanaDash>();
                    List<string> chartNames = dashboard.dashboard.panels.Select(panel => panel.title).ToList();
                    return chartNames;
                }
                else
                {
                    throw new Exception($"Error retrieving dashboard: {response.ReasonPhrase}");
                }
            }
        }

        public static string Transform2View(string inputURL)
        {
            if (inputURL.StartsWith("http://localhost:3000/d/"))
            {
                string[] parts = inputURL.Split('/');
                parts[3] = "d-solo";
                string newURL = string.Join("/", parts);
                return newURL;
            }
            else
            {
                return inputURL;
            }
        }

        public string GetPreviewUrl(string servidor)
        {
            try
            {
                //string query = $"SELECT data FROM SystemParameters WHERE name = 'preview'";
                var result = _context.SystemParameters.FirstOrDefault(p => p.name == servidor);
                if (result != null)
                {
                    string data = result.data;
                    return data;
                }
                else
                {
                    return $"Não foi encontrado nenhum registro para o servidor '{servidor}'.";
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar os parâmetros do sistema: " + ex.Message);
            }
        }

        // POST: PanelsGrafanas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("type,title,editable,datasource, datasource.uid, datasource.type,dashboard,annotate,table,amount, type,uid, gridPos, aggregation, groupby, limit, ordenation,orderby, variable,id")] ViewPainelGrafana _panelsGrafana, string groupbyVar, string aggregationVar, string orderbyVar, string selectedTable, string selectedVariable)
        {
            var panelsGrafana = new PanelsGrafana();

            if (ModelState.IsValid)
            {
                try
                {
                    panelsGrafana.createdDate = DateTime.Now;
                    panelsGrafana.createdBy = User.Identity.Name;
                    //var assetPanel = Convert.ToInt32(_panelsGrafana.dashboard);
                    var asset = await _context.Grafana.Where(p => p.title == _panelsGrafana.dashboard).FirstOrDefaultAsync();
                    panelsGrafana.datasource = "PostgreSQL";
                    panelsGrafana.title = _panelsGrafana.title;
                    panelsGrafana.amount = _panelsGrafana.amount;
                    panelsGrafana.annotate = _panelsGrafana.annotate;
                    panelsGrafana.editable = _panelsGrafana.editable;
                    panelsGrafana.type = _panelsGrafana.type;
                    panelsGrafana.table = selectedTable;
                    panelsGrafana.variable = selectedVariable;
                   
                    if(_panelsGrafana.aggregation != null)
                    {
                        panelsGrafana.aggregation = PerformAggregation(_panelsGrafana.aggregation, aggregationVar);
                    }
                    if (_panelsGrafana.groupby != null)
                    {
                        panelsGrafana.groupby = $" GROUP BY {groupbyVar}";
                    }
                    if(_panelsGrafana.limit != null)
                    {
                        panelsGrafana.limit = $" LIMIT {_panelsGrafana.limit}";
                    }
                    if(orderbyVar != null)
                    {
                        panelsGrafana.orderby = $" ORDER BY {orderbyVar} {_panelsGrafana.ordenation}";
                    }

                    if (asset.AssetId == null)
                    {
                        var dash = await _context.Dashboards.Where(o => o.nameAsset == "home").ToListAsync();
                        foreach(var i in dash)
                        {
                            if (i.createdBy == User.Identity.Name)
                            {
                                panelsGrafana.dashboard = i.name;
                            }
                        }
                    }
                    else
                    {
                        panelsGrafana.dashboard = await _context.Dashboards.Where(o => o.AssetId == asset.AssetId).Select(o => o.name).FirstOrDefaultAsync();

                    }
                    var response = await PostPanel(panelsGrafana);
                    panelsGrafana.uid = response.message;
                    _context.PanelsGrafana.Add(panelsGrafana);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch(Exception ex)
                {
                    //Common.ExceptionLogTxt(ex, "CreatePanels");

                }

               
            }
            return View(panelsGrafana);
        }

        public async Task<string> BuildDefaultPanelJsonAsync(PanelsGrafana panels, string query, string edit)
        {
            string uid = null;
            #region json padrao

            TsaEnergy.Models.Dashboard dashboard = new();
            //dashboard.uid = trendUrl;

            dashboard.title = "Panel";
            dashboard.refresh = "true";
            panels.gridPos = new Models.Entities.GridPos();
            panels.gridPos.h = 9;
            panels.gridPos.w = 12;
            panels.gridPos.x = 0;
            panels.gridPos.y = 0;

            Color color = new Color();
            color.mode = "palette-classic";
            //color.mode = cor;

            Custom custom = new Custom
            {
                axisCenteredZero = false,
                axisColorMode = "text",
                axisLabel = "",
                axisPlacement = "auto",
                barAlignment = 0,
                drawStyle = "line",
                fillOpacity = 0,
                gradientMode = "none",
                hideFrom = new HideFrom
                {
                    legend = false,
                    tooltip = false,
                    viz = false
                },
                lineInterpolation = "linear",
                lineWidth = 1,
                pointSize = 5,
                scaleDistribution = new ScaleDistribution
                {
                    type = "linear"
                },
                showPoints = "auto",
                spanNulls = false,
                stacking = new Stacking
                {
                    group = "A",
                    mode = "none"
                },
                thresholdsStyle = new ThresholdsStyle
                {
                    mode = "off"
                }
            };

            List<object> mappings = new List<object>();
            mappings.Add("[]");

            Thresholds thresholds = new Thresholds();
            thresholds.mode = "absolute";

            Step step1 = new Step();
            step1.color = "green";
            step1.value = null;

            Step step2 = new Step();
            step2.color = "red";
            step2.value = 80;

            List<Step> steps = new List<Step>();
            steps.Add(step1);
            steps.Add(step2);
            thresholds.steps = steps;

            Defaults defaults = new Defaults();
            defaults.color = color;
            defaults.custom = custom;
            defaults.mappings = mappings;
            defaults.thresholds = thresholds;

            ThresholdsStyle thresholdsStyle = new ThresholdsStyle();
            thresholdsStyle.mode = "off";
            Time time = new Time
            {
                from = "now-5m",
                to = "now"
            };

            Timepicker timePicker = new();
            Options options = new Options
            {
                legend = new Legend
                {
                    calcs = new List<object>(),
                    displayMode = "list",
                    placement = "bottom",
                    showLegend = true
                },
                tooltip = new Tooltip
                {
                    mode = "single",
                    sort = "none"
                }
            };
            FieldConfig fieldConfig = new FieldConfig()
            {
                defaults = defaults,
                overrides = new List<object>()
            };
            Property myProperty = new Property
            {
                type = "string"
            };
            GroupBy myGroupBy = new GroupBy
            {
                property = myProperty,
                type = "groupBy"
            };
            Column myColumn = new Column
            {
                parameters = new List<object>(),
                type = "function"
            };
            Sql mySql = new Sql
            {
                columns = new List<Column>() { myColumn },
                groupBy = new List<GroupBy>() { myGroupBy },
                limit = 50
            };
            string datasourceUid = await GetPostgreSQLDatasourceUidAsync();
            Datasource myDatasource = new Datasource
            {
                type = "postgres",
                uid = datasourceUid
            };

            string raw = query;
            if (panels.aggregation != null)
            {
                raw = @"select" + panels.aggregation + " from" + panels.table + " where name = \'" + panels.variable + "\' and $__timeFilter(datetime)'";
            }
            if (panels.groupby != null)
            {
                raw += panels.groupby;
            }
            if (panels.limit != null)
            {
                raw += panels.limit;
            }
            if (panels.orderby != null)
            {
                raw += panels.orderby;
            }
            Target myTarget = new Target
            {
                datasource = myDatasource,
                editorMode = "code",
                format = "table",
                rawQuery = true,
                rawSql = raw,
                refId = "A",
                sql = mySql
            };

            Annotations myAnnotation = new Annotations();
            List myList = new List();
            myList.builtIn = 1;
            myList.datasource = myDatasource;
            myList.enable = true;
            myList.hide = true;
            myList.iconColor = "rgba(0, 211, 255, 1)";
            myList.name = "Annotations & Alerts";
            myList.type = "dashboard";
            myAnnotation.list = new List<List> { myList };

            Panel panel = new Panel();
            panel.fieldConfig = fieldConfig;
            panel.options = options;
            panel.datasource = myDatasource;
            panel.targets = new List<Target>() { myTarget };

            dashboard.panels = new List<Panel>() { panel };

            panel.type = "timeseries";
            panel.gridPos = new Models.GridPos();
            panel.gridPos.h = 9;
            panel.gridPos.w = 12;
            panel.gridPos.x = 0;
            panel.gridPos.y = 0;
            panel.id = panel.id + 1;
            panel.title = "Panel";

            dashboard.style = "light";
            dashboard.timezone = "browser";
            dashboard.editable = true;
            dashboard.timezone = "browser";
            dashboard.schemaVersion = 0;
            dashboard.version = 1;
            #endregion

            using (var httpClient = new HttpClient())
            {
                var bearer = await GetFromSystemParameters("grafana");
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearer);
                await Task.Delay(TimeSpan.FromSeconds(5));
                string grafanaUrl = GetGrafanaUrl("servidor");
                string previewUrl = GetPreviewUrl("preview");
                string centralValue = ExtractValueFromUrl(previewUrl);
                if (edit != null)
                {
                    centralValue = edit;
                }
                var response = await httpClient.GetAsync(grafanaUrl + "/api/dashboards/uid/" + centralValue);
                string apiResponse = await response.Content.ReadAsStringAsync();
                var json_response = JsonConvert.DeserializeObject<GrafanaDash>(apiResponse);
                try
                {
                        json_response.dashboard = new Models.Dashboard();
                        json_response.dashboard.panels = new List<Panel>();
                        json_response.dashboard.panels.Add(panel);
                        json_response.meta = null;
                        var list = new Templating();
                        json_response.dashboard.annotations = myAnnotation;
                        json_response.dashboard.time = time;
                        json_response.dashboard.timepicker = timePicker;
                        json_response.dashboard.templating = list;

                    var post_dashboard = await httpClient.PostAsJsonAsync(grafanaUrl + "/api/dashboards/db", json_response);
                    string postResponse = await post_dashboard.Content.ReadAsStringAsync();
                }
                catch (Exception ex)
                {
                    //Common.ExceptionLogTxt(ex, "BuildDefaultPanelJsonAsync");
                }
                return "OK";
            }
        }

        public static string ExtractUidFromJson(string jsonString)
        {
            try
            {
                // Parse the JSON string into a JObject
                JObject json = JObject.Parse(jsonString);

                // Extract the "uid" field as a string
                string uid = json["uid"].ToString();

                return uid;
            }
            catch (Exception ex)
            {
                // Handle any exceptions that may occur during parsing
                Console.WriteLine("Error parsing JSON: " + ex.Message);
                return null;
            }
        }

        public static string ExtractValueFromUrl(string input)
        {
            if (input.Contains("/d/") && input.Length >= 8)
            {
                int startIndex = input.IndexOf("/d/") + 3;
                int endIndex = input.IndexOf("/", startIndex);

                if (endIndex != -1)
                {
                    string extractedValue = input.Substring(startIndex, endIndex - startIndex);
                    return extractedValue;
                }
            }

            return null;
        }
        public string PerformAggregation(string operation, string variable)
        {
            string sqlQuery = "";

            switch (operation)
            {
                case "count":
                    sqlQuery = $" COUNT({variable})";
                    break;
                case "max":
                    sqlQuery = $" MAX({variable})";
                    break;
                case "min":
                    sqlQuery = $" MIN({variable}) ";
                    break;
                case "avg":
                    sqlQuery = $" AVG({variable})";
                    break;
                case "sum":
                    sqlQuery = $" SUM({variable}) ";
                    break;
                default:
                    return sqlQuery;
            }
            return sqlQuery;
        }

        // GET: PanelsGrafanas/Edit
        [HttpGet]
        public async Task<IActionResult> Edit(string selectedValue, string uid)
        {
            var opcDaData = _context.OpcDa.ToList();
            var opcDaSelectList = opcDaData.Select(o => new SelectListItem
            {
                Value = o.opcDaTypeName?.ToString() ?? "Nome não registrado",
                Text = o.opcDaName?.ToString() ?? "Nome não registrado"
            });
            ViewData["OpcDaSelectList"] = opcDaSelectList;

            var opcDaDataItem = _context.opcDaItem.ToList();
            if (opcDaDataItem != null)
            {
                var opcDaTableList2 = opcDaDataItem.Select(o => new SelectListItem
                {
                    Value = o.opcDaItemId?.ToString() ?? "Item não registrado",
                    Text = o.opcDaItemId?.ToString() ?? "Item não registrado"
                });
                ViewData["variableId"] = opcDaTableList2;
            }
            var opcDaTableList = opcDaDataItem.Select(o => new SelectListItem
            {
                Value = o.opcDaItemId?.ToString() ?? "Item ID não registrado",
                Text = o.opcDaItemId?.ToString() ?? "Item ID não registrado"
            });

            ViewData["OpcDaTableList"] = opcDaTableList;
            string preview = GetPreviewUrl("preview");
            string panel = TransformUrl(preview);
            ViewBag.PreviewSrc = panel + "&theme=light&panelId=1";
            if (selectedValue != null)
                {
                _selectedValue = selectedValue;
                    selectedUid = uid;
                }
                string[] partes = _selectedValue.Split('-');
                if (partes.Length >= 2)
                {
                    string valorAposHifen = partes[1].Trim();
                    string valorAntesHifen = partes[0].Trim();
                    selectedGraph = int.Parse(valorAntesHifen);
                    selectedValue = valorAposHifen;
                }
                // Busca o painel a ser editado
                var panelsGrafana = await _context.PanelsGrafana.FirstOrDefaultAsync(g => g.title == selectedValue);
                selectedUid = panelsGrafana.uid;
                //var panelsGrafana = await _context.PanelsGrafana.FindAsync(id.id);

                // Verifica se o painel existe
                if (panelsGrafana == null)
                {
                    return NotFound();
                }

                // Obtém a lista de tabelas para o dropdown
                var tables = _context.TableControls.ToList();
                if (tables != null)
                {
                    var tableSelectList = tables.Select(o => new SelectListItem
                    {
                        Value = o.id.ToString(),
                        Text = o.NameTable.ToString()
                    });
                    ViewData["table"] = tableSelectList;
                }
                return View(panelsGrafana);
        }

        // POST: PanelsGrafanas/Edit/{id}
        [HttpPost, ActionName("Edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("type,title,id,datasource,dashboard,table,aggregation,editable, datasource.uid, datasource.type,annotate,amount, type,uid, gridPos, aggregation, groupby, limit, ordenation,orderby, variable")] PanelsGrafana panel,  string groupbyVar, string aggregationVar, string orderbyVar, string selectedTable, string selectedVariable)
        {
            // Verifica se o id do painel é válido
            if (id != panel.id)
            {
                return NotFound();
            }
            // Verifica se o modelo é válido
            if (ModelState.IsValid)
            {
                try
                {
                    // Busca o painel no banco de dados
                    var panelsGrafana = await _context.PanelsGrafana.FindAsync(id);
                    if (panelsGrafana == null)
                    {
                        return NotFound();
                    }

                    // Atualiza as propriedades do painel com os dados do modelo
                    var userId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    panelsGrafana.modifiedDate = DateTime.Now;
                    panelsGrafana.modifiedBy = userId;
                    panelsGrafana.title = panel.title;
                    panelsGrafana.dashboard = panel.dashboard;
                    panelsGrafana.table = panel.table;
                    panelsGrafana.type = panel.type;
                   // var grafanaUid = await _context.PanelsGrafana.FirstAsync(g => g.id == id);

                    using (var httpClient = new HttpClient())
                    {
                        var bearer = await GetFromSystemParameters("grafana");
                        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearer);
                        await Task.Delay(TimeSpan.FromSeconds(5));
                        string grafanaUrl = GetGrafanaUrl("servidor");
                        var response = await httpClient.GetAsync(grafanaUrl + "/api/dashboards/uid/" + panelsGrafana.uid);
                        string apiResponse = await response.Content.ReadAsStringAsync();
                        var json_response = JsonConvert.DeserializeObject<GrafanaDash>(apiResponse);
                        try
                        {
                            if(json_response == null) { return NotFound(); }
                            if (json_response.dashboard.panels != null)
                            {
                                json_response.dashboard.panels.RemoveAll(i => i.title == panel.title);
                                json_response.meta = null;
                                json_response.dashboard.uid = panelsGrafana.uid;
                                var post_dashboard = await httpClient.PostAsJsonAsync(grafanaUrl + "/api/dashboards/db", json_response);
                                string postResponse = await post_dashboard.Content.ReadAsStringAsync();
                                string queryEdit = "select Name, Datetime, cast(Value as float) as Value from " +panel.table + "  where name = " + panel.variable + " and "+ "\'$__timeFilter(datetime)'";
                                var result = await BuildDefaultPanelJsonAsync(panel, queryEdit, panelsGrafana.uid);
                            }
                        }
                        catch (Exception ex)
                        {
                            //Common.ExceptionLogTxt(ex, "EditPanels");
                        }
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PanelsGrafanaExists(panel.id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            // Se o modelo não é válido, retorna a view de edição com os erros
            return View(panel);
        }

        // Método auxiliar para verificar se um painel existe
        private bool PanelsGrafanaExists(int id)
        {
            return _context.PanelsGrafana.Any(e => e.id == id);
        }
        // GET: PanelsGrafanas/Delete
        [HttpGet]
        public async Task<IActionResult> Delete(string selectedValue, string uid)
        {
            var grafanaUid = await _context.Grafana.FirstOrDefaultAsync(g => g.uid == uid);
            var result = await DeleteConfirmed(selectedValue, grafanaUid.id);
            return result;
        }


        // POST: PanelsGrafanas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string selectedValue, int id)
        {
            string[] partes = selectedValue.Split('-');
            if (partes.Length >= 2)
            {
                string valorAposHifen = partes[1].Trim(); 
               selectedValue = valorAposHifen;
            }
            var dashboard = await _context.Grafana.FindAsync(id);
            //var panelsGrafana = await _context.PanelsGrafana.FindAsync(id);
            using (var httpClient = new HttpClient())
            {
                var bearer = await GetFromSystemParameters("grafana");
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearer);
                await Task.Delay(TimeSpan.FromSeconds(5));
                string grafanaUrl = GetGrafanaUrl("servidor");
                var response = await httpClient.GetAsync(grafanaUrl + "/api/dashboards/uid/" + dashboard.uid);
                string apiResponse = await response.Content.ReadAsStringAsync();
                var json_response = JsonConvert.DeserializeObject<GrafanaDash>(apiResponse);
                try
                {

                    if (json_response.dashboard.panels != null)
                    {
                       json_response.dashboard.panels.RemoveAll(i => i.title == selectedValue);
                        //json_response.dashboard.panels.RemoveAll(i => i.title == panelsGrafana.title);
                        json_response.meta = null;
                        //fins de teste
                        //var content = new StringContent(json_response.ToString(), Encoding.UTF8, "application/json");
                        var post_dashboard = await httpClient.PostAsJsonAsync(grafanaUrl + "/api/dashboards/db", json_response);
                        string postResponse = await post_dashboard.Content.ReadAsStringAsync();
                    }
                }
                catch (Exception ex)
                {
                    //Common.ExceptionLogTxt(ex, "DeletePanels");
                }


               // _context.PanelsGrafana.Remove(panelsGrafana);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
        }


        public async Task<string> GetPostgreSQLDatasourceUidAsync()
        {
            //recupera o UID do DataSource PostgreSQL (porta do questdb)
            using (HttpClient client = new HttpClient())
            {
                string grafanaUrl = GetGrafanaUrl("servidor");
                string datasourcesEndpoint = grafanaUrl+"/api/datasources/";
                var bearer = await GetGrafanaBearerTokenAsync("grafana");
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearer);
                HttpResponseMessage response = await client.GetAsync(datasourcesEndpoint);

                if (response.IsSuccessStatusCode)
                {
                    string responseBody = await response.Content.ReadAsStringAsync();
                    JsonElement responseJson = JsonDocument.Parse(responseBody).RootElement;

                    foreach (JsonElement datasourceJson in responseJson.EnumerateArray())
                    {
                        string name = datasourceJson.GetProperty("name").GetString();

                        if (name == "PostgreSQL")
                        {
                            string uid = datasourceJson.GetProperty("uid").GetString();
                            return uid;
                        }
                    }
                }
            }

            return null;
        }

        public string GetGrafanaUrl(string servidor)
        {
            try
            {
                string query = $"SELECT data FROM SystemParameters WHERE name = 'servidor'";
                var result = _context.SystemParameters.FirstOrDefault(p => p.name == servidor);
                if (result != null)
                {
                    string data = result.data;
                    return data;
                }
                else
                {
                    return $"Não foi encontrado nenhum registro para o servidor '{servidor}'.";
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar os parâmetros do sistema: " + ex.Message);
            }
        }

        public async Task<string> GetGrafanaBearerTokenAsync(string parameterName)
        {
            var systemParameter = await _context.SystemParameters.Where(o => o.name == parameterName).FirstOrDefaultAsync();

            if (systemParameter != null)
            {
                var urlSplit = systemParameter.data.Split(',');

                if (urlSplit.Length > 1)
                {
                    return urlSplit[1].Trim();
                }
            }

            return null;
        }
        public async Task<MessageCallBack> PostPanel(PanelsGrafana panels)
        {
            #region montando o Json default
            var panelsGrafana = new PanelsGrafana();
            panelsGrafana.createdDate = DateTime.Now;
            panelsGrafana.createdBy = User.Identity.Name;
            panelsGrafana.datasource = "PostgreSQL";
            panelsGrafana.title = panels.title;
            panelsGrafana.amount = 0;
            panelsGrafana.annotate = false;
            panelsGrafana.editable = true;
            panelsGrafana.type = panels.type;
            panelsGrafana.table = panels.table;
            MessageCallBack retorno = new MessageCallBack();
            int count = 0;
            string queueX = string.Empty;
            string queueY = string.Empty;
            Panel panel = new Panel();
            panel.title = panels.title;
            panel.id = panels.id;
            panel.type = panels.type;
            //Precisa colocar os 2 grids pra montar o Json
            panel.gridPos = new Models.GridPos();
            panel.gridPos.h = 9;
            panel.gridPos.w = 12;
            panel.gridPos.x = 0;
            panel.gridPos.y = 0;
            panels.gridPos = new Models.Entities.GridPos();
            panels.gridPos.h = 9;
            panels.gridPos.w = 12;
            panels.gridPos.x = 0;
            panels.gridPos.y = 0;

            Color color = new Color();
            color.mode = "palette-classic";

            Custom custom = new Custom
            {
                axisCenteredZero = false,
                axisColorMode = "text",
                axisLabel = "",
                axisPlacement = "auto",
                barAlignment = 0,
                drawStyle = "line",
                fillOpacity = 0,
                gradientMode = "none",
                hideFrom = new HideFrom
                {
                    legend = false,
                    tooltip = false,
                    viz = false
                },
                lineInterpolation = "linear",
                lineWidth = 1,
                pointSize = 5,
                scaleDistribution = new ScaleDistribution
                {
                    type = "linear"
                },
                showPoints = "auto",
                spanNulls = false,
                stacking = new Stacking
                {
                    group = "A",
                    mode = "none"
                },
                thresholdsStyle = new ThresholdsStyle
                {
                    mode = "off"
                }
            };

            List<object> mappings = new List<object>();
            mappings.Add("[]");

            Thresholds thresholds = new Thresholds();
            thresholds.mode = "absolute";

            Step step1 = new Step();
            step1.color = "green";
            step1.value = null;

            Step step2 = new Step();
            step2.color = "red";
            step2.value = 80;

            List<Step> steps = new List<Step>();
            steps.Add(step1);
            steps.Add(step2);
            thresholds.steps = steps;

            Defaults defaults = new Defaults();
            defaults.color = color;
            defaults.custom = custom;
            defaults.mappings = mappings;
            defaults.thresholds = thresholds;

            ThresholdsStyle thresholdsStyle = new ThresholdsStyle();
            thresholdsStyle.mode = "off";
            Time time = new Time
            {
                from = "now-5m",
                to = "now"
            };

            Timepicker timePicker = new();
            Options options = new Options
            {
                legend = new Legend
                {
                    calcs = new List<object>(),
                    displayMode = "list",
                    placement = "bottom",
                    showLegend = true
                },
                tooltip = new Tooltip
                {
                    mode = "single",
                    sort = "none"
                }
            };
            FieldConfig fieldConfig = new FieldConfig()
            {
                defaults = defaults,
                overrides = new List<object>()
            };
            Property myProperty = new Property
            {
                type = "string"
            };
            GroupBy myGroupBy = new GroupBy
            {
                property = myProperty,
                type = "groupBy"
            };
            Column myColumn = new Column
            {
                parameters = new List<object>(),
                type = "function"
            };
            Sql mySql = new Sql
            {
                columns = new List<Column>() { myColumn },
                groupBy = new List<GroupBy>() { myGroupBy },
                limit = 50
            };
            string datasourceUid = await GetPostgreSQLDatasourceUidAsync();
            Datasource myDatasource = new Datasource
            {
                type = "postgres",
                uid = datasourceUid
            };

            string raw;
            raw = @"select Name, Datetime, cast(Value as float) as Value from " + panels.table + " where name = \'" + panels.variable + "\' and $__timeFilter(datetime)";
            try
            {
                var opcDaDatasource = _context.OpcDa.Where(a => a.opcDaName == panels.table).FirstOrDefault();
                var qstTableOpcdaItem = _context.opcDaItem.Where(a => a.id == opcDaDatasource.id).FirstOrDefault();

                if (qstTableOpcdaItem.tableName != null || qstTableOpcdaItem.tableName != "")
                {
                    panels.variable = panels.variable.Replace(".", "").Replace(" ", "");
                    panels.table = qstTableOpcdaItem.tableName.ToString();
                    raw = @"select Name, Datetime, cast(Value as float) as Value from " + panels.table + " where name = \'" + panels.variable + "\' and $__timeFilter(datetime)";
                }
            }
            catch { }
            //try
            //{
            //    var ablcxSource = _context.AbClx.Where(a => a.abClxName == panels.table).FirstOrDefault();
            //    var qstTableAbclx = _context.AbClxItem.Where(a => a.id == ablcxSource.id).FirstOrDefault();

            //    if (qstTableAbclx.tableName != null || qstTableAbclx.tableName != "")
            //    {
            //        panels.variable = panels.variable.Replace(".", "").Replace(" ", "");
            //        panels.table = qstTableAbclx.tableName.ToString().Replace(".", "").Replace(" ", "");
            //        raw = @"select Name, Datetime, cast(Value as float) as Value from " + panels.table + " where name = \'" + panels.variable + "\' and $__timeFilter(datetime)";
            //    }
            //}
            //catch { }




            if (panels.aggregation != null)
            {
                raw = @"select" + panels.aggregation + " from" + panels.table + " where name = \'" + panels.variable + "\' and $__timeFilter(datetime)'";
            }
            if (panels.groupby != null)
            {
                raw += panels.groupby;
            }
            if (panels.limit != null)
            {
                raw += panels.limit;
            }
            if (panels.orderby != null)
            {
                raw += panels.orderby;
            }

            Target myTarget = new Target
            {
                datasource = myDatasource,
                editorMode = "code",
                format = "table",
                rawQuery = true,
                rawSql = raw,
                refId = "A",
                sql = mySql
            };

            Annotations myAnnotation = new Annotations();
            List myList = new List();
            myList.builtIn = 1;
            myList.datasource = myDatasource;
            myList.enable = true;
            myList.hide = true;
            myList.iconColor = "rgba(0, 211, 255, 1)";
            myList.name = "Annotations & Alerts";
            myList.type = "dashboard";
            myAnnotation.list = new List<List> { myList };

            panel.fieldConfig = fieldConfig;
            panel.options = options;
            panel.datasource = myDatasource;
            panel.targets = new List<Target>() { myTarget };

            #endregion

            try
            {
                if (ModelState.IsValid)
                {
                    if (panels.type == null)
                    {
                        retorno.message += "<br/>" + "Você precisa informar o tipo de grafico!";
                        count++;
                    }
                    // Validado
                    if (count == 0)
                    {
                        var uiddashboard = await _context.Dashboards.Where(s => s.name == panels.dashboard).FirstOrDefaultAsync();

                        var uiddashboard_split = uiddashboard.grafanaCode.Split("/");

                        var url = await _context.SystemParameters.Where(o => o.name == "grafana").FirstOrDefaultAsync();

                        var url_split = url.data.Split(',');

                        using (var httpClient = new HttpClient())
                        {
                            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", url_split[1]);
                            using (var response = await httpClient.GetAsync(url_split[0] + "api/dashboards/uid/" + uiddashboard_split[2]))
                            {
                                string apiResponse = await response.Content.ReadAsStringAsync();
                                var json_response = JsonConvert.DeserializeObject<GrafanaDash>(apiResponse);

                                try
                                {
                                    //caso o dashboard seja novo e não tem painel
                                    if (json_response.dashboard.panels == null)
                                    {
                                        json_response.dashboard.panels = new List<Panel>();
                                        json_response.dashboard.panels.Add(panel);
                                    }
                                    else
                                    {
                                        json_response.dashboard.panels.Add(panel);
                                    }

                                    //para enviar o json de volta é preciso que o meta seja null
                                    json_response.meta = null;

                                    var list = new Templating();
                                    json_response.dashboard.annotations = myAnnotation;
                                    json_response.dashboard.time = time;
                                    json_response.dashboard.timepicker = timePicker;
                                    json_response.dashboard.templating = list;
                                    //Post painel
                                    var post_dashboard = await httpClient.PostAsJsonAsync(url_split[0] + "api/dashboards/db", json_response);

                                    //resposta
                                    string postResponse = await post_dashboard.Content.ReadAsStringAsync();

                                    string uid = ExtractUidFromJson(postResponse);
                                    retorno.message = uid;
                                    retorno.success = true;
                                    //retorno.data = postResponse;
                                }
                                catch (Exception ex)
                                {
                                    retorno.message = apiResponse;
                                    //Common.ExceptionLogTxt(ex, "PostPanels");
                                }
                            }
                        }
                    }
                    else
                    {
                        retorno.message = "Informações invalidas (" + count + ")" + retorno.message;
                        retorno.success = false;
                    }
                }
                else
                {
                    retorno.message = "Preencha todos os campos corretamente!";
                }
            }
            catch (Exception e)
            {
                retorno.success = false;
                retorno.message = e.Message;
                //Common.ExceptionLogTxt(e, "PostPanels");

            }
            return retorno;
        }
        public async Task<bool> ExcluirDashboardAsync(string dashboardId)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Accept.Clear();
                    var bearer = await GetFromSystemParameters("grafana");
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearer);
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    string grafanaUrl = GetGrafanaUrl("servidor");
                    httpClient.BaseAddress = new Uri(grafanaUrl);
                    string deleteUrl = $"{grafanaUrl}/api/dashboards/uid/{dashboardId}";

                    HttpResponseMessage response = await httpClient.DeleteAsync(deleteUrl);

                    // Verificar se a exclusão foi bem-sucedida (código de status 200)
                    if (response.IsSuccessStatusCode)
                    {
                        return true; // Exclusão bem-sucedida
                    }
                    else
                    {
                        string responseBody = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"Erro ao excluir dashboard: {responseBody}");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao excluir dashboard: {ex.Message}");
                return false;
            }
        }

        public async Task<string> GetFromSystemParameters(string parameterName)
        {
            var systemParameter = await _context.SystemParameters.Where(o => o.name == parameterName).FirstOrDefaultAsync();

            if (systemParameter != null)
            {
                var urlSplit = systemParameter.data.Split(',');

                if (urlSplit.Length > 1)
                {
                    return urlSplit[1].Trim();
                }
            }

            return null;
        }
    }
}
