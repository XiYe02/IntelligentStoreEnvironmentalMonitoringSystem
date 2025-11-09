using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zhaoxi.IntelligentStoreEnvironmentalMonitoringSystem.Models
{
    //设备组统计类
    public class DeviceStatModel
    {
        public string DeiveType {  get; set; }
        public int TotalCount {  get; set; }
        public int RunCount {  get; set; }
        public int StopCount {  get; set; }
        public int BreakCount {  get; set; }
    }
}
