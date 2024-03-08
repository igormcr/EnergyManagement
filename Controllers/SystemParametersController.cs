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
    public class SystemParametersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SystemParametersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: SystemParameters
        public async Task<IActionResult> Index()
        {
            return View(await _context.SystemParameters.ToListAsync());
        }

        // GET: SystemParameters/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var systemParameters = await _context.SystemParameters
                .FirstOrDefaultAsync(m => m.id == id);
            if (systemParameters == null)
            {
                return NotFound();
            }

            return View(systemParameters);
        }

        // GET: SystemParameters/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: SystemParameters/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("name,data,description,id")] SystemParameters systemParameters)
        {
            if (ModelState.IsValid)
            {
                _context.Add(systemParameters);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(systemParameters);
        }

        // GET: SystemParameters/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var systemParameters = await _context.SystemParameters.FindAsync(id);
            if (systemParameters == null)
            {
                return NotFound();
            }
            return View(systemParameters);
        }

        // POST: SystemParameters/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("name,data,description,id")] SystemParameters systemParameters)
        {
            systemParameters.createdBy = User.Identity.Name;
            if (id != systemParameters.id)
            {
                return NotFound();
            }

            //if (ModelState.IsValid)
            //{
                try
                {
                    _context.Update(systemParameters);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SystemParametersExists(systemParameters.id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            //}
            return View(systemParameters);
        }

        // GET: SystemParameters/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var systemParameters = await _context.SystemParameters
                .FirstOrDefaultAsync(m => m.id == id);
            if (systemParameters == null)
            {
                return NotFound();
            }

            return View(systemParameters);
        }

        // POST: SystemParameters/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var systemParameters = await _context.SystemParameters.FindAsync(id);
            if (systemParameters != null)
            {
                _context.SystemParameters.Remove(systemParameters);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SystemParametersExists(int id)
        {
            return _context.SystemParameters.Any(e => e.id == id);
        }
    }
}
