using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using TsaEnergy.Data;
using TsaEnergy.Models;
using TsaEnergy.Models.Entities;
using TsaEnergy.Models.View;
using RestSharp;
using System.Security.Cryptography;
using Newtonsoft.Json.Linq;
using Microsoft.AspNetCore.Html;

namespace TsaEnergy.Controllers
{
    [Authorize]
    public class AssetsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AssetsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Assets

        //TODO Refinar código para retirar cometários desnecessários

        public async Task<IActionResult> Index()
        {
            //var applicationDbContext = _context.Asset.Include(a => a.AssetLevel).Include(a => a.AssetParent);
            var applicationDbContext = _context.Asset.ToListAsync();
            //return View(await applicationDbContext.ToListAsync());
            return View(await applicationDbContext);

        }

        public async Task<IActionResult> CodeQR(int? id)
        {

            if (id == null)
            {
                return NotFound();
            }

            var assets = await _context.Asset.Where(a => a.id == id).FirstOrDefaultAsync();
            if (assets == null)
            {
                return NotFound();
            }

            TempData["Dados"] = Url.ActionLink().Replace("Assets/CodeQR", "Wiki/AssetWiki");
            //TempData["Dados"] = HttpContext.Request.Path;//testar
            var applicationDbContext = _context.Asset.Where(a => a.id == id);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Assets/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var asset = await _context.Asset
                .FirstOrDefaultAsync(m => m.idAsset == id);
            if (asset == null)
            {
                return NotFound();
            }

            return View(asset);
        }

        // GET: Assets/Create
        public IActionResult Create()
        {
            var model = new ViewAsset();
            var mapPar = _context.SystemParameters.Where(a => a.name == "parMap").FirstOrDefault();
            //mapPar.data.Substring           
            //var mapParZoom = mapPar.data.Substring(0, 2);
            model.positionX = mapPar.data.Substring(3, 12);
            model.positionY = mapPar.data.Substring(16, 12);
            model.zoom = int.Parse(mapPar.data.Substring(0, 2));

            //string json = JsonConvert.SerializeObject(_context.Asset.ToList(), Formatting.Indented,
            //         new JsonSerializerSettings()
            //         {
            //             ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
            //         });

            //model.json = json;
            //ViewData["idAssetLevel"] = new SelectList(_context.AssetLevel, "id", "name");
            //ViewData["idAssetParent"] = new SelectList(_context.Asset.Where(a => a.idAssetLevel == 1), "id", "name");
            //ViewData["idFactoryModel"] = new SelectList(_context.FactoryModels, "id", "name");
            //ViewData["idManufacturer"] = new SelectList(_context.Manufacturers, "id", "name");
            //model.assettypes = _context.AssetType.Select(assetType => assetType.nameType).ToList();
            return View(model);
        }

        // POST: Assets/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("idAssetLevel,idAssetParent,name,shortName,positionX,positionY,locationFloor,id,idFactoryModel")] Asset asset, string selectedAssetType)
        {
            //if (ModelState.IsValid)
            //{
            asset.AssetType = "eletrônico";
            asset.createdBy = User.Identity.Name;
            //if (asset.idAssetLevel != 1 && asset.idAssetParent == null)
            //{
            //ModelState.AddModelError("AssetParent", "Informe o nome do ativo pai!");
            //ViewData["idAssetLevel"] = new SelectList(_context.AssetLevel.Where(a => a.id == asset.idAssetLevel), "id", "name", asset.idAssetLevel);
            //ViewData["idAssetParent"] = new SelectList(_context.Asset.Where(a => a.idAssetLevel == 1), "id", "name", asset.idAssetParent);
            //ViewData["idFactoryModel"] = new SelectList(_context.FactoryModels.Where(a => a.id == asset.idFactoryModel), "id", "name");
            //ViewData["idManufacturer"] = new SelectList(_context.Manufacturers, "id", "name");
            var model = new ViewAsset();
            //var mapPar = _context.SystemParameters.Where(a => a.name == "parMap").FirstOrDefault();
            ////mapPar.data.Substring           
            //var mapParZoom = mapPar.data.Substring(0, 2);
            //model.positionX = /*asset.positionX.ToString(); */mapPar.data.Substring(3, 12);
            //model.positionY = /*asset.positionY.ToString(); */mapPar.data.Substring(16, 12);
            //model.zoom = int.Parse(mapPar.data.Substring(0, 2));
            //return View(model);
            //}
            /*if (//asset.name != String.Empty ||
                asset.name != null)
            {
                //asset.positionX.ToString().Replace(".", ",");
                //asset.positionY.ToString().Replace(".", ",");
                _context.Add(asset);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("name", "Informe o nome do ativo!");
            }*/
            //else
            //{
            asset.idAssetParent = null;
            _context.Add(asset);
            await _context.SaveChangesAsync();
            var result = await CreateDashboard(asset.id, asset.name);
            return RedirectToAction(nameof(Index));
        }
        //}
        //else
        //{
        //if (asset.name == null) ModelState.AddModelError("name", "Informe o nome do ativo!");
        ////if (asset.AssetParents == null) ModelState.AddModelError("assetParent", "Informe o nome do ativo!");


        //return View(/*new ViewAsset()*/model);
        //}
        //}

        // GET: Assets/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var asset = await _context.Asset.FindAsync(id);
            if (asset == null)
            {
                return NotFound();
            }
            //if (asset.idAssetLevel == 1)
            //ViewData["idAssetLevel"] = new SelectList(_context.AssetLevel.Where(a => a.id == asset.idAssetLevel), "id", "name", asset.idAssetLevel);
            ///*else
            //    ViewData["idAssetLevel"] = new SelectList(_context.AssetLevel.Where(a => a.id == asset.idAssetLevel), "id", "name", asset.idAssetLevel);*/
            //ViewData["idAssetParent"] = new SelectList(_context.Asset.Where(a => a.idAssetLevel == 1), "id", "name", asset.idAssetParent);
            //ViewData["idFactoryModel"] = new SelectList(_context.FactoryModels, "id", "name", asset.idFactoryModel);
            //ViewData["idManufacturer"] = new SelectList(_context.Manufacturers, "id", "name");
            //var varMaste = await _context.FactoryModels.Where(a => a.id == asset.idFactoryModel).FirstOrDefaultAsync();
            //if (varMaste != null)
            //    ViewData["idManuf"] = varMaste.idManufacturer;
            return View(asset);
        }

        // POST: Assets/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("idAssetLevel,idAssetParent,name,shortName,positionX,positionY,locationFloor,id,idFactoryModel")] Asset asset)
        {
            if (id != asset.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                if (/*asset.name != String.Empty ||*/ asset.name != null)
                {
                    try
                    {
                        _context.Update(asset);
                        await _context.SaveChangesAsync();
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!AssetExists(asset.id))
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
                else ModelState.AddModelError("name", "Informe o nome do ativo!");
            }
            //ViewData["idAssetLevel"] = new SelectList(_context.AssetLevel, "id", "name", asset.idAssetLevel);
            ViewData["idAssetParent"] = new SelectList(_context.Asset, "id", "name", asset.idAssetParent);
            return View(asset);
        }

        // GET: Assets/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var panelsGrafana = await _context.Grafana.FirstOrDefaultAsync(m => m.AssetId == id);
            panelsGrafana = new Grafanas();
            if (panelsGrafana == null)
            {
                return NotFound();
            }
            else
            {
                await ExcluirDashboardAsync(panelsGrafana.uid);
            }

            return View();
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

        // POST: Assets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                //var dashboard = await _context.Dashboards.Where(a => a.AssetId == id).ToListAsync();
                //for (int i = 0; i < dashboard.Count; i++)
                //{
                //    _context.Dashboards.Remove(dashboard[i]);
                //    await _context.SaveChangesAsync();
                //}
                //var grafana = await _context.Grafana.Where(a => a.AssetId == id).ToListAsync();                
                //for (int i = 0; i < grafana.Count; i++) { 
                //_context.Grafana.Remove(grafana[i]);
                //    await _context.SaveChangesAsync();
                //}
                ///
                var grafana2 = await _context.Grafana.Where(a => a.AssetId == id).FirstOrDefaultAsync();
                var url = await _context.SystemParameters.Where(o => o.name == "servidor").FirstOrDefaultAsync();
                var url_split = url.data.Split(',');

                if (grafana2 != null)
                {
                    var uidDashboard = _context.Dashboards.Where(p => p.AssetId == grafana2.AssetId).Select(p => p.grafanaCode).FirstOrDefault();
                    //var assetname = _context.Asset.Where(p => p.id == id).FirstOrDefault();
                    try
                    {
                        var GrafanaPanel = await _context.PanelsGrafana.Where(p => p.GrafanaId == grafana2.id).ToListAsync();
                        if (GrafanaPanel.Any())
                        {
                            _context.PanelsGrafana.RemoveRange(GrafanaPanel);
                            await _context.SaveChangesAsync();
                        }
                    }
                    catch (Exception ex) { }
                    _context.Grafana.Remove(grafana2);
                    await _context.SaveChangesAsync();//erro no panelsgrafana fk grafanaid
                    try
                    {
                        if (uidDashboard != null)
                        {
                            var uid = uidDashboard.Split("/");
                            using (var httpClient = new HttpClient())
                            {
                                using (var response = await httpClient.DeleteAsync(url_split[0] + "uid/" + uid[3]))
                                {
                                    string apiResponse = await response.Content.ReadAsStringAsync();
                                    ViewData["msg"] = "<p> Exclusão no Servidor do Grafana!</p>";
                                }
                            }
                        }
                    }
                    catch (Exception ex) { ViewData["menssage"] = "erro. não é possivel excluir dashboard"; }
                }
                try
                {
                    ///Dashboard pode não conter mais elementos
                    try
                    {
                        var dashboard = await _context.Dashboards.Where(p => p.AssetId == id).FirstAsync();
                        _context.Dashboards.Remove(dashboard);
                        await _context.SaveChangesAsync();
                    }
                    catch (Exception ex) { /*Common.ExceptionLogTxt(ex, "DeleteAsset");*/ }
                    var asset = await _context.Asset.FindAsync(id);
                    _context.Asset.Remove(asset);
                    await _context.SaveChangesAsync();


                }
                catch (Exception ex)
                {
                    //Common.ExceptionLogTxt(ex, "DeleteAsset");
                    return RedirectToAction(nameof(Index));
                }

            }
            catch (Exception ex)
            {
                //Common.ExceptionLogTxt(ex, "DeleteAsset");
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Index));
        }

        private bool AssetExists(int id)
        {
            return _context.Asset.Any(e => e.id == id);
        }

        public async Task<string> Search(int id)
        {
            string retorno = string.Empty;

            var asset = await _context.Asset.ToListAsync();
            foreach (var i in asset.Where(a => a.idAssetParent == (id - 1))) { retorno += "<option value=\"" + i.id + "\">" + i.name + "</option>"; }

            return retorno;
        }

        public async Task<int> SearchAsset(string assetName)
        {
            //string retorno = string.Empty;
            int retorno = 0;

            var asset = await _context.Asset.Where(a => a.name.Contains(assetName)).FirstOrDefaultAsync();

            if (asset != null)
            {
                retorno = asset.id;
            }

            //  foreach (var i in asset.Where(a => a.name == assetName)) { retorno = i.id; }
            return retorno;
        }


        public IActionResult crea()
        {
            //var model = new ViewMap();


            //string json = JsonConvert.SerializeObject(_context.Asset.ToList(), Formatting.Indented,
            //         new JsonSerializerSettings()
            //         {
            //             ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
            //         });

            //model.json = json;


            //return View(model);
            return null;
        }



        public async Task<ActionResult<MessageCallBack>> Coordinates([FromBody] Asset asset)
        {
            MessageCallBack retorno = new MessageCallBack();
            try
            {
                if (ModelState.IsValid)
                {
                    asset.createdDate = DateTime.Now;
                    asset.createdBy = User.Identity.Name;
                    _context.Add(asset);
                    await _context.SaveChangesAsync();

                    retorno.success = true;
                }
                else
                {
                    retorno.message = "Preencha todos os campos corretamente!";
                }


            }
            catch (Exception ex)
            {
                //Common.ExceptionLogTxt(ex, "GetCoordinates");
                retorno.success = false;
                retorno.message = ex.Message;
            }
            return retorno;
        }
        [HttpGet]
        public async Task<IActionResult> GetSelect(int? id/*, string relationship, int orderId, int? id2*/)
        {
            string retorno = string.Empty;

            //var Manufacture = await _context.FactoryModels.Where(a => a.idManufacturer == id).ToListAsync();
            //var assets = await _context.Asset.ToList().Any(a => a.name == search);

            //foreach (var i in Manufacture)
            //{
            //    retorno += "<option value=\"" + i.id + "\">" + i.name + "</option>";
            //}

            return Ok(retorno);
        }

        public async Task<IActionResult> GetSelectEdit(string mode /*relationship, int orderId, int? id2*/)
        {
            string retorno = string.Empty;

            //var Fac = await _context.FactoryModels.Where(a => a.name == mode).FirstOrDefaultAsync(); //await _context.Manufacturers.Where(a => a.Name == mode).FirstOrDefaultAsync();
            //var Man = await _context.Manufacturers.Where(a => a.id == Fac.idManufacturer).ToListAsync();
            //var assets = await _context.Asset.ToList().Any(a => a.name == search);

            /*foreach (var i in Manufacture)
            {*/
            //foreach (var i in Man)
            //{
            //    retorno += "<option value=\"" + i.id + "\">" + i.name + "</option>";
            //}
            //retorno += 

            return Ok(retorno);
        }

        public async Task<IActionResult> CreateDashboard(int id, string title)
        {
            try
            {
                var grafana = new Grafanas();
                grafana.createdDate = DateTime.Now;
                grafana.createdBy = User.Identity.Name;
                grafana.style = "light";
                grafana.timezone = "browser";
                grafana.editable = true;
                grafana.AssetId = id;
                grafana.title = title;

                var response = await PostDashboard(grafana);
                grafana.uid = response.message;
                _context.Grafana.Add(grafana);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                //Common.ExceptionLogTxt(ex, "CreateDashboard");
            }
            return View();
        }


        public async Task<MessageCallBack> PostDashboard(Grafanas grafanas)
        {
            string uid = null;
            MessageCallBack retorno = new MessageCallBack();
            int count = 0;
            try
            {
                if (ModelState.IsValid)
                {
                    if (grafanas.AssetId == null)
                    {
                        retorno.message += "<br/>" + "Você precisa informar o Equipamento para o dashboard!";
                        count++;
                    }
                    if (count == 0)
                    {
                        #region Grafana Dashboard RestAPI
                        var _login = await _context.SystemParameters.Where(p => p.name == "grafana").FirstOrDefaultAsync();

                        var login = _login.data.Split(",");

                        var clientGrafana = new HttpClient();

                        clientGrafana.DefaultRequestHeaders.Authorization =
                                                        new AuthenticationHeaderValue("Bearer", login[1]);

                        var graf = new Models.CreateDashboardServidor();

                        graf.dashboard = new Models.DashboardServidor();

                        graf.dashboard.title = grafanas.title;
                        graf.dashboard.editable = grafanas.editable;
                        graf.dashboard.id = grafanas.id;
                        graf.dashboard.style = "light";
                        graf.dashboard.refresh = grafanas.refresh;
                        graf.overwrite = true;
                        graf.dashboard.timezone = "browser";
                        graf.dashboard.schemaVersion = 0;
                        graf.dashboard.version = 1;
                        //for (int i = 0; i < grafanas.tags.Count; i++)
                        //{
                        //    graf.dashboard.tags[i] = new Grafanas().tags[i];
                        //    graf.dashboard.tags[i] = grafanas.tags[0];
                        //}
                        graf.dashboard.rows = new List<string>();


                        var json = JsonConvert.SerializeObject(graf, Formatting.Indented,
                                          new JsonSerializerSettings()
                                          {
                                              ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
                                          });



                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        var response = await clientGrafana.PostAsync(login[0] + "api/dashboards/db", content);


                        string apiResponse = await response.Content.ReadAsStringAsync();
                        uid = ExtractUidFromJson(apiResponse);

                        retorno.message = uid;
                        #endregion

                        #region Salvar no Relacionamento Dashboard e Asset                       
                        var respgrafana = JsonConvert.DeserializeObject<ResponseGrafanaDashboard>(apiResponse);

                        if (respgrafana.status == "name-exists")
                        {
                            retorno.success = false;

                        }
                        else
                        {
                            var dash = new Models.Entities.Dashboard();

                            dash.grafanaCode = respgrafana.url;
                            dash.name = respgrafana.slug;

                            dash.createdDate = DateTime.Now;
                            dash.createdBy = User.Identity.Name;

                            if (grafanas.AssetId == 0)
                            {
                                dash.AssetId = null;
                                dash.nameAsset = "home";

                            }
                            else
                            {
                                dash.AssetId = grafanas.AssetId;
                                dash.nameAsset = _context.Asset.Where(p => p.id == grafanas.AssetId).Select(o => o.name).FirstOrDefault();

                            }

                            _context.Dashboards.Add(dash);
                            await _context.SaveChangesAsync();

                            retorno.data = respgrafana.uid;
                            retorno.success = true;
                        }


                        #endregion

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
            catch (Exception ex)
            {
                retorno.success = false;
                retorno.message = ex.Message;
                //Common.ExceptionLogTxt(ex, "PostDashboard");
            }

            return retorno;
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
        public HtmlString StructureUL(List<Asset> assets)
        {
            StringBuilder htmlBuilder = new StringBuilder();

            foreach (var asset in assets)
            {
                string newUl = "ul" + asset.idAsset;
                if (AsParent(asset.idAsset)) // Assuming AsParent is a method that returns a boolean
                {
                    htmlBuilder.Append("<span style=\"display:inline-flex;\">");
                    htmlBuilder.Append($"<a data-bs-target=\"#pagesCollapseAssets\" aria-expanded=\"false\" aria-controls=\"pagesCollapseError\" href=\"{Url.Action("Details", "AssetDashboard", new { id = asset.id })}\">{asset.name}</a> |");
                    htmlBuilder.Append("<div class=\"sb-nav-link-icon\"></div>");
                    htmlBuilder.Append("<div onclick=\"loadLi2(" + asset.idAsset + ",'#" + newUl + "');\" class=\"sb-sidenav-collapse-arrow\">");
                    htmlBuilder.Append("<i class=\"fas fa-angle-down\"></i>");
                    htmlBuilder.Append("</div></a></span>");
                    htmlBuilder.Append("<div class=\"collapse\" id=\"collapseLayouts" + asset.idAsset + "\" aria-labelledby=\"headingOne\">");
                    htmlBuilder.Append("<nav class=\"sb-sidenav-menu-nested nav\" id=\"" + newUl + "\"></nav></div>");
                }
                else
                {
                    htmlBuilder.Append($"<a asp-controller=\"AssetDashboard\" asp-action=\"Details\" asp-route-id=\"{asset.idAsset}\">{asset.name}</a> |");
                }
                htmlBuilder.Append("<br/>");
            }

            return new HtmlString(htmlBuilder.ToString());
        }
        [HttpGet("GetRoot")]
        public async Task<string> GetRoot()
        {
            string retorno = string.Empty;
            try
            {
                var assets = await _context.Asset.ToListAsync();
                retorno = StructureUL(assets).ToString();
            }
            catch (Exception ex)
            {
                retorno = ex.Message;
            }
            return retorno;

        }
        public bool AsParent(int assetId)
        {
            bool retorno = false;
            var assets = _context.Asset.Where(a => a.idAsset == assetId).ToList();
            if (assets.Count > 0)
            {
                retorno = true;
            }
            return retorno;
        }
    }
}