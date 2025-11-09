using Modbus.Device;
using Newtonsoft.Json;
using Sunny.UI;
using Sunny.UI.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using Zhaoxi.CustControls;
using Zhaoxi.IntelligentStoreEnvironmentalMonitoringSystem.Models;
using Zhaoxi.IntelligentStoreEnvironmentalMonitoringSystem.UControls;
using Zhaoxi.IntelligentStoreEnvironmentalMonitoringSystem.Utility;

namespace Zhaoxi.IntelligentStoreEnvironmentalMonitoringSystem
{
    public partial class FrmMain : UIForm
    {
        public FrmMain()
        {
            InitializeComponent();
        }


        System.Timers.Timer timeTimer;
        System.Timers.Timer readTimer;
        CommunicationSet comSet = null;//通信设置对象
        List<SlaveInfo> slaves = new List<SlaveInfo>();//从站列表
        List<ConditionSet> conditionSets = new List<ConditionSet>();//检测条件列表
        List<RegionModel> regionList = new List<RegionModel>();//区域列表
        List<DeviceInfo> allDevList = new List<DeviceInfo>();//所有设备列表
        List<DeviceStatModel> statList = new List<DeviceStatModel>();//设备统计列表
        RegionModel curRegion = null;//当前区域
        TcpClient tcpClient = null;//客户端实例
        IModbusMaster ipMaster = null;//主站对象
        bool isReading = false;//是否正在读
        bool isWriting = false;//是否正在写
        Dictionary<int, bool> dicDevStates = new Dictionary<int, bool>();//实时状态
        Dictionary<string, decimal> dicDatas = new Dictionary<string, decimal>();//区域实时数据
        Dictionary<int, bool> dicBreakStates = new Dictionary<int, bool>();//设备故障状态
        Dictionary<int, ushort> dicRegionStates = new Dictionary<int, ushort>();//区域状态
        int humidityState = -1;//湿度状态
        /// <summary>
        /// 系统初始化加载
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FrmMain_Load(object sender, EventArgs e)
        {
            //初始化时间
            lblDate.Text = DateTime.Now.ToString("yyyy-MM-dd    HH:mm:ss");
            //定时器的初始化
            {
                timeTimer = new System.Timers.Timer();
                timeTimer.Interval = 1000;
                timeTimer.Elapsed += TimeTimer_Elapsed;
                timeTimer.Start();

                readTimer = new System.Timers.Timer();
                readTimer.Interval = 1000;
                readTimer.Elapsed += ReadTimer_Elapsed;
            }

            //加载通信设置
            LoadCommunication();
            //加载从站信息
            LoadSlaves();
            //加载条件设置
            LoadConditionSets();
            //加载区域信息
            LoadStoreRegions();
            //统计设备总量、初始的运行数、故障数
            StatisticsDeviceCount();
            //初始化图表
            InitBarChartOption();
            //呈现初始的使用率和故障率
            ShowUseAndBreakRate();
            //加载仓库区域列表
            LoadRegionItems();
            //当前区域信息的初始化
            InitCurRegionInfo();
        }



        //加载通信设置
        private void LoadCommunication()
        {
            string path = @"ConfigFiles\ConnSet.txt";
            if (File.Exists(path))
            {
                string[] lines = File.ReadAllLines(path);
                if (lines.Length > 0)
                {
                    string ip = lines[0].Split(":")[1];//IP地址
                    int port = int.Parse(lines[1].Split(":")[1]);//端口号
                    comSet = new CommunicationSet()
                    {
                        IpAddr = ip,
                        Port = port
                    };
                    SysHelper.communicate = comSet;
                }
            }
            if (comSet == null)
            {
                MessageBox.Show("你还未提供通信设置！", "通信提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        //加载从站信息
        private void LoadSlaves()
        {
            string path = @"ConfigFiles\Slaves.json";
            if (File.Exists(path))
            {
                slaves = JsonConvert.DeserializeObject<List<SlaveInfo>>(File.ReadAllText(path));//Json反序列化
                if (slaves.Count == 0)
                {
                    MessageBox.Show("你还未提供从站配置文件！", "加载提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        //加载条件设置
        private void LoadConditionSets()
        {
            string path = @"ConfigFiles\ConditionSets.json";
            if (File.Exists(path))
            {
                conditionSets = JsonConvert.DeserializeObject<List<ConditionSet>>(File.ReadAllText(path));//Json反序列化
                if (conditionSets.Count == 0)
                {
                    MessageBox.Show("你还未提供条件配置文件！", "加载提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    SysHelper.conditionSets = conditionSets;
                }
            }
        }

        //加载区域信息
        private void LoadStoreRegions()
        {
            string path = @"ConfigFiles\StoreRegions.xml";
            if (File.Exists(path))
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(path);
                XmlElement root = doc.DocumentElement;//根
                if (root != null)
                {
                    foreach (XmlNode node in root.ChildNodes)
                    {
                        RegionModel region = new RegionModel();
                        region.RegionNo = int.Parse(node.SelectSingleNode("RegionNo").InnerText);
                        region.RegionName = node.SelectSingleNode("RegionName").InnerText;
                        region.State = 0;
                        region.StateAddr = ushort.Parse(node.SelectSingleNode("StateAddr").InnerText);
                        if (node.SelectSingleNode("RegionDevices") != null)
                        {
                            XmlNode devListNode = node.SelectSingleNode("RegionDevices");
                            if (devListNode.ChildNodes.Count > 0)
                            {
                                List<DeviceModel> devModelList = new List<DeviceModel>();
                                foreach (XmlNode devNode in devListNode.ChildNodes)
                                {
                                    DeviceModel devModel = new DeviceModel();
                                    devModel.RegionNo = region.RegionNo;
                                    devModel.DeviceType = devNode.SelectSingleNode("DeviceType").InnerText;
                                    devModel.TotalCount = int.Parse(devNode.SelectSingleNode("TotalCount").InnerText);
                                    if (devNode.SelectSingleNode("DevList").ChildNodes.Count > 0)
                                    {
                                        XmlNode devItemsNode = devNode.SelectSingleNode("DevList");
                                        List<DeviceInfo> devItems = new List<DeviceInfo>();
                                        foreach (XmlNode itemNode in devItemsNode.ChildNodes)
                                        {
                                            DeviceInfo device = new DeviceInfo();
                                            device.RegionNo = region.RegionNo;
                                            device.DeviceType = devModel.DeviceType;
                                            device.DeviceId = int.Parse(itemNode.SelectSingleNode("DeviceId").InnerText);
                                            device.RunState = false;
                                            device.IsBreak = false;
                                            if (itemNode.SelectSingleNode("DataParaName") != null)
                                            {
                                                device.DataParaName = itemNode.SelectSingleNode("DataParaName").InnerText;
                                            }
                                            if (itemNode.SelectSingleNode("StateAddr") != null)
                                            {
                                                device.StateAddr = itemNode.SelectSingleNode("StateAddr").InnerText;
                                            }
                                            if (itemNode.SelectSingleNode("DataAddr") != null)
                                            {
                                                device.DataAddr = itemNode.SelectSingleNode("DataAddr").InnerText;
                                            }
                                            if (itemNode.SelectSingleNode("BStateAddr") != null)
                                            {
                                                device.BStateAddr = itemNode.SelectSingleNode("BStateAddr").InnerText;
                                            }
                                            devItems.Add(device);
                                        }
                                        devModel.DevList = devItems;
                                        allDevList.AddRange(devItems);
                                    }
                                    devModelList.Add(devModel);
                                }
                                region.RegionDevices = devModelList;
                            }
                        }
                        regionList.Add(region);
                        SysHelper.RegionNos.Add(region.RegionNo);
                    }
                }
            }

        }

        //统计设备总量、初始的运行数、故障数
        private void StatisticsDeviceCount()
        {
            List<string> devTypes = new List<string>();
            //筛选总的设备类型
            foreach (RegionModel region in regionList)//遍历区域
            {
                foreach (DeviceModel dev in region.RegionDevices)//遍历该区域的设备
                {
                    if (!devTypes.Contains(dev.DeviceType))
                    {
                        devTypes.Add(dev.DeviceType);//获取该区域所有的设备类型
                    }
                }
            }

            foreach (string devType in devTypes)
            {
                DeviceStatModel statModel = new DeviceStatModel();
                statModel.DeiveType = devType;
                foreach (var region in regionList)//遍历区域
                {
                    foreach (DeviceModel dev in region.RegionDevices)//遍历该区域的设备
                    {
                        if (dev.DeviceType == devType)//获取该区域每个设备类型的数据
                        {
                            statModel.TotalCount += dev.TotalCount;
                            foreach (var devItem in dev.DevList)
                            {
                                if (devItem.IsBreak)//判断设备是否故障
                                    statModel.BreakCount += 1;
                                if (devItem.RunState)//判断设备是否运行
                                    statModel.RunCount += 1;//统计运行数
                                else
                                    statModel.StopCount += 1;//统计停止数
                            }
                        }
                    }
                }
                statList.Add(statModel);//添加设备统计信息，统计设备总量，运行数，故障数
            }
        }

        //呈现初始的使用率和故障率
        private void ShowUseAndBreakRate()
        {
            //使用率呈现
            int totalCount = statList.Sum(stat => stat.TotalCount);
            int runCount = statList.Sum(s => s.RunCount);
            rpDevUse.Maximum = totalCount;
            rpDevUse.Value = runCount;

            //故障率呈现
            int breakCount = statList.Sum(s => s.BreakCount);
            rpDevBreadDown.Maximum = runCount + breakCount;
            rpDevBreadDown.Value = breakCount;
        }

        //初始化图表
        private void InitBarChartOption()
        {
            //创建柱状图表选项
            UIBarOption barOption = new UIBarOption();
            barOption.BarInterval = 1;
            barOption.Grid.Left = 30;
            barOption.Grid.Right = 10;
            barOption.Grid.Top = 30;
            barOption.Grid.Bottom = 60;

            //Title
            barOption.Title = new UITitle();
            barOption.Title.Text = "";
            barOption.Title.Top = UITopAlignment.Top;
            //Legend
            barOption.Legend = new UILegend();
            barOption.Legend.Orient = UIOrient.Horizontal;
            barOption.Legend.Top = UITopAlignment.Top;
            barOption.Legend.Left = UILeftAlignment.Right;
            barOption.Legend.AddData("总量", Color.DarkSeaGreen);
            barOption.Legend.AddData("运行", Color.Orange);
            barOption.Legend.AddData("停止", Color.OrangeRed);
            //Series
            var series01 = new UIBarSeries();
            series01.Name = "总量";
            series01.MaxWidth = 20;
            foreach (var item in statList)
            {
                series01.AddData(item.TotalCount, Color.DarkSeaGreen);
                barOption.XAxis.Data.Add(item.DeiveType);
            }
            series01.DecimalPlaces = 0;
            barOption.AddSeries(series01);//添加序列

            var series02 = new UIBarSeries();
            series02.Name = "运行";
            series02.MaxWidth = 20;
            foreach (var item in statList)
            {
                series02.AddData(item.RunCount, Color.Orange);
            }
            series02.DecimalPlaces = 0;
            barOption.AddSeries(series02);//添加序列

            var series03 = new UIBarSeries();
            series03.Name = "停止";
            series03.MaxWidth = 20;
            foreach (var item in statList)
            {
                series03.AddData(item.StopCount, Color.OrangeRed);
            }
            series03.DecimalPlaces = 0;
            barOption.AddSeries(series03);//添加序列

            //X\Y轴
            barOption.ToolTip.Visible = true;
            barOption.XAxis.Name = "设备组";
            barOption.XAxis.AxisLabel.Angle = 12;

            barOption.YAxis.Name = "总量";
            barOption.YAxis.AxisLabel.DecimalPlaces = 0;
            barOption.YAxis.ShowArrow = true;
            barOption.YAxis.ShowGridLine = false;
            barOption.YAxis.AxisTick.Length = 8;
            barOption.ShowValue = true;
            barOption.YAxis.SetMaxValue(statList.Max(s => s.TotalCount) + 5);
            devCountBarChart.SetOption(barOption);
        }


        //加载仓库区域列表
        private void LoadRegionItems()
        {
            if (regionList.Count > 0)
            {
                flpRegions.Clear();
                int i = 0;
                foreach (var region in regionList)
                {
                    i++;
                    UStoreRegionItem regionItem = new UStoreRegionItem();
                    regionItem.RegionNo = region.RegionNo;
                    regionItem.RegionName = region.RegionName;
                    regionItem.RegionState = region.State;
                    regionItem.OnColor = Color.Yellow;
                    regionItem.OffColor = Color.Red;
                    regionItem.Size = new Size(180, 80);
                    regionItem.Margin = new Padding(5, 3, 5, 3);
                    if (i == 1)
                    {
                        regionItem.IsSelected = true;
                        curRegion = region;//当前区域
                        //加载当前区域的设备情况
                        LoadCurRegionDeviceData();
                    }
                    else
                    {
                        regionItem.IsSelected = false;
                    }
                    //订阅区域选择事件
                    regionItem.SelectedChanged += RegionItem_SelectedChanged;
                    flpRegions.Add(regionItem);//添加到布局容器
                }
            }
        }

        //当前区域信息的初始化
        private void InitCurRegionInfo()
        {
            swIMState.Active = false;
            twIMStart.Active = false;
            insTemperature.Value = 0;
            insHumidity.Value = 0;
            dlblTemperature.Value = 0;
            dlblHumidity.Value = 0;
            amCO2.Value = 0;
            amPM25.Value = 0;
            dlblCO2.Value = 0;
            dlblPM25.Value = 0;

        }
        private void RegionItem_SelectedChanged(object sender, EventArgs e)
        {
            UStoreRegionItem item = (UStoreRegionItem)sender;
            int regionId = item.RegionNo;//区域编号
            for (int i = 0; i < flpRegions.ControlCount; i++)
            {
                var c = flpRegions.Get(i) as UStoreRegionItem;
                if (c != null && regionId != c.RegionNo)//如果不是当前选中的区域，则取消选中
                {
                    c.IsSelected = false;
                }
            }
            RegionModel regionInfo = regionList.Find(r => r.RegionNo == regionId);//获取当前区域信息
            if (regionInfo != null)
                curRegion = regionInfo;//赋值给当前区域列表
            //加载当前区域的设备情况
            LoadCurRegionDeviceData();//加载当前区域的设备情况（panelCurRegion）
        }

        //加载当前区域的设备情况
        private void LoadCurRegionDeviceData()
        {
            if (curRegion != null)
            {
                panelCurRegion.Text = curRegion.RegionName;
                switch (curRegion.State)
                {
                    case 0:
                        lblCurState.Text = "空闲";
                        lblCurState.ForeColor = Color.OrangeRed;
                        break;
                    case 1:
                        lblCurState.Text = "未满仓";
                        lblCurState.ForeColor = Color.DeepSkyBlue;
                        break;
                    case 2:
                        lblCurState.Text = "满仓";
                        lblCurState.ForeColor = Color.Gold;
                        break;
                }
                //设备统计列表
                devItems.DevItems = curRegion.RegionDevices;//将当前区域的设备信息(DeviceModel.CS)赋值给设备列表
                //加载一体机列表
                if (curRegion.RegionDevices.Where(d => d.DeviceType == "一体机").Count() > 0)
                {
                    DeviceModel devModel = curRegion.RegionDevices.Find(d => d.DeviceType == "一体机");
                    cboIMachines.Items.Clear();
                    foreach (var item in devModel.DevList)
                    {
                        cboIMachines.Items.Add(item.DeviceId + "机");//将当前区域的一体机设备添加到一体机下拉框
                    }
                }
                //加载该区域的实时数据呈现项
                flpCurDatas.Clear();
                if (curRegion.RegionDevices.Count() > 0)
                {
                    foreach (var devModel in curRegion.RegionDevices)
                    {
                        int thCount = 0, co2Count = 0, pmCount = 0;
                        //获取每种设备的总数
                        switch (devModel.DeviceType)
                        {
                            case "温湿度传感仪":
                                thCount = devModel.TotalCount;
                                break;
                            case "CO2检测仪":
                                co2Count = devModel.TotalCount;
                                break;
                            case "PM2.5检测仪":
                                pmCount = devModel.TotalCount;
                                break;
                        }
                        //温湿度传感仪的添加
                        if (thCount > 0)
                        {
                            for (int i = 0; i < thCount; i++)
                            {
                                string noteName = "温度-" + (i + 1) + "(℃)";
                                UVerParaBox verPox = new UVerParaBox();
                                verPox.Tag = devModel.DevList[i].DataParaName + "-T";
                                verPox.UnitNote = noteName;
                                verPox.UnitFColor = Color.FromArgb(224, 224, 224);
                                verPox.BackColor = Color.FromArgb(15, 40, 50);
                                verPox.BorderStyle = BorderStyle.FixedSingle;
                                verPox.DecimalCount = 1;
                                verPox.Name = "verTemperature" + (i + 1);
                                verPox.Size = new Size(110, 65);
                                verPox.UnitFont = new Font("微软雅黑", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 134);
                                verPox.Value = 0.0m;
                                verPox.ValueFColor = Color.MediumTurquoise;
                                verPox.ValueFont = new Font("Microsoft YaHei UI", 13.8F);
                                flpCurDatas.Add(verPox);

                                string noteName1 = "湿度-" + (i + 1) + "(%)";
                                UVerParaBox verPox1 = new UVerParaBox();
                                verPox1.Tag = devModel.DevList[i].DataParaName + "-H";
                                verPox1.UnitNote = noteName1;
                                verPox1.UnitFColor = Color.FromArgb(224, 224, 224);
                                verPox1.BackColor = Color.FromArgb(15, 40, 50);
                                verPox1.BorderStyle = BorderStyle.FixedSingle;
                                verPox1.DecimalCount = 0;
                                verPox1.Name = "verHumidity" + (i + 1);
                                verPox1.Size = new Size(110, 65);
                                verPox1.UnitFont = new Font("微软雅黑", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 134);
                                verPox1.Value = 0;
                                verPox1.ValueFColor = Color.DeepSkyBlue;
                                verPox1.ValueFont = new Font("Microsoft YaHei UI", 13.8F);
                                flpCurDatas.Add(verPox1);
                            }
                        }
                        //CO2检测仪
                        if (co2Count > 0)
                        {
                            for (int i = 0; i < co2Count; i++)
                            {
                                string noteName = "CO2-" + (i + 1) + "(ppm)";
                                UVerParaBox verPox = new UVerParaBox();
                                verPox.Tag = devModel.DevList[i].DataParaName;
                                verPox.UnitNote = noteName;
                                verPox.UnitFColor = Color.FromArgb(224, 224, 224);
                                verPox.BackColor = Color.FromArgb(15, 40, 50);
                                verPox.BorderStyle = BorderStyle.FixedSingle;
                                verPox.DecimalCount = 0;
                                verPox.Name = "verCO2" + (i + 1);
                                verPox.Size = new Size(110, 65);
                                verPox.UnitFont = new Font("微软雅黑", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 134);
                                verPox.Value = 0;
                                verPox.ValueFColor = Color.Olive;
                                verPox.ValueFont = new Font("Microsoft YaHei UI", 13.8F);
                                flpCurDatas.Add(verPox);
                            }
                        }
                        //PM2.5检测仪
                        if (pmCount > 0)
                        {
                            for (int i = 0; i < pmCount; i++)
                            {
                                string noteName = "PM2.5-" + (i + 1) + "(ug/m3)";
                                UVerParaBox verPox = new UVerParaBox();
                                verPox.Tag = devModel.DevList[i].DataParaName;
                                verPox.UnitNote = noteName;
                                verPox.UnitFColor = Color.FromArgb(224, 224, 224);
                                verPox.BackColor = Color.FromArgb(15, 40, 50);
                                verPox.BorderStyle = BorderStyle.FixedSingle;
                                verPox.DecimalCount = 0;
                                verPox.Name = "verPM25" + (i + 1);
                                verPox.Size = new Size(130, 65);
                                verPox.UnitFont = new Font("微软雅黑", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 134);
                                verPox.Value = 0;
                                verPox.ValueFColor = Color.DodgerBlue;
                                verPox.ValueFont = new Font("Microsoft YaHei UI", 13.8F);
                                flpCurDatas.Add(verPox);
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 动态时间
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TimeTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (!this.IsDisposed)
            {
                try
                {
                    this.Invoke(new Action(() =>
                    {
                        lblDate.Text = DateTime.Now.ToString("yyyy-MM-dd    HH:mm:ss");
                    }));
                }
                catch
                {

                }
            }

        }


        /// <summary>
        /// 定时采集与加载
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ReadTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            ReadAndLoadDatas();
        }

        private void ReadAndLoadDatas()
        {
            Task.Run(async () =>
            {

                //采集
                if (ipMaster != null && isReading)
                {
                    foreach (var slave in slaves)
                    {
                        if (slave.FunctionCode == 1)//设备实时状态
                        {
                            //状态
                            bool[] states = await ipMaster.ReadCoilsAsync(slave.SlaveId, slave.StartAddress, slave.Count);
                            if (states.Length > 0)
                            {
                                foreach (var dev in allDevList)//遍历StoreRegions.xml的数据
                                {
                                    int devId = dev.DeviceId;
                                    int stateAddr = int.Parse(dev.StateAddr.Split('-')[1]);
                                    bool blState = states[stateAddr];
                                    //将对应设备的状态存入字典
                                    if (dicDevStates.ContainsKey(devId))
                                        dicDevStates[devId] = blState;
                                    else
                                        dicDevStates.Add(devId, blState);
                                }
                            }
                        }
                        else if (slave.FunctionCode == 3)
                        {
                            if (slave.SlaveId == 1)//设备温度湿度数据
                            {
                                //实时数据--温湿度、CO2\PM2.5
                                ushort[] regionDatas = await ipMaster.ReadHoldingRegistersAsync(slave.SlaveId, slave.StartAddress, slave.Count);
                                if (regionDatas.Length > 0)
                                {
                                    foreach (var dev in allDevList)
                                    {
                                        string addrStr = dev.DataAddr;
                                        if (!string.IsNullOrEmpty(addrStr))
                                        {
                                            string[] arrAddrs = addrStr.Split(";");//因为有多个设备
                                            if (arrAddrs.Length == 2)
                                            {
                                                //温湿度
                                                int addr_T = int.Parse(arrAddrs[0].Split("-")[1]);//温度地址
                                                int addr_H = int.Parse(arrAddrs[1].Split("-")[1]);//湿度地址
                                                string paraName = dev.DataParaName;//参数名
                                                ushort[] vals_T = regionDatas.Skip(addr_T).Take(2).ToArray();//温度值整数数组
                                                decimal tVal = 0.0m;
                                                //转换vals_T为decimal值
                                                tVal = UShortArrayToDecimal(vals_T);
                                                decimal hVal = regionDatas[addr_H];
                                                if (dicDatas.ContainsKey(paraName + "-T"))
                                                    dicDatas[paraName + "-T"] = tVal;
                                                else
                                                    dicDatas.Add(paraName + "-T", tVal);
                                                if (dicDatas.ContainsKey(paraName + "-H"))
                                                    dicDatas[paraName + "-H"] = hVal;
                                                else
                                                    dicDatas.Add(paraName + "-H", hVal);
                                            }
                                            else if (arrAddrs.Length == 1)
                                            {
                                                int addr = int.Parse(arrAddrs[0].Split("-")[1]);
                                                string paraName = dev.DataParaName;
                                                decimal val = regionDatas[addr];
                                                if (dicDatas.ContainsKey(paraName))
                                                    dicDatas[paraName] = val;
                                                else
                                                    dicDatas.Add(paraName, val);
                                            }
                                        }
                                    }
                                }
                            }
                            else if (slave.SlaveId == 2)//故障状态
                            {
                                //故障状态---ushort
                                ushort[] bstates = await ipMaster.ReadHoldingRegistersAsync(slave.SlaveId, slave.StartAddress, slave.Count);
                                if (bstates.Length > 0)
                                {
                                    foreach (var dev in allDevList)
                                    {
                                        int devId = dev.DeviceId;
                                        int bsateAddr = int.Parse(dev.BStateAddr.Split("-")[1]);
                                        ushort bsValue = bstates[bsateAddr];
                                        bool isBreak = false;
                                        if (bsValue > 0)
                                            isBreak = true;//故障
                                        else
                                            isBreak = false;
                                        if (dicBreakStates.ContainsKey(devId))
                                        {
                                            dicBreakStates[devId] = isBreak;
                                        }
                                        else
                                            dicBreakStates.Add(devId, isBreak);
                                    }
                                }
                            }
                            else if (slave.SlaveId == 3)//区域状态
                            {
                                //区域状态
                                ushort[] regionStates = await ipMaster.ReadHoldingRegistersAsync(slave.SlaveId, slave.StartAddress, slave.Count);
                                if (regionStates.Length > 0)
                                {
                                    foreach (var region in regionList)
                                    {
                                        int stateAddr = region.StateAddr;
                                        ushort stateVal = regionStates[stateAddr];
                                        if (dicRegionStates.ContainsKey(region.RegionNo))
                                        {
                                            dicRegionStates[region.RegionNo] = stateVal;
                                        }
                                        else
                                            dicRegionStates.Add(region.RegionNo, stateVal);
                                    }
                                }
                            }
                        }
                    }
                }

                //加载
                this.Invoke(new Action(() =>
                {

                    //1.加载区域状态；
                    foreach (UStoreRegionItem regionItem in flpRegions.AllControls)
                    {
                        ushort state = dicRegionStates[regionItem.RegionNo];//状态
                        regionItem.RegionState = state;
                        if (curRegion.RegionNo == regionItem.RegionNo)
                        {
                            curRegion.State = state;
                        }
                    }
                    //2.当前当前区域信息和设备使用统计；
                    switch (curRegion.State)
                    {
                        case 0:
                            lblCurState.Text = "空闲";
                            lblCurState.ForeColor = Color.OrangeRed;
                            break;
                        case 1:
                            lblCurState.Text = "未满仓";
                            lblCurState.ForeColor = Color.DeepSkyBlue;
                            break;
                        case 2:
                            lblCurState.Text = "满仓";
                            lblCurState.ForeColor = Color.Gold;
                            break;
                    }
                    //重新统计当前区域的设备使用
                    List<DeviceModel> devItemList = devItems.DevItems as List<DeviceModel>;
                    foreach (DeviceModel devItem in devItemList)
                    {
                        string devType = devItem.DeviceType;//类别名
                        var devs = allDevList.Where(d => d.DeviceType == devType && d.RegionNo == curRegion.RegionNo).ToList();//当前区域当前类别的设备列表
                        int runCount = 0, stopCount = 0;
                        foreach (var devInfo in devs)
                        {
                            if (dicDevStates[devInfo.DeviceId])
                                runCount++;
                            else
                                stopCount++;
                        }
                        devItem.RunCount = runCount;
                        devItem.StopCount = stopCount;
                    }
                    devItems.DevItems = devItemList;

                    //3.加载当前区域实时温度湿度数据
                    foreach (UVerParaBox vpbox in flpCurDatas.AllControls)
                    {
                        string paraName = vpbox.Tag.ToString();
                        var val = dicDatas[paraName];//根据名字从字典中获取值
                        vpbox.Value = val;
                    }

                    //重新统计设备的使用、停止、故障数量--环形图的使用
                    foreach (DeviceStatModel dsm in statList)
                    {
                        string devType = dsm.DeiveType;
                        var devList = allDevList.Where(d => d.DeviceType == devType).ToList();
                        int runCount = 0, stopCount = 0, breakCount = 0;
                        foreach (var devInfo in devList)
                        {
                            if (dicDevStates[devInfo.DeviceId])
                                runCount++;
                            else
                                stopCount++;
                            if (dicBreakStates[devInfo.DeviceId])
                                breakCount++;
                        }
                        dsm.RunCount = runCount;
                        dsm.StopCount = stopCount;
                        dsm.BreakCount = breakCount;
                    }
               
                    ShowUseAndBreakRate();//刷新环形图的使用率和故障率
                 
                    RefreshDeviceCountStat();//刷新柱状图各个设备总量

                    //仪表呈现处理
                    //空气温度
                    var devModel_TH = curRegion.RegionDevices.Find(rd => rd.DeviceType == "温湿度传感仪");
                    List<decimal> vals_T = new List<decimal>();
                    for (int i = 0; i < devModel_TH.TotalCount; i++)
                    {
                        string paraName = devModel_TH.DevList[i].DataParaName + "-T";
                        if (dicDevStates[devModel_TH.DevList[i].DeviceId])
                            vals_T.Add(dicDatas[paraName]);//温度的值
                    }
                    if (vals_T.Count > 1)
                    {
                        decimal avg_T = vals_T.Average();
                        insTemperature.Value = avg_T;
                        dlblTemperature.Value = (double)avg_T;
                    }
                    else if (vals_T.Count == 1)
                    {
                        insTemperature.Value = vals_T[0];
                        dlblTemperature.Value = (double)vals_T[0];
                    }
                    else if (vals_T.Count == 0)
                    {
                        insTemperature.Value = 0;
                        dlblTemperature.Value = 0;
                    }


                    //空气湿度
                    List<decimal> vals_H = new List<decimal>();
                    for (int i = 0; i < devModel_TH.TotalCount; i++)
                    {
                        string paraName = devModel_TH.DevList[i].DataParaName + "-H";
                        if (dicDevStates[devModel_TH.DevList[i].DeviceId])
                            vals_H.Add(dicDatas[paraName]);
                    }
                    if (vals_H.Count > 1)
                    {
                        decimal avg_H = vals_H.Average();
                        insHumidity.Value = avg_H;
                        dlblHumidity.Value = (double)avg_H;
                    }
                    else if (vals_H.Count == 1)
                    {
                        insHumidity.Value = vals_H[0];
                        dlblHumidity.Value = (double)vals_H[0];
                    }
                    else if (vals_H.Count == 0)
                    {
                        insHumidity.Value = 0;
                        dlblHumidity.Value = 0;
                    }

                    //当前区域的检测条件
                    ConditionSet regionCondition = conditionSets.Find(c => c.RegionNo == curRegion.RegionNo);
                    //检测温度状态
                    if (dlblTemperature.Value > 0)
                    {
                        double val_T = dlblTemperature.Value;
                        ConditionInfo con_T = regionCondition.Condition_T;
                        if (val_T > con_T.MaxValue)//高温
                        {
                            dlblTemperature.ForeColor = Color.Red;
                            bulbLight_T.Color = Color.Red;
                            bulbLight_T.Blink = true;
                            bulbLight_T.Visible = true;
                        }
                        else if (val_T < con_T.MinValue)//低温
                        {
                            dlblTemperature.ForeColor = Color.LightBlue;
                            bulbLight_T.Color = Color.LightBlue;
                            bulbLight_T.Blink = true;
                            bulbLight_T.Visible = true;
                        }
                        else
                        {
                            dlblTemperature.ForeColor = Color.Orange;
                            bulbLight_T.Visible = false;
                        }
                    }
                    else
                    {
                        bulbLight_T.Visible = false;
                    }

                    //检测湿度状态
                    if (dlblHumidity.Value > 0)
                    {
                        double val_H = dlblHumidity.Value;
                        ConditionInfo con_H = regionCondition.Condition_H;
                        if (val_H > con_H.MaxValue)//潮湿
                        {
                            humidityState = 2;
                            dlblHumidity.ForeColor = Color.Red;
                            bulbLight_H.Color = Color.Red;
                            bulbLight_H.Blink = true;
                            bulbLight_H.Visible = true;
                            
                        }
                        else if (val_H < con_H.MinValue)//干燥
                        {
                            humidityState = 0;
                            dlblHumidity.ForeColor = Color.LightBlue;
                            bulbLight_H.Color = Color.LightBlue;
                            bulbLight_H.Blink = true;
                            bulbLight_H.Visible = true;
                        }
                        else
                        {
                            humidityState = 1;
                            dlblHumidity.ForeColor = Color.FromArgb(0, 192, 192);
                            bulbLight_H.Visible = false;
                        }
                    }
                    else
                    {
                        humidityState = -1;//不确定状态
                        bulbLight_H.Visible = false;
                    }

                    //CO2含量
                    var devModel_CO2 = curRegion.RegionDevices.Find(rd => rd.DeviceType == "CO2检测仪");
                    List<decimal> vals_CO2 = new List<decimal>();
                    for (int i = 0; i < devModel_CO2.TotalCount; i++)
                    {
                        string paraName = devModel_CO2.DevList[i].DataParaName;
                        if (dicDevStates[devModel_CO2.DevList[i].DeviceId])
                            vals_CO2.Add(dicDatas[paraName]);
                    }
                    if (vals_CO2.Count > 1)
                    {
                        double avg_CO2 = (double)vals_CO2.Average();//平均值
                        amCO2.Value = avg_CO2;
                        dlblCO2.Value = avg_CO2;
                    }
                    else if (vals_CO2.Count == 1)
                    {
                        double val = (double)vals_CO2[0];
                        amCO2.Value = val;
                        dlblCO2.Value = val;
                    }
                    else if (vals_CO2.Count == 0)
                    {
                        amCO2.Value = 0;
                        dlblCO2.Value = 0;
                    }

                    //PM2.5深度
                    var devModel_PM25 = curRegion.RegionDevices.Find(rd => rd.DeviceType == "PM2.5检测仪");
                    List<decimal> vals_PM25 = new List<decimal>();
                    for (int i = 0; i < devModel_PM25.TotalCount; i++)
                    {
                        string paraName = devModel_PM25.DevList[i].DataParaName;
                        if (dicDevStates[devModel_PM25.DevList[i].DeviceId])
                            vals_PM25.Add(dicDatas[paraName]);
                    }
                    if (vals_PM25.Count > 1)
                    {
                        double avg_PM25 = (double)vals_PM25.Average();//平均值
                        amPM25.Value = avg_PM25;
                        dlblPM25.Value = avg_PM25;
                    }
                    else if (vals_PM25.Count == 1)
                    {
                        double val = (double)vals_PM25[0];
                        amPM25.Value = val;
                        dlblPM25.Value = val;
                    }
                    else if (vals_PM25.Count == 0)
                    {
                        amPM25.Value = 0;
                        dlblPM25.Value = 0;
                    }

                    UpdateIMachinesStates();
                }));



            });

        }
        
        /// <summary>
        /// 自动控制一体机的状态
        /// </summary>
        private void UpdateIMachinesStates()
        {
            var devModel = curRegion.RegionDevices.Find(rd => rd.DeviceType == "一体机");//当前区域的一体机
            if(devModel!=null)
            {
                var devList = devModel.DevList;
                bool runState = dicDevStates[devList[0].DeviceId];//运行状态
                List<ushort> addrs= new List<ushort>();//状态地址
                byte slaveId = 0;//从站地址
                foreach(DeviceInfo dev in devList)
                {
                    addrs.Add(ushort.Parse(dev.StateAddr.Split("-")[1]));//区域一体机状态地址
                }
                slaveId = byte.Parse(devList[0].StateAddr.Split("-")[0]);//从站地址
                if (humidityState!=1&&humidityState!=-1&&runState==false)
                {
                    //启动一体机
                    UpdateIMState(true, slaveId, addrs.ToArray());
                    twIMStart.Visible = true;
                    if (humidityState == 2)
                        swIMState.Active = false;//除湿
                    else if(humidityState == 0)
                        swIMState.Active = true;//加湿
                }
                else if(humidityState ==1&&runState)
                {
                    //关闭一体机
                    UpdateIMState(false, slaveId, addrs.ToArray());
                    twIMStart.Active = false;
                    swIMState.Visible = false;
                }
                else if((humidityState == 2||humidityState==0)&&runState)
                {
                    twIMStart.Active = true;
                    swIMState.Visible = true;
                    if (humidityState == 2)
                        swIMState.Active = false;//除湿
                    else if (humidityState == 0)
                        swIMState.Active = true;//加湿
                }
            }
        }

        //更新一体机的状态
        private void UpdateIMState(bool setState, byte slaveId,ushort[] addrs)
        {
            if(isWriting==false)
            {
                isReading = false;
                isWriting = true;
                readTimer.Stop();//暂停读
            }
            //状态数组
            List<bool> states = new List<bool>();
            for (int i = 0; i < addrs.Length; i++) {
                states.Add(setState);
            }
            Task<bool> t= Task.Run(async () =>
            {
                await ipMaster.WriteMultipleCoilsAsync(slaveId, addrs[0], states.ToArray());//批量写入设备状态
                return true;
            });
            if(t.Result)
            {
                isReading = true;
                isWriting = false;
                readTimer.Start();
            }
            
        }

        //重新刷新柱状图表--设备总量统计
        private void RefreshDeviceCountStat()
        {
            UIBarOption barOption = devCountBarChart.Option;
            barOption.Series[1].Clear();
            barOption.Series[2].Clear();
            foreach (DeviceStatModel dsm in statList)
            {
                barOption.Series[1].AddData(dsm.RunCount, Color.Orange);
                barOption.Series[2].AddData(dsm.StopCount, Color.OrangeRed);
            }
            devCountBarChart.SetOption(barOption);
        }

        /// <summary>
        /// 将长度为2的ushort数组转换成decimal值
        /// </summary>
        /// <param name="array"></param>
        /// <returns></returns>
        private decimal UShortArrayToDecimal(ushort[] array)
        {
            List<byte> list = new List<byte>();
            var bytes1 = BitConverter.GetBytes(array[0]);
            var bytes2 = BitConverter.GetBytes(array[1]);
            list.AddRange(bytes2);
            list.AddRange(bytes1);

            return (decimal)BitConverter.ToSingle(list.ToArray(), 0);
        }


        private void btnSetting_Click(object sender, EventArgs e)
        {
            if(isStart)
            {
                tcpClient.Close();
                btnStart.Symbol = 61515;
                btnStart.SymbolColor = Color.Olive;
                btnStart.SymbolHoverColor = Color.OrangeRed;
                uiToolTip1.SetToolTip(btnStart, "启动");
                isStart = false;
                
            }
            FrmSetting frmSetting = new FrmSetting();
            frmSetting.ShowDialog();
            //同步更新通信设置
            if(SysHelper.isConnUpdated)
            {
                comSet = SysHelper.communicate;
                SysHelper.isConnUpdated = false;
            }
            //同步更新检测条件
            if (SysHelper.isConditionUpdated)
            {
                conditionSets = SysHelper.conditionSets;
                SysHelper.isConditionUpdated = false;
            }
        }




        bool isStart = false;//是否已启动
        /// <summary>
        /// 启动与停止处理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnStart_Click(object sender, EventArgs e)
        {
            if (comSet != null)
            {
                try
                {
                    if (!isStart)//未启动
                    {
                        //启动处理
                        tcpClient = new TcpClient();
                        if (!tcpClient.Connected)
                            tcpClient.Connect(comSet.IpAddr, comSet.Port);//连接服务器
                        if (tcpClient.Connected)
                        {
                            //主站
                            ipMaster = ModbusIpMaster.CreateIp(tcpClient);
                            btnStart.Symbol = 61517;
                            btnStart.SymbolColor = Color.Red;
                            btnStart.SymbolHoverColor = Color.DarkRed;
                            uiToolTip1.SetToolTip(btnStart, "停止");
                            isStart = true;
                            isReading = true;
                            readTimer.Start();//启动采集定时器
                            //ReadAndLoadDatas();
                        }
                    }
                    else
                    {
                        //停止处理
                        readTimer.Stop();
                        isReading = false;
                        tcpClient.Close();//断开连接
                        btnStart.Symbol = 61515;
                        btnStart.SymbolColor = Color.Olive;
                        btnStart.SymbolHoverColor = Color.OrangeRed;
                        uiToolTip1.SetToolTip(btnStart, "启动");
                        isStart = false;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("系统启动出现异常！", "通信提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("请先进行通信设置！", "通信提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }


        #region 窗口行为
        Point point;
        bool isMoving = false;//是否启动拖动
        private void panelTop_MouseDown(object sender, MouseEventArgs e)
        {
            point = e.Location;
            isMoving = true;//启动拖动
        }

        private void panelTop_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && isMoving)
            {
                this.Location += new Size(e.Location.X - point.X, e.Location.Y - point.Y);
            }
        }

        private void panelTop_MouseUp(object sender, MouseEventArgs e)
        {
            isMoving = false;//释放拖动
        }

        //最小化
        private void btnMin_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        //最大化与常规状态切换
        private void btnMax_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Maximized)
            {
                WindowState = FormWindowState.Normal;
                btnMax.Symbol = 261640;//口字型
            }
            else
            {
                WindowState = FormWindowState.Maximized;//最大化
                btnMax.Symbol = 262029;//Normal 
            }
        }

        //关闭
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion



    }
}
