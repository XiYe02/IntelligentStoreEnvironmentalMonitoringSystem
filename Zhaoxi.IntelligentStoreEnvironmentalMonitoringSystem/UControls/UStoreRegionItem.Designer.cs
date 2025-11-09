namespace Zhaoxi.IntelligentStoreEnvironmentalMonitoringSystem.UControls
{
    partial class UStoreRegionItem
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.panelRegion = new Sunny.UI.UIPanel();
            this.lightState = new Sunny.UI.UILight();
            this.lblState = new Sunny.UI.UILabel();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.panelRegion.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelRegion
            // 
            this.panelRegion.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelRegion.BackColor = System.Drawing.Color.Transparent;
            this.panelRegion.Controls.Add(this.lightState);
            this.panelRegion.Controls.Add(this.lblState);
            this.panelRegion.Controls.Add(this.uiLabel1);
            this.panelRegion.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(46)))), ((int)(((byte)(51)))));
            this.panelRegion.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(77)))), ((int)(((byte)(91)))));
            this.panelRegion.FillColorGradient = true;
            this.panelRegion.FillColorGradientDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.panelRegion.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.panelRegion.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.panelRegion.Location = new System.Drawing.Point(2, 2);
            this.panelRegion.Margin = new System.Windows.Forms.Padding(8, 5, 8, 5);
            this.panelRegion.MinimumSize = new System.Drawing.Size(1, 1);
            this.panelRegion.Name = "panelRegion";
            this.panelRegion.Padding = new System.Windows.Forms.Padding(10, 5, 0, 0);
            this.panelRegion.RectColor = System.Drawing.Color.Gray;
            this.panelRegion.Size = new System.Drawing.Size(184, 84);
            this.panelRegion.TabIndex = 0;
            this.panelRegion.Text = "仓库-01区";
            this.panelRegion.TextAlignment = System.Drawing.ContentAlignment.TopLeft;
            this.panelRegion.Click += new System.EventHandler(this.panelRegion_Click);
            // 
            // lightState
            // 
            this.lightState.BackColor = System.Drawing.Color.Transparent;
            this.lightState.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lightState.Location = new System.Drawing.Point(132, 33);
            this.lightState.MinimumSize = new System.Drawing.Size(1, 1);
            this.lightState.Name = "lightState";
            this.lightState.OffColor = System.Drawing.Color.Gray;
            this.lightState.OnColor = System.Drawing.Color.Yellow;
            this.lightState.Radius = 35;
            this.lightState.Size = new System.Drawing.Size(35, 35);
            this.lightState.State = Sunny.UI.UILightState.Off;
            this.lightState.TabIndex = 2;
            this.lightState.Text = "uiLight1";
            // 
            // lblState
            // 
            this.lblState.AutoSize = true;
            this.lblState.BackColor = System.Drawing.Color.Transparent;
            this.lblState.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblState.ForeColor = System.Drawing.Color.Gold;
            this.lblState.Location = new System.Drawing.Point(67, 48);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(39, 20);
            this.lblState.TabIndex = 1;
            this.lblState.Text = "满仓";
            // 
            // uiLabel1
            // 
            this.uiLabel1.AutoSize = true;
            this.uiLabel1.BackColor = System.Drawing.Color.Transparent;
            this.uiLabel1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.ForeColor = System.Drawing.Color.Silver;
            this.uiLabel1.Location = new System.Drawing.Point(16, 48);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(54, 20);
            this.uiLabel1.TabIndex = 0;
            this.uiLabel1.Text = "状态：";
            // 
            // UStoreRegionItem
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.panelRegion);
            this.FillColor = System.Drawing.Color.Transparent;
            this.Name = "UStoreRegionItem";
            this.RadiusSides = Sunny.UI.UICornerRadiusSides.None;
            this.RectSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.None;
            this.Size = new System.Drawing.Size(188, 89);
            this.panelRegion.ResumeLayout(false);
            this.panelRegion.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UIPanel panelRegion;
        private Sunny.UI.UILabel lblState;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UILight lightState;
    }
}
