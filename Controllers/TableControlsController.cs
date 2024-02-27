using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TsaEnergy.Data;
using TsaEnergy.Models.Entities;

namespace TsaEnergy.Controllers
{
    public class TableControlsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TableControlsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TableControls
        public async Task<IActionResult> Index()
        {
            return View(await _context.TableControls.ToListAsync());
        }

        // GET: TableControls/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tableControl = await _context.TableControls
                .FirstOrDefaultAsync(m => m.id == id);
            if (tableControl == null)
            {
                return NotFound();
            }

            return View(tableControl);
        }

        // GET: TableControls/Create
        public IActionResult Create()
        {
            //var OpcDaItemData = _context.OpcDaItem.ToList();

            var opcDaData = _context.OpcDa.ToList();
            var opcDaSelectList = opcDaData.Select(o => new SelectListItem
            {
                Value = o.id.ToString(), 
                Text = o.opcDaTypeName
            });

            ViewData["OpcDaSelectList"] = opcDaSelectList;
            return View();
        }

        // POST: TableControls/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NameTable,NameColumnsX,NameColumnsY,id,tagName,typeGraph")] TableControl tableControl)
        {
            if (ModelState.IsValid)
            {
                tableControl.NameColumnsX = "ts";
                tableControl.NameColumnsY = "price";
                _context.Add(tableControl);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tableControl);
        }

        // GET: TableControls/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tableControl = await _context.TableControls.FindAsync(id);
            if (tableControl == null)
            {
                return NotFound();
            }
            return View(tableControl);
        }

        // POST: TableControls/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("NameTable,NameColumnsX,NameColumnsY,id,tagName,typeGraph")] TableControl tableControl)
        {
            if (id != tableControl.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    tableControl.NameColumnsX = "ts";
                    tableControl.NameColumnsY = "price";
                    _context.Update(tableControl);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TableControlExists(tableControl.id))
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
            return View(tableControl);
        }

        // GET: TableControls/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tableControl = await _context.TableControls
                .FirstOrDefaultAsync(m => m.id == id);
            if (tableControl == null)
            {
                return NotFound();
            }

            return View(tableControl);
        }

        // POST: TableControls/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tableControl = await _context.TableControls.FindAsync(id);
            _context.TableControls.Remove(tableControl);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TableControlExists(int id)
        {
            return _context.TableControls.Any(e => e.id == id);
        }
    }
}
