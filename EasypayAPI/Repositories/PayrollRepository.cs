using EasypayAPI.Data;
using EasypayAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EasypayAPI.Repositories
{
    public class PayrollRepository : IPayrollRepository
    {
        private readonly EasypayDbContext _context;

        public PayrollRepository(EasypayDbContext context)
        {
            _context = context;
        }

        public async Task<Payroll?> GetByIdAsync(int id)
        {
            return await _context.Payrolls.FindAsync(id);
        }

        public async Task<Payroll?> GetByEmployeeMonthYearAsync(
            int employeeId, int month, int year)
        {
            return await _context.Payrolls
                .FirstOrDefaultAsync(p =>
                    p.EmployeeId == employeeId
                    && p.Month == month
                    && p.Year == year);
        }

        public async Task AddAsync(Payroll payroll)
        {
            await _context.Payrolls.AddAsync(payroll);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
