using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zhaoxi.IntelligentStoreEnvironmentalMonitoringSystem.Models
{
    /// <summary>
    /// 主要用于关联ConditionInfo.cs和ConditionSets.json
    /// </summary>
    public class ConditionSet
    {
        public int RegionNo {  get; set; }
        public ConditionInfo Condition_T {  get; set; }
        public ConditionInfo Condition_H {  get; set; }
    }
}
