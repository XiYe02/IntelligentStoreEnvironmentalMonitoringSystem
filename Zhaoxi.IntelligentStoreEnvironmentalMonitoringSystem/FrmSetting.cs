using Newtonsoft.Json;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Zhaoxi.IntelligentStoreEnvironmentalMonitoringSystem.Models;
using Zhaoxi.IntelligentStoreEnvironmentalMonitoringSystem.Utility;

namespace Zhaoxi.IntelligentStoreEnvironmentalMonitoringSystem
{
    public partial class FrmSetting : UIForm
    {
        public FrmSetting()
        {
            InitializeComponent();
        }

        CommunicationSet comSet = null;
        List<ConditionSet> oldSets=null;
        private void FrmSetting_Load(object sender, EventArgs e)
        {
            //通信设置加载
             if(SysHelper.communicate!=null)
            {
                comSet = SysHelper.communicate;
                txtIP.Text = comSet.IpAddr;
                txtPort.Text = comSet.Port.ToString();
            }
             else
            {
                txtIP.Text = "127.0.0.1";
                txtPort.Text = "502";
            }

            if (SysHelper.RegionNos.Count > 0) { 
                foreach(int no in SysHelper.RegionNos)
                {
                    cboRegions.Items.Add(no);
                }
                cboRegions.SelectedIndex = 0;
            }
            if(SysHelper.conditionSets.Count>0)
            {
                oldSets = new List<ConditionSet>();
                SysHelper.conditionSets.ForEach(cs=>oldSets.Add(new ConditionSet()
                {
                    RegionNo = cs.RegionNo,
                    Condition_T = new ConditionInfo() { MinValue = cs.Condition_T.MinValue, MaxValue = cs.Condition_T.MaxValue },
                    Condition_H = new ConditionInfo() { MinValue = cs.Condition_H.MinValue, MaxValue = cs.Condition_H.MaxValue }
                }
              ));
            }
        }

        /// <summary>
        /// 下拉框选择事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cboRegions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (SysHelper.conditionSets.Count > 0)
            {
                ConditionSet conset1 = SysHelper.conditionSets.Find(cs => cs.RegionNo.ToString() == cboRegions.SelectedItem.ToString());//获取当前选择的区域的条件设置
                dudMin_T.Value = conset1.Condition_T.MinValue;
                dudMax_T.Value = conset1.Condition_T.MaxValue;
                iudMin_H.Value = (int)conset1.Condition_H.MinValue;
                iudMax_H.Value = (int)conset1.Condition_H.MaxValue;
                
            }
        }

        private void btnConnSave_Click(object sender, EventArgs e)
        {
             string ip=txtIP.Text;
            int port=int.Parse(txtPort.Text);
            if (!string.IsNullOrEmpty(ip)&&port>0&&comSet!=null) {
                if (ip == comSet.IpAddr && port == comSet.Port) {
                    lblErrMsg.Text = "通信设置没有修改！";
                    lblErrMsg.ForeColor = Color.Red;
                    return;
                }
            }
            comSet = new CommunicationSet()
            {
                IpAddr = ip,
                Port = port
            };
            List<string> list = new List<string>();
            list.Add("IP:" + comSet.IpAddr);
            list.Add("Port:" + comSet.Port);
            string path = @"ConfigFiles\ConnSet.txt";
            File.WriteAllLines(path, list);//写入文件
            SysHelper.communicate = comSet;
            lblErrMsg.Text = "通信设置保存成功！";
            lblErrMsg.ForeColor = Color.Orange;
            SysHelper.isConnUpdated = true;
        }


        /// <summary>
        /// 检测条件保存
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnConditionSave_Click(object sender, EventArgs e)
        {
            var conditionSets = SysHelper.conditionSets;
            bool isUpdated = false;
            for (int i = 0; i < conditionSets.Count; i++)
            {
                if (conditionSets[i].RegionNo == oldSets[i].RegionNo)
                {
                   if( (conditionSets[i].Condition_T.MinValue!= oldSets[i].Condition_T.MinValue)|| (conditionSets[i].Condition_T.MaxValue != oldSets[i].Condition_T.MaxValue)||(conditionSets[i].Condition_H.MinValue != oldSets[i].Condition_H.MinValue)|| (conditionSets[i].Condition_H.MaxValue != oldSets[i].Condition_H.MaxValue))
                    {
                        isUpdated = true;
                    }
                }
            }
            if(!isUpdated)
            {
                lblErrMsg.Text = "检测条件没有修改！";
                lblErrMsg.ForeColor = Color.Red;
                return;
            }
            else
            {
                string json = JsonConvert.SerializeObject(conditionSets);
                if(json.Length>0)
                {
                    string path = @"ConfigFiles\ConditionSets.json";
                    File.WriteAllText(path, json);//写入文件
                    lblErrMsg.Text = "检测条件设置保存成功！";
                    lblErrMsg.ForeColor = Color.Orange;
                    SysHelper.isConditionUpdated = true;
                }
            }
        }

        private void dudMin_T_ValueChanged(object sender, double value)
        {
            int regionNo = int.Parse(cboRegions.Text);
           ConditionInfo con_T=  SysHelper.conditionSets.Find(cs => cs.RegionNo == regionNo).Condition_T;
            con_T.MinValue = dudMin_T.Value;
        }

        private void dudMax_T_ValueChanged(object sender, double value)
        {
            int regionNo = int.Parse(cboRegions.Text);
            ConditionInfo con_T = SysHelper.conditionSets.Find(cs => cs.RegionNo == regionNo).Condition_T;
            con_T.MaxValue = dudMax_T.Value;
        }

        private void iudMin_H_ValueChanged(object sender, int value)
        {
            int regionNo = int.Parse(cboRegions.Text);
            ConditionInfo con_H = SysHelper.conditionSets.Find(cs => cs.RegionNo == regionNo).Condition_H;
            con_H.MinValue = iudMin_H.Value;
        }

        private void iudMax_H_ValueChanged(object sender, int value)
        {
            int regionNo = int.Parse(cboRegions.Text);
            ConditionInfo con_H = SysHelper.conditionSets.Find(cs => cs.RegionNo == regionNo).Condition_H;
            con_H.MaxValue = iudMax_H.Value;
        }
    }
}
