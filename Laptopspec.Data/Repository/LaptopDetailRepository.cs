using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Laptopspec.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Laptopspec.Data.Repository
{
    public class LaptopDetailRepository:ILaptopDetailRepository
    {
        private LaptopspecContext context;
        private DbSet<LaptopDetail> db;
        public LaptopDetailRepository(LaptopspecContext context)
        {
            this.context = context;
            db = context.Set<LaptopDetail>();
        }
        public IEnumerable<LaptopDetail> GetData()
        {
            var d = context.LaptopDetail;
            return d;
        }
        public LaptopDetail GetDataById(int id)
        {
            var d = context.LaptopDetail.Find(id);
            return d;
        }
        public IEnumerable<LaptopDetail> GetDataByBrand(string brand)
        {
            var d = context.LaptopDetail.Where(m => m.Brand.Equals(brand));
            return d;
        }
        public IEnumerable<LaptopDetail> GetDataByLaptopName(string laptopname)
        {
            var d = context.LaptopDetail.Where(m => m.LaptopName.Contains(laptopname));
            return d;
        }
        public void InsertData(LaptopDetail laptop)
        {
            context.LaptopDetail.Add(laptop);
        }
        public void DeleteData(int id)
        {
            var a = context.LaptopDetail.Find(id);
            context.LaptopDetail.Remove(a);
        }
        public void SaveData()
        {
            context.SaveChanges();
        }
    }
}
