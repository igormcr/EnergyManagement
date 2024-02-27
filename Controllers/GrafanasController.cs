using System.Net.Http.Headers;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using RestSharp;
using TsaEnergy.Data;
using TsaEnergy.Models;
using TsaEnergy.Models.Entities;

namespace TsaEnergy.Controllers
{
    public class GrafanasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GrafanasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Grafanas
        public async Task<IActionResult> Index()
        {
            return View(await _context.Grafana.ToListAsync());
        }

        // GET: Grafanas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var grafana = await _context.Grafana
                .FirstOrDefaultAsync(m => m.id == id);
            if (grafana == null)
            {
                return NotFound();
            }

            return View(grafana);
        }

        // GET: Grafanas/Create
        public IActionResult Create()
        {
            ViewData["AssetId"] = new SelectList(_context.Asset, "id", "name");
            return View();
        }

        // POST: Grafanas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("id,uid,title,editable,graphTooltip,refresh,schemaVersion,version,AssetId")] Grafanas grafana)
        {
            if (ModelState.IsValid)
            {
                try
                {
                   
                    grafana.createdDate = DateTime.Now;
                    grafana.createdBy = User.Identity.Name;
                    grafana.style = "light";
                    grafana.timezone = "browser";
                    grafana.editable = true;

                    var response = await PostDashboard(grafana);
                    //salvando o uid
                    grafana.uid = response.data;

                    if (response.success == false)
                    {
                        ViewData["msg"] = "<p>Painel já existe no Servidor, entre em contato com o suporte!</p>";
                        
                    }
                    else
                    {
                        if (grafana.AssetId == 0)
                        {
                            grafana.AssetId = null;
                        }
                        _context.Add(grafana);
                        await _context.SaveChangesAsync();
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch (Exception ex)
                {
                    //Common.ExceptionLogTxt(ex, "CreateDashboard");
                }

            }
            else
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => new { x.Key, x.Value.Errors })
                    .ToArray();
            }
            
            return View(grafana);
            
        }

        // GET: Grafanas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            ViewData["AssetId"] = new SelectList(_context.Asset, "id", "name");
            if (id == null)
            {
                return NotFound();
            }

            var grafana = await _context.Grafana.FindAsync(id);
            if (grafana == null)
            {
                return NotFound();
            }
            return View(grafana);
        }

        // POST: Grafanas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,uid,title,editable,graphTooltip,refresh,schemaVersion,version,AssetId")] Grafanas grafana)
        {
            if (id != grafana.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(grafana);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GrafanaExists(grafana.id))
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
            return View(grafana);
        }

        // GET: Grafanas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var grafana = await _context.Grafana
                .FirstOrDefaultAsync(m => m.id == id);
            if (grafana == null)
            {
                return NotFound();
            }

            return View(grafana);
        }

        // POST: Grafanas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var grafana = await _context.Grafana.FindAsync(id);
            
            #region Delete Painels do dashboard
            var painels = await _context.PanelsGrafana.Where(p => p.GrafanaId == id).ToListAsync();

            foreach (var panel in painels)
            {
                _context.PanelsGrafana.Remove(panel);
                await _context.SaveChangesAsync();
            }

            #endregion

            #region Grafana Delete Dashboard RestAPI
            try
            {
                var url = await _context.SystemParameters.Where(o => o.name == "grafana").FirstOrDefaultAsync();

                var url_split = url.data.Split(',');

                var uidDashboard = _context.Dashboards.Where(p => p.nameAsset == grafana.title).Select(p => p.grafanaCode).FirstOrDefault();

                //Caso não tenha no vinculo remove apenas no Banco
                if (uidDashboard == null)
                {
                    ViewData["msg"] = "<p> Painel sem Vinculo com Ativo!</p>";
                    _context.Grafana.Remove(grafana);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }

                var uid = uidDashboard.Split("/");

                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.DeleteAsync(url_split[0] + "uid/" + uid[3]))
                    {
                        string apiResponse = await response.Content.ReadAsStringAsync();
                        ViewData["msg"] = "<p> Exclusão no Servidor do Grafana!</p>";
                    }
                }
                
                #region Remove tabela Dashboard
                var dashboard = await _context.Dashboards.Where(p => p.AssetId == grafana.AssetId).FirstAsync();
                _context.Dashboards.Remove(dashboard);
                await _context.SaveChangesAsync();
                #endregion

            }
            catch (Exception ex)
            {
                //Common.ExceptionLogTxt(ex, "DeleteDashboard");
            }

            #endregion

           
            //Remove in Banco de Dados
            _context.Grafana.Remove(grafana);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GrafanaExists(int id)
        {
            return _context.Grafana.Any(e => e.id == id);
        }

        public async Task<MessageCallBack> PostDashboard(Grafanas grafanas)
        {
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
                        retorno.message = apiResponse;                    

                        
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
            catch(Exception ex)
            {
                retorno.success = false;
                retorno.message = ex.Message;
                //Common.ExceptionLogTxt(ex, "PostDashboard");
            }

            return retorno;
        }


    }
}
