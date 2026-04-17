using System.Collections.Generic;
using System.Linq;

namespace Logistic.Repositories
{
    public class SupplierRepository : RepositoryBase
    {
        public List<Supplier> GetAll()
        {
            using (var context = CreateContext())
            {
                return context.Supplier.AsNoTracking().OrderBy(x => x.Name).ToList();
            }
        }

        public int Save(Supplier source)
        {
            using (var context = CreateContext())
            {
                Supplier target;

                if (source.SupplierId == 0)
                {
                    target = new Supplier();
                    context.Supplier.Add(target);
                }
                else
                {
                    target = context.Supplier.First(x => x.SupplierId == source.SupplierId);
                }

                target.TIN = source.TIN;
                target.Name = source.Name;
                target.ContactPerson = source.ContactPerson;
                target.Phone = source.Phone;
                target.Email = source.Email;
                target.Address = source.Address;
                target.ReliabilityRating = source.ReliabilityRating;
                target.PaymentTerms = source.PaymentTerms;
                target.MinimumOrderAmount = source.MinimumOrderAmount;
                target.DiscountPercent = source.DiscountPercent;
                target.IsActive = source.IsActive;

                context.SaveChanges();
                return target.SupplierId;
            }
        }

        public void Delete(int id)
        {
            using (var context = CreateContext())
            {
                var entity = context.Supplier.FirstOrDefault(x => x.SupplierId == id);
                if (entity != null)
                {
                    context.Supplier.Remove(entity);
                    context.SaveChanges();
                }
            }
        }
    }
}
