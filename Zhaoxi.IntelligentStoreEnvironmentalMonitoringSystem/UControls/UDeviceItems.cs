using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Zhaoxi.IntelligentStoreEnvironmentalMonitoringSystem.Models;

namespace Zhaoxi.IntelligentStoreEnvironmentalMonitoringSystem.UControls
{
    public partial class UDeviceItems : UIUserControl
    {
        public UDeviceItems()
        {
            InitializeComponent();
        }

        //属性扩展：设备项列表（数据源）、标题颜色、字体、描述字体颜色、数据的颜色（总量、运行、停止）
        //方法扩展：添加项、创建标签项、移除项、更新数据、加载设备统计列表

        private List<DeviceModel> _devices = new List<DeviceModel>();

        private object devItems = null;
        //设备项列表
        public object DevItems
        {
            get { 
                return devItems; }
            set
            {
                devItems = value;
                //调用加载项列表的方法
                LoadDevices();
            }
        }

     

        //标题颜色（设备名的颜色）
        public Color TitleColor { get; set; } = Color.White;

        private Font titleFont;
        //标题字体
        public Font TitleFont
        {
            get { return titleFont; }
            set { titleFont = value; }
        }
        //描述文本颜色
        public Color NoteFColor { get; set; } = Color.LightGray;

        //总量颜色
        public Color TotalFColor { get; set; } = Color.Black;
        //运行颜色
        public Color RunFColor { get; set; } = Color.LimeGreen;
        //停止颜色
        public Color StopFColor { get; set; } = Color.Red;

        /// <summary>
        /// 创建标签控件项
        /// </summary>
        /// <param name="labelName"></param>
        /// <param name="text"></param>
        /// <param name="location"></param>
        /// <param name="fontColor"></param>
        /// <returns></returns>
        private UILabel CreateLabel(string labelName, string text, Point location, Color fontColor)
        {
            UILabel label = new UILabel();
            label.AutoSize = true;
            label.BackColor = Color.Transparent;
            label.Font = new Font("微软雅黑", 9f, FontStyle.Bold, GraphicsUnit.Point, ((byte)(134)));
            label.ForeColor = fontColor;
            label.Text = text;
            label.Location = location;
            label.Name = labelName;
            return label;
        }

        //添加设备组项
        private void AddDevItem(string devName, int totalCount, int runCount, int stopCount)
        {
            UIPanel panel = new UIPanel();
            //属性设置
            panel.FillColor = Color.Transparent;
            panel.Font = titleFont;
            panel.Margin = new Padding(4, 5, 4, 5);
            panel.Padding = new Padding(10, 5, 0, 0);
            panel.RectSides = ToolStripStatusLabelBorderSides.None;//不显示边框
            panel.Size = new Size(this.Width - 8, 48);
            panel.Text = devName;
            panel.ForeColor = TitleColor;
            panel.TextAlignment = ContentAlignment.TopLeft;
            panel.SuspendLayout();
            UILabel lblNote1 = CreateLabel("lblNote1", "总数", new Point(30, 30), NoteFColor);
            UILabel lblNote2 = CreateLabel("lblNote2", "运行", new Point(110, 30), NoteFColor);
            UILabel lblNote3 = CreateLabel("lblNote3", "停止", new Point(180, 30), NoteFColor);
            UILabel lblTotal = CreateLabel("lblTotal", totalCount.ToString(), new Point(70, 30), TotalFColor);
            UILabel lblRun = CreateLabel("lblRun", runCount.ToString(), new Point(150, 30), RunFColor);
            UILabel lblStop = CreateLabel("lblStop", stopCount.ToString(), new Point(220, 30), StopFColor);
            //添加标签项
            panel.Controls.Add(lblNote1);
            panel.Controls.Add(lblNote2);
            panel.Controls.Add(lblNote3);
            panel.Controls.Add(lblTotal);
            panel.Controls.Add(lblRun);
            panel.Controls.Add(lblStop);
            panel.ResumeLayout(false);
            flpList.Add(panel);
        }

        //添加设备统计项
        public void Add(DeviceModel model)
        {
            _devices.Add(model);
            AddDevItem(model.DeviceType, model.TotalCount, model.RunCount, model.StopCount);
        }

        //移除项
        public void Remove(DeviceModel model)
        {
            _devices.Remove(model);//移除项数据
            UIPanel delPanel = null;
            foreach(UIPanel panel in flpList.AllControls)
            {
                if(panel.Text==model.DeviceType)
                {
                    delPanel = panel;
                    break;
                }
            }
            if(delPanel != null)
            {
                flpList.AllControls.Remove(delPanel);
            }
        }

        //加载设备统计列表
        private void LoadDevices()
        {
             if(devItems!=null)
            {
                var dList=devItems as List<DeviceModel>;
                if(dList!=null&&dList.Count>0)
                {
                    _devices = dList;
                }
            }
            if(_devices.Count >0)
            {
                if(flpList.ControlCount==0)
                {
                    foreach(var item in _devices)
                    {
                        AddDevItem(item.DeviceType,item.TotalCount, item.RunCount, item.StopCount);
                    }
                }
                else
                {
                    foreach (var item in _devices)
                    {
                        UpdateDevice(item);
                    }
                    if (_devices.Count<flpList.ControlCount)
                    {
                        var hasTypes=_devices.Select(d=>d.DeviceType).ToList();
                       List<UIPanel> delPanels= new List<UIPanel>();
                        foreach (UIPanel item in flpList.AllControls)
                        {
                            if(!hasTypes.Contains(item.Text))
                            {
                                delPanels.Add(item);
                            }
                        }
                        foreach (var item in delPanels)
                        {
                            flpList.AllControls.Remove(item);
                        }
                    }
                }
            }
        }

        //更新某项的数据
        private void UpdateDevice(DeviceModel item)
        {
            bool bl = false;
            foreach(Control panel in flpList.AllControls)
            {
                if(panel is UIPanel && panel.Text==item.DeviceType)
                {
                    bl = true;
                    panel.GetControl<UILabel>("lblTotal").Text=item.TotalCount.ToString();
                    panel.GetControl<UILabel>("lblRun").Text = item.RunCount.ToString();
                    panel.GetControl<UILabel>("lblStop").Text = item.StopCount.ToString();
                    break;
                }
            }
            if(!bl)
            {
                AddDevItem(item.DeviceType,item.TotalCount, item.RunCount,item.StopCount);
            }
        }
    }
}
