using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Logistic.Repositories
{
    public class EmployeeRepository : RepositoryBase
    {
        public List<Employee> GetAll()
        {
            using (var context = CreateContext())
            {
                return context.Employee
                    .AsNoTracking()
                    .Include(x => x.Department)
                    .Include(x => x.WageType)
                    .Include(x => x.EmployeeStatus)
                    .OrderBy(x => x.FullName)
                    .ToList();
            }
        }

        public int Save(Employee source)
        {
            using (var context = CreateContext())
            {
                Employee target;

                if (source.EmployeeId == 0)
                {
                    target = new Employee();
                    context.Employee.Add(target);
                }
                else
                {
                    target = context.Employee.First(x => x.EmployeeId == source.EmployeeId);
                }

                target.EmployeeNumber = source.EmployeeNumber;
                target.FullName = source.FullName;
                target.PositionTitle = source.PositionTitle;
                target.DepartmentId = source.DepartmentId;
                target.WageTypeId = source.WageTypeId;
                target.HourlyRate = source.HourlyRate;
                target.SalaryAmount = source.SalaryAmount;
                target.EmployeeStatusId = source.EmployeeStatusId;
                target.HireDate = source.HireDate == default(System.DateTime)
                    ? System.DateTime.Today
                    : source.HireDate;
                target.DismissalDate = source.DismissalDate;
                target.Phone = source.Phone;
                target.Email = source.Email;

                context.SaveChanges();
                return target.EmployeeId;
            }
        }

        public void Delete(int id)
        {
            using (var context = CreateContext())
            {
                var entity = context.Employee.FirstOrDefault(x => x.EmployeeId == id);
                if (entity != null)
                {
                    context.Employee.Remove(entity);
                    context.SaveChanges();
                }
            }
        }
    }
}
