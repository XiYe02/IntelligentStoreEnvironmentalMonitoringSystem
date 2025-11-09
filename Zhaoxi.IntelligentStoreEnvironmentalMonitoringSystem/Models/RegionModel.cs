using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zhaoxi.IntelligentStoreEnvironmentalMonitoringSystem.Models
{
    //区域信息类
    public class RegionModel
    {
        public int RegionNo { get; set; }//区域编号
        public string RegionName { get; set; }//区域名称
        public int State {  get; set; }//区域状态
        public ushort StateAddr { get; set; } //区域状态地址
        public List<DeviceModel> RegionDevices { get; set; } //区域设备列表
    }
}
