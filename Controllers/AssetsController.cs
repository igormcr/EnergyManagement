using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TsaEnergy.Data;
using TsaEnergy.Models.Entities;

namespace TsaEnergy.Controllers
{
    public class AssetsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AssetsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Assets
        public async Task<IActionResult> Index()
        {
            return View(await _context.Asset.ToListAsync());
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
            return View();
        }

        // POST: Assets/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("idAsset,name,AssetType,shortName")] Asset asset)
        {
            asset.createdDate = DateTime.Now;
            asset.modifiedBy = User.Identity.Name.ToString();
            asset.createdBy= User.Identity.Name.ToString();
            _context.Add(asset);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            
            //return View(asset);
        }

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
            return View(asset);
        }

        // POST: Assets/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("idAsset,name,AssetType,shortName")] Asset asset)
        {
            if (id != asset.idAsset)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(asset);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AssetExists(asset.idAsset))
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
            return View(asset);
        }

        // GET: Assets/Delete/5
        public async Task<IActionResult> Delete(int? id)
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

        // POST: Assets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var asset = await _context.Asset.FindAsync(id);
            if (asset != null)
            {
                _context.Asset.Remove(asset);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AssetExists(int id)
        {
            return _context.Asset.Any(e => e.idAsset == id);
        }
        [HttpGet("GetRoot")]
        public async Task<IActionResult> GetRoot()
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
            return Ok(retorno);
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
        public HtmlString StructureUL(List<Asset> assets)
        {
            StringBuilder htmlBuilder = new StringBuilder();

            foreach (var asset in assets)
            {
                string newUl = "ul" + asset.idAsset;
                if (AsParent(asset.idAsset)) // Assuming AsParent is a method that returns a boolean
                {
                    htmlBuilder.Append("<span style=\"display:inline-flex;\">");
                    htmlBuilder.Append($"<a data-bs-target=\"#pagesCollapseAssets\" aria-expanded=\"false\" aria-controls=\"pagesCollapseError\" href=\"{Url.Action("Details", "AssetDashboard", new { id = asset.idAsset })}\">{asset.name}</a> |");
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
    }
}

