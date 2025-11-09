using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Zhaoxi.IntelligentStoreEnvironmentalMonitoringSystem.UControls
{
    public partial class UStoreRegionItem : UIUserControl
    {
        public UStoreRegionItem()
        {
            InitializeComponent();
            panelRegion.RectSize = 1;
        }
        //属性：区域编号、名称、灯颜色（开、关）、区域状态、选择状态
        //事件：选择事件

        //区域编号
         public int RegionNo {  get; set; }

        //区域名称
        public string RegionName
        {
            get { return panelRegion.Text; }
            set { panelRegion.Text = value; }
        }

        [DefaultValue(typeof(Color),"Orange")]
        public Color OnColor
        {
            get { return lightState.OnColor; }
            set { lightState.OnColor = value; }
        }

        [DefaultValue(typeof(Color), "Red")]
        public Color OffColor
        {
            get { return lightState.OffColor; }
            set { lightState.OffColor = value; }
        }

        //0 1  2
        private int regionState=1;
        //区域状态
        public int RegionState
        {
            get { return regionState; }
            set { regionState = value; 
                if(regionState == 2)
                {
                    lblState.Text = "满仓";
                    lblState.ForeColor = Color.Gold;
                    lightState.OnColor = Color.Orange;
                    lightState.State = UILightState.On;//开的状态
                }
                else if(regionState==0)
                {
                    lblState.Text = "空闲";
                    lblState.ForeColor = Color.OrangeRed;
                    lightState.State = UILightState.Off;//关的状态
                }
                else
                {
                    lblState.Text = "未满仓";
                    lblState.ForeColor = Color.DeepSkyBlue;
                    lightState.OnColor = Color.Yellow;
                    lightState.State = UILightState.On;//开的状态
                }
            }
        }

        private bool isSelected=false;
        //区域选择状态
        public bool IsSelected
        {
            get { return isSelected; }
            set { isSelected = value;
                 if(isSelected)
                {
                    panelRegion.RectColor = Color.White;
                    panelRegion.FillColor = Color.FromArgb(26, 46, 40);
                    panelRegion.FillColor2 = Color.FromArgb(38, 77, 70);
                }
                 else
                {
                    panelRegion.RectColor = Color.Gray;
                    panelRegion.FillColor = Color.FromArgb(26, 46, 51);
                    panelRegion.FillColor2 = Color.FromArgb(38, 77, 91);
                }
            }
        }

        public event EventHandler SelectedChanged;//选择事件

        //调用事件
        private void OnSelectedChanged()
        {
            SelectedChanged?.Invoke(this, EventArgs.Empty);
        }

        private void panelRegion_Click(object sender, EventArgs e)
        {
            if (!IsSelected)
                IsSelected = true;
            OnSelectedChanged();
        }
    }
}
