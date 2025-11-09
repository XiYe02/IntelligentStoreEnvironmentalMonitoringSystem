using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zhaoxi.IntelligentStoreEnvironmentalMonitoringSystem.Models;

namespace Zhaoxi.IntelligentStoreEnvironmentalMonitoringSystem.Utility
{
    public class SysHelper
    {
        //通信连接设置对象
        public static CommunicationSet communicate = null;
        //检测条件设置列表
        public static List<ConditionSet> conditionSets= new List<ConditionSet>();

        public static List<int> RegionNos= new List<int>();

        public static bool isConnUpdated = false;//是否修改了通信设置
        public static bool isConditionUpdated = false;//是否修改了检测条件
    }
}
