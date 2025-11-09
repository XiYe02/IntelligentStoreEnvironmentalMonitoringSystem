namespace Zhaoxi.IntelligentStoreEnvironmentalMonitoringSystem.UControls
{
    partial class UDeviceItems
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
            this.flpList = new Sunny.UI.UIFlowLayoutPanel();
            this.SuspendLayout();
            // 
            // flpList
            // 
            this.flpList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpList.AutoScroll = false;
            this.flpList.BackColor = System.Drawing.Color.Transparent;
            this.flpList.FillColor = System.Drawing.Color.Transparent;
            this.flpList.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpList.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.flpList.Location = new System.Drawing.Point(8, 10);
            this.flpList.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.flpList.MinimumSize = new System.Drawing.Size(1, 1);
            this.flpList.Name = "flpList";
            this.flpList.Padding = new System.Windows.Forms.Padding(2);
            this.flpList.RectSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.None;
            this.flpList.ShowText = false;
            this.flpList.Size = new System.Drawing.Size(288, 329);
            this.flpList.TabIndex = 0;
            this.flpList.Text = null;
            this.flpList.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // UDeviceItems
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.Controls.Add(this.flpList);
            this.Name = "UDeviceItems";
            this.RectSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.None;
            this.Size = new System.Drawing.Size(305, 353);
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UIFlowLayoutPanel flpList;
    }
}
