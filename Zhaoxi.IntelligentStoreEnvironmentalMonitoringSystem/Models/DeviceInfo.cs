using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zhaoxi.IntelligentStoreEnvironmentalMonitoringSystem.Models
{
    /// <summary>
    /// 设备总信息
    /// </summary>
    public class DeviceInfo
    {
        public int RegionNo { get; set; } //区域编号
        public string DeviceType { get; set; }  //设备类型
        public int DeviceId { get; set; }  //设备编号
        public bool RunState { get; set; }  //运行状态
        public bool IsBreak { get; set; } //是否故障
        public string DataParaName { get; set; }  //数据参数名称
        public string StateAddr { get; set; }  //状态地址
        public string DataAddr { get; set; } //数据地址
        public string BStateAddr { get; set; }//报警状态地址
    }
}
