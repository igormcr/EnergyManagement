using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TsaEnergy.Data;
using TsaEnergy.Models;
using TsaEnergy.Models.Entities;
using Dashboard = TsaEnergy.Models.Entities.Dashboard;

namespace TsaEnergy.Controllers
{
    public class DashboardsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Dashboards
        public async Task<IActionResult> Index()
        {
            return View(await _context.Dashboards.ToListAsync());
        }

        // GET: Dashboards/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dashboard = await _context.Dashboards
                .FirstOrDefaultAsync(m => m.id == id);
            if (dashboard == null)
            {
                return NotFound();
            }

            return View(dashboard);
        }

        // GET: Dashboards/Create
        public IActionResult Create()
        {
            ViewData["AssetId"] = new SelectList(_context.Asset, "id", "name");
            return View();
        }

        // POST: Dashboards/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("name,nameAsset,grafanaCode,id")] Dashboard dashboard)
        {
            if (ModelState.IsValid)
            {
                if (dashboard.grafanaCode != null)
                {
                    var userId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    dashboard.createdDate = DateTime.Now;
                    dashboard.createdBy = userId;
                    dashboard.AssetId = Convert.ToInt32(dashboard.nameAsset);
                    dashboard.nameAsset = _context.Asset.Where(g => g.id == Convert.ToInt32(dashboard.nameAsset)).Select(p => p.name).First();

                    var _name = dashboard.nameAsset.ToLower().Replace(" ", "-");
                    dashboard.name = _name;

                    var _code = "/grafana/d/" + dashboard.grafanaCode + "/" + dashboard.name;
                    dashboard.grafanaCode = _code;

                    _context.Add(dashboard);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    if (dashboard.name == null)
                        ModelState.AddModelError("name", "Informe o nome do dashboard!");
                    if (dashboard.grafanaCode == null)
                        ModelState.AddModelError("grafanaCode", "Informe o código do Grafana!");
                }
            }
            return View(dashboard);
        }

        // GET: Dashboards/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            ViewData["AssetId"] = new SelectList(_context.Asset, "id", "name");
            if (id == null)
            {
                return NotFound();
            }

            var dashboard = await _context.Dashboards.FindAsync(id);
            if (dashboard == null)
            {
                return NotFound();
            }
            return View(dashboard);
        }

        // POST: Dashboards/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("name,nameAsset,grafanaCode,id")] Dashboard dashboard)
        {
            if (id != dashboard.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                if (dashboard.name != null && dashboard.grafanaCode != null)
                {
                    try
                    {
                        _context.Update(dashboard);
                        await _context.SaveChangesAsync();
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!DashboardExists(dashboard.id))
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
                else
                {
                    if (dashboard.name == null)
                        ModelState.AddModelError("name", "Informe o nome do dashboard!");
                    if (dashboard.grafanaCode == null)
                        ModelState.AddModelError("grafanaCode", "Informe o código do grafana!");
                }
            }
            return View(dashboard);
        }

        // GET: Dashboards/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dashboard = await _context.Dashboards
                .FirstOrDefaultAsync(m => m.id == id);
            if (dashboard == null)
            {
                return NotFound();
            }

            return View(dashboard);
        }

        // POST: Dashboards/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dashboard = await _context.Dashboards.FindAsync(id);
            _context.Dashboards.Remove(dashboard);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DashboardExists(int id)
        {
            return _context.Dashboards.Any(e => e.id == id);
        }

        public async Task<IActionResult> DeleteServerGrafana(int? id)
        {
            var dash = await _context.Dashboards.FindAsync(id);
            var grafana = await _context.Grafana.Where(p => p.AssetId == dash.AssetId).FirstAsync();

            #region Delete Painels do dashboard
            var painels = await _context.PanelsGrafana.Where(p => p.GrafanaId == grafana.id).ToListAsync();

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

                var uid = dash.grafanaCode.Split("/");

                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.DeleteAsync(url_split[0] + "uid/" + uid[3]))
                    {
                        string apiResponse = await response.Content.ReadAsStringAsync();

                    }
                }

            }
            catch (Exception ex)
            {
                //Common.ExceptionLogTxt(ex, "DeleteDashboard");
            }

            #endregion


            //Remove do Dashboard
            _context.Dashboards.Remove(dash);
            await _context.SaveChangesAsync();

            //Remove do Grafana
            _context.Grafana.Remove(grafana);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
