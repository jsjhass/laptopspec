using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Laptopspec.Data.Models;

namespace Laptopspec.Data.Repository
{
    public interface ILaptopDetailRepository
    {
        public IEnumerable<LaptopDetail> GetData();
        public LaptopDetail GetDataById(int id);
        public IEnumerable<LaptopDetail> GetDataByBrand(string brand);
        public IEnumerable<LaptopDetail> GetDataByLaptopName(string laptopname);
        public void InsertData(LaptopDetail laptop);
        public void DeleteData(int id);
        public void SaveData();
    }
}
