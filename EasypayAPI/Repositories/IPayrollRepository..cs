using EasypayAPI.Models;

namespace EasypayAPI.Repositories
{
    public interface IPayrollRepository
    {
        Task<Payroll?> GetByIdAsync(int id);

        Task<Payroll?> GetByEmployeeMonthYearAsync(
            int employeeId, int month, int year);

        Task AddAsync(Payroll payroll);

        Task SaveAsync();
    }
}