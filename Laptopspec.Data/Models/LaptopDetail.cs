using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Laptopspec.Data.Models
{
    public class LaptopDetail
    {
        [Key]
        public int LaptopId { get; set; }
        public string LaptopName { get; set; }
        public string Brand { get; set; }
        public string Processor { get; set; }
        public string Ram { get; set; }
        public string DisplaySize{ get; set; }
        public string Ssd { get; set; }
        public int UsbPort { get; set; }
        public int HdmiPort { get; set; }
        public string Os { get; set; }
        public string Camera { get; set; }
        public string Speaker { get; set; }
        public string GraphicsCard { get; set; }
        public string Weight { get; set; }
        public string Wifi { get; set; }
        public string Ethernet { get; set; }
        public string Headphone { get; set; }
        public string Battery { get; set; }
        public string BatteryType { get; set; }
        public string BatteryBackup { get; set; }
        public string ProcessorSpeed { get; set; }
        public string ProcessorCores { get; set; }
        public string Cache { get; set; }
        public string Bluetooth { get; set; }
        public string DisplayType { get; set; }
        public string Resolution { get; set; }
        public string RefreshRate { get; set; }
        public int Price { get; set; }
        public string Image { get; set; }
    }
}
