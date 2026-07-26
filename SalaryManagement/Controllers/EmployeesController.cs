
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalaryManagement.Models;
using SalaryManagement.Data;
using System.Reflection.Metadata.Ecma335;

public class EmployeesController : Controller
{
    private readonly AppDbContext _context;

    public EmployeesController(AppDbContext context)
    {
        _context = context;

    }

    // GET: EMPLOYEES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Employees.ToListAsync());
    }

    // GET: EMPLOYEES/Details/5
    public async Task<IActionResult> Details(int? employeeid)
    {
        if (employeeid == null)
        {
            return NotFound();
        }

        var employee = await _context.Employees
            .FirstOrDefaultAsync(m => m.EmployeeID == employeeid);
        if (employee == null)
        {
            return NotFound();
        }

        return View(employee);
    }

    // GET: EMPLOYEES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: EMPLOYEES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EmployeeID,Name,LastName,Email,HireDate,AccountNumber,TaxNumber,isActive,DepartmentID,Department,PositionID,Position,Attendances,LeaveRequests,Payrolls,Benefits,AuditLogs,SalarySlips,Deductions")] Employee employee)
    {
        if (ModelState.IsValid)
        {
            _context.Add(employee);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(employee);
    }

    // GET: EMPLOYEES/Edit/5
    public async Task<IActionResult> Edit(int? employeeid)
    {
        if (employeeid == null)
        {
            return NotFound();
        }

        var employee = await _context.Employees.FindAsync(employeeid);
        if (employee == null)
        {
            return NotFound();
        }
        return View(employee);
    }

    // POST: EMPLOYEES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? employeeid, [Bind("EmployeeID,Name,LastName,Email,HireDate,AccountNumber,TaxNumber,isActive,DepartmentID,Department,PositionID,Position,Attendances,LeaveRequests,Payrolls,Benefits,AuditLogs,SalarySlips,Deductions")] Employee employee)
    {
        if (employeeid != employee.EmployeeID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(employee);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmployeeExists(employee.EmployeeID))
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
        return View(employee);
    }

    // GET: EMPLOYEES/Delete/5
    public async Task<IActionResult> Delete(int? employeeid)
    {
        if (employeeid == null)
        {
            return NotFound();
        }

        var employee = await _context.Employees
            .FirstOrDefaultAsync(m => m.EmployeeID == employeeid);
        if (employee == null)
        {
            return NotFound();
        }

        return View(employee);
    }

    // POST: EMPLOYEES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? employeeid)
    {
        var employee = await _context.Employees.FindAsync(employeeid);
        if (employee != null)
        {
            _context.Employees.Remove(employee);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool EmployeeExists(int? employeeid)
    {
        return _context.Employees.Any(e => e.EmployeeID == employeeid);
    }



    // Methods for functionality 
    // Search employees
    public async Task<IActionResult> Search(string searchTerm)
    {
        var employees = await _context.Employees 
            .Where(e => e.Name.Contains(searchTerm) || e.LastName.Contains(searchTerm) || e.Email.Contains(searchTerm))
            .ToListAsync();

        return View("Index", employees);
      
    }

    // View leave history
    public async Task<IActionResult> LeaveHistory(int? employeeid)
    {

       if ( employeeid == null)
       {
            return NotFound();
       } 

       var employee = await _context.Employees
            .Include(e => e.LeaveRequests)
            .FirstOrDefaultAsync(m => m.EmployeeID == employeeid);
        if (employee == null)
        {
            return NotFound();
        }
        return View(employee.LeaveRequests);
    }


    // method to view payroll history 
    // View payroll history
    public async Task<IActionResult> PayrollHistory(int? employeeid)
    {
        if (employeeid == null)
        {
            return NotFound();
        }

        var employee = await _context.Employees
            .Include(e => e.Payrolls)
            .FirstOrDefaultAsync(m => m.EmployeeID == employeeid);
        if (employee == null)
        {
            return NotFound();
        }
        return View(employee.Payrolls);
    }


    // Archive employee 
    // use  garbage collection to archive employee
    public async Task<IActionResult> Archive(int? employeeid)
    {
        if (employeeid == null)
        {
            return NotFound();
        }

        var employee = await _context.Employees.FindAsync(employeeid);
        if (employee == null)
        {
            return NotFound();
        }


        // Goal : set a flag indicating the employee is archived

        employee.isActive = false; 

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }




}
