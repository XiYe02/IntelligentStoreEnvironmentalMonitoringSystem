using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zhaoxi.IntelligentStoreEnvironmentalMonitoringSystem.Models
{
    /// <summary>
    /// 设备信息类
    /// </summary>
    public class DeviceModel
    {
        public string DeviceType {  get; set; } //设备类型
        public int RegionNo {  get; set; } //区域编号
        public int TotalCount {  get; set; } //设备总数
        public int RunCount {  get; set; } //运行设备数
        public int StopCount {  get; set; } //停止设备数

        public List<DeviceInfo> DevList { get; set; } //设备列表

    }
}
