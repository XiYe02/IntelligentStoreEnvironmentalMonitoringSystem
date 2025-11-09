namespace Zhaoxi.IntelligentStoreEnvironmentalMonitoringSystem
{
    partial class FrmSetting
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSetting));
            this.uiGroupBox1 = new Sunny.UI.UIGroupBox();
            this.txtPort = new Sunny.UI.UITextBox();
            this.txtIP = new Sunny.UI.UIIPTextBox();
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.uiGroupBox2 = new Sunny.UI.UIGroupBox();
            this.dudMax_T = new Sunny.UI.UIDoubleUpDown();
            this.dudMin_T = new Sunny.UI.UIDoubleUpDown();
            this.iudMax_H = new Sunny.UI.UIIntegerUpDown();
            this.iudMin_H = new Sunny.UI.UIIntegerUpDown();
            this.uiLabel7 = new Sunny.UI.UILabel();
            this.uiLabel6 = new Sunny.UI.UILabel();
            this.uiLabel8 = new Sunny.UI.UILabel();
            this.uiLabel5 = new Sunny.UI.UILabel();
            this.uiLabel4 = new Sunny.UI.UILabel();
            this.uiLabel3 = new Sunny.UI.UILabel();
            this.btnConnSave = new Sunny.UI.UIButton();
            this.btnConditionSave = new Sunny.UI.UIButton();
            this.uiLabel9 = new Sunny.UI.UILabel();
            this.cboRegions = new Sunny.UI.UIComboBox();
            this.lblErrMsg = new Sunny.UI.UILabel();
            this.uiGroupBox1.SuspendLayout();
            this.uiGroupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiGroupBox1
            // 
            this.uiGroupBox1.Controls.Add(this.txtPort);
            this.uiGroupBox1.Controls.Add(this.txtIP);
            this.uiGroupBox1.Controls.Add(this.uiLabel2);
            this.uiGroupBox1.Controls.Add(this.uiLabel1);
            this.uiGroupBox1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.uiGroupBox1.Font = new System.Drawing.Font("微软雅黑", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiGroupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.uiGroupBox1.Location = new System.Drawing.Point(55, 89);
            this.uiGroupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiGroupBox1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.uiGroupBox1.RectColor = System.Drawing.Color.Gray;
            this.uiGroupBox1.Size = new System.Drawing.Size(422, 276);
            this.uiGroupBox1.TabIndex = 0;
            this.uiGroupBox1.Text = "通信设置";
            this.uiGroupBox1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtPort
            // 
            this.txtPort.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPort.DoubleValue = 101D;
            this.txtPort.Font = new System.Drawing.Font("微软雅黑", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtPort.IntValue = 101;
            this.txtPort.Location = new System.Drawing.Point(71, 195);
            this.txtPort.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPort.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtPort.Name = "txtPort";
            this.txtPort.Padding = new System.Windows.Forms.Padding(8, 5, 5, 5);
            this.txtPort.RectColor = System.Drawing.Color.Gray;
            this.txtPort.ShowText = false;
            this.txtPort.Size = new System.Drawing.Size(214, 38);
            this.txtPort.TabIndex = 2;
            this.txtPort.Text = "101";
            this.txtPort.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtPort.Watermark = "";
            // 
            // txtIP
            // 
            this.txtIP.FillColor = System.Drawing.Color.WhiteSmoke;
            this.txtIP.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.txtIP.Font = new System.Drawing.Font("微软雅黑", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtIP.Location = new System.Drawing.Point(71, 98);
            this.txtIP.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtIP.MinimumSize = new System.Drawing.Size(1, 1);
            this.txtIP.Name = "txtIP";
            this.txtIP.Padding = new System.Windows.Forms.Padding(1);
            this.txtIP.RectColor = System.Drawing.Color.Gray;
            this.txtIP.ShowText = false;
            this.txtIP.Size = new System.Drawing.Size(214, 34);
            this.txtIP.TabIndex = 1;
            this.txtIP.Text = "192.168.1.50";
            this.txtIP.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtIP.Value = ((System.Net.IPAddress)(resources.GetObject("txtIP.Value")));
            // 
            // uiLabel2
            // 
            this.uiLabel2.AutoSize = true;
            this.uiLabel2.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel2.ForeColor = System.Drawing.Color.Silver;
            this.uiLabel2.Location = new System.Drawing.Point(47, 156);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(54, 20);
            this.uiLabel2.TabIndex = 0;
            this.uiLabel2.Text = "端口号";
            // 
            // uiLabel1
            // 
            this.uiLabel1.AutoSize = true;
            this.uiLabel1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.ForeColor = System.Drawing.Color.Silver;
            this.uiLabel1.Location = new System.Drawing.Point(47, 56);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(67, 20);
            this.uiLabel1.TabIndex = 0;
            this.uiLabel1.Text = "服务器IP";
            // 
            // uiGroupBox2
            // 
            this.uiGroupBox2.Controls.Add(this.cboRegions);
            this.uiGroupBox2.Controls.Add(this.dudMax_T);
            this.uiGroupBox2.Controls.Add(this.dudMin_T);
            this.uiGroupBox2.Controls.Add(this.iudMax_H);
            this.uiGroupBox2.Controls.Add(this.iudMin_H);
            this.uiGroupBox2.Controls.Add(this.uiLabel7);
            this.uiGroupBox2.Controls.Add(this.uiLabel6);
            this.uiGroupBox2.Controls.Add(this.uiLabel8);
            this.uiGroupBox2.Controls.Add(this.uiLabel5);
            this.uiGroupBox2.Controls.Add(this.uiLabel4);
            this.uiGroupBox2.Controls.Add(this.uiLabel9);
            this.uiGroupBox2.Controls.Add(this.uiLabel3);
            this.uiGroupBox2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.uiGroupBox2.Font = new System.Drawing.Font("微软雅黑", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiGroupBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.uiGroupBox2.Location = new System.Drawing.Point(538, 54);
            this.uiGroupBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiGroupBox2.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiGroupBox2.Name = "uiGroupBox2";
            this.uiGroupBox2.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.uiGroupBox2.RectColor = System.Drawing.Color.Gray;
            this.uiGroupBox2.Size = new System.Drawing.Size(473, 311);
            this.uiGroupBox2.TabIndex = 0;
            this.uiGroupBox2.Text = "检测条件设置";
            this.uiGroupBox2.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dudMax_T
            // 
            this.dudMax_T.ButtonFillColor = System.Drawing.Color.Black;
            this.dudMax_T.ButtonFillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.dudMax_T.ButtonFillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.dudMax_T.ButtonRectColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dudMax_T.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dudMax_T.Font = new System.Drawing.Font("微软雅黑", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dudMax_T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dudMax_T.Location = new System.Drawing.Point(246, 146);
            this.dudMax_T.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dudMax_T.Maximum = 50D;
            this.dudMax_T.Minimum = 0D;
            this.dudMax_T.MinimumSize = new System.Drawing.Size(100, 0);
            this.dudMax_T.Name = "dudMax_T";
            this.dudMax_T.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dudMax_T.ShowText = false;
            this.dudMax_T.Size = new System.Drawing.Size(116, 35);
            this.dudMax_T.Step = 0.5D;
            this.dudMax_T.TabIndex = 2;
            this.dudMax_T.Text = "uiDoubleUpDown1";
            this.dudMax_T.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.dudMax_T.Value = 28.5D;
            this.dudMax_T.ValueChanged += new Sunny.UI.UIDoubleUpDown.OnValueChanged(this.dudMax_T_ValueChanged);
            // 
            // dudMin_T
            // 
            this.dudMin_T.ButtonFillColor = System.Drawing.Color.Black;
            this.dudMin_T.ButtonFillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.dudMin_T.ButtonFillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.dudMin_T.ButtonRectColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dudMin_T.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dudMin_T.Font = new System.Drawing.Font("微软雅黑", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dudMin_T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dudMin_T.Location = new System.Drawing.Point(79, 145);
            this.dudMin_T.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dudMin_T.Maximum = 50D;
            this.dudMin_T.Minimum = 0D;
            this.dudMin_T.MinimumSize = new System.Drawing.Size(100, 0);
            this.dudMin_T.Name = "dudMin_T";
            this.dudMin_T.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dudMin_T.ShowText = false;
            this.dudMin_T.Size = new System.Drawing.Size(116, 35);
            this.dudMin_T.Step = 0.5D;
            this.dudMin_T.TabIndex = 2;
            this.dudMin_T.Text = "uiDoubleUpDown1";
            this.dudMin_T.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.dudMin_T.Value = 15.5D;
            this.dudMin_T.ValueChanged += new Sunny.UI.UIDoubleUpDown.OnValueChanged(this.dudMin_T_ValueChanged);
            // 
            // iudMax_H
            // 
            this.iudMax_H.ButtonFillColor = System.Drawing.Color.Black;
            this.iudMax_H.ButtonFillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.iudMax_H.ButtonFillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.iudMax_H.ButtonRectColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.iudMax_H.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.iudMax_H.Font = new System.Drawing.Font("微软雅黑", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.iudMax_H.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.iudMax_H.Location = new System.Drawing.Point(246, 243);
            this.iudMax_H.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.iudMax_H.Maximum = 100;
            this.iudMax_H.Minimum = 0;
            this.iudMax_H.MinimumSize = new System.Drawing.Size(100, 0);
            this.iudMax_H.Name = "iudMax_H";
            this.iudMax_H.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.iudMax_H.ShowText = false;
            this.iudMax_H.Size = new System.Drawing.Size(122, 35);
            this.iudMax_H.Step = 5;
            this.iudMax_H.TabIndex = 1;
            this.iudMax_H.Text = "uiIntegerUpDown1";
            this.iudMax_H.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.iudMax_H.ValueChanged += new Sunny.UI.UIIntegerUpDown.OnValueChanged(this.iudMax_H_ValueChanged);
            // 
            // iudMin_H
            // 
            this.iudMin_H.ButtonFillColor = System.Drawing.Color.Black;
            this.iudMin_H.ButtonFillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.iudMin_H.ButtonFillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.iudMin_H.ButtonRectColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.iudMin_H.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.iudMin_H.Font = new System.Drawing.Font("微软雅黑", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.iudMin_H.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.iudMin_H.Location = new System.Drawing.Point(79, 243);
            this.iudMin_H.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.iudMin_H.Maximum = 100;
            this.iudMin_H.Minimum = 0;
            this.iudMin_H.MinimumSize = new System.Drawing.Size(100, 0);
            this.iudMin_H.Name = "iudMin_H";
            this.iudMin_H.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.iudMin_H.ShowText = false;
            this.iudMin_H.Size = new System.Drawing.Size(122, 35);
            this.iudMin_H.Step = 5;
            this.iudMin_H.TabIndex = 1;
            this.iudMin_H.Text = "uiIntegerUpDown1";
            this.iudMin_H.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.iudMin_H.ValueChanged += new Sunny.UI.UIIntegerUpDown.OnValueChanged(this.iudMin_H_ValueChanged);
            // 
            // uiLabel7
            // 
            this.uiLabel7.AutoSize = true;
            this.uiLabel7.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel7.ForeColor = System.Drawing.Color.Silver;
            this.uiLabel7.Location = new System.Drawing.Point(374, 151);
            this.uiLabel7.Name = "uiLabel7";
            this.uiLabel7.Size = new System.Drawing.Size(32, 27);
            this.uiLabel7.TabIndex = 0;
            this.uiLabel7.Text = "℃";
            // 
            // uiLabel6
            // 
            this.uiLabel6.AutoSize = true;
            this.uiLabel6.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel6.ForeColor = System.Drawing.Color.Silver;
            this.uiLabel6.Location = new System.Drawing.Point(208, 151);
            this.uiLabel6.Name = "uiLabel6";
            this.uiLabel6.Size = new System.Drawing.Size(27, 27);
            this.uiLabel6.TabIndex = 0;
            this.uiLabel6.Text = "~";
            // 
            // uiLabel8
            // 
            this.uiLabel8.AutoSize = true;
            this.uiLabel8.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel8.ForeColor = System.Drawing.Color.Silver;
            this.uiLabel8.Location = new System.Drawing.Point(375, 246);
            this.uiLabel8.Name = "uiLabel8";
            this.uiLabel8.Size = new System.Drawing.Size(31, 27);
            this.uiLabel8.TabIndex = 0;
            this.uiLabel8.Text = "%";
            // 
            // uiLabel5
            // 
            this.uiLabel5.AutoSize = true;
            this.uiLabel5.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel5.ForeColor = System.Drawing.Color.Silver;
            this.uiLabel5.Location = new System.Drawing.Point(208, 248);
            this.uiLabel5.Name = "uiLabel5";
            this.uiLabel5.Size = new System.Drawing.Size(27, 27);
            this.uiLabel5.TabIndex = 0;
            this.uiLabel5.Text = "~";
            // 
            // uiLabel4
            // 
            this.uiLabel4.AutoSize = true;
            this.uiLabel4.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel4.ForeColor = System.Drawing.Color.Silver;
            this.uiLabel4.Location = new System.Drawing.Point(63, 204);
            this.uiLabel4.Name = "uiLabel4";
            this.uiLabel4.Size = new System.Drawing.Size(69, 20);
            this.uiLabel4.TabIndex = 0;
            this.uiLabel4.Text = "湿度设定";
            // 
            // uiLabel3
            // 
            this.uiLabel3.AutoSize = true;
            this.uiLabel3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel3.ForeColor = System.Drawing.Color.Silver;
            this.uiLabel3.Location = new System.Drawing.Point(49, 104);
            this.uiLabel3.Name = "uiLabel3";
            this.uiLabel3.Size = new System.Drawing.Size(69, 20);
            this.uiLabel3.TabIndex = 0;
            this.uiLabel3.Text = "温度设定";
            // 
            // btnConnSave
            // 
            this.btnConnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConnSave.FillColor = System.Drawing.Color.Black;
            this.btnConnSave.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnConnSave.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnConnSave.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnConnSave.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnConnSave.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(238)))));
            this.btnConnSave.Location = new System.Drawing.Point(126, 405);
            this.btnConnSave.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnConnSave.Name = "btnConnSave";
            this.btnConnSave.Radius = 42;
            this.btnConnSave.RectColor = System.Drawing.Color.Gray;
            this.btnConnSave.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnConnSave.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnConnSave.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnConnSave.Size = new System.Drawing.Size(100, 42);
            this.btnConnSave.TabIndex = 1;
            this.btnConnSave.Text = "确定";
            this.btnConnSave.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnConnSave.Click += new System.EventHandler(this.btnConnSave_Click);
            // 
            // btnConditionSave
            // 
            this.btnConditionSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConditionSave.FillColor = System.Drawing.Color.Black;
            this.btnConditionSave.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnConditionSave.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnConditionSave.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnConditionSave.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnConditionSave.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(238)))));
            this.btnConditionSave.Location = new System.Drawing.Point(632, 405);
            this.btnConditionSave.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnConditionSave.Name = "btnConditionSave";
            this.btnConditionSave.Radius = 42;
            this.btnConditionSave.RectColor = System.Drawing.Color.Gray;
            this.btnConditionSave.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnConditionSave.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnConditionSave.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnConditionSave.Size = new System.Drawing.Size(100, 42);
            this.btnConditionSave.TabIndex = 1;
            this.btnConditionSave.Text = "确定";
            this.btnConditionSave.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnConditionSave.Click += new System.EventHandler(this.btnConditionSave_Click);
            // 
            // uiLabel9
            // 
            this.uiLabel9.AutoSize = true;
            this.uiLabel9.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel9.ForeColor = System.Drawing.Color.Silver;
            this.uiLabel9.Location = new System.Drawing.Point(75, 51);
            this.uiLabel9.Name = "uiLabel9";
            this.uiLabel9.Size = new System.Drawing.Size(39, 20);
            this.uiLabel9.TabIndex = 0;
            this.uiLabel9.Text = "区域";
            // 
            // cboRegions
            // 
            this.cboRegions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cboRegions.DataSource = null;
            this.cboRegions.DropDownAutoWidth = true;
            this.cboRegions.FillColor = System.Drawing.Color.White;
            this.cboRegions.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboRegions.ItemHoverColor = System.Drawing.Color.LightGray;
            this.cboRegions.ItemRectColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.cboRegions.ItemSelectBackColor = System.Drawing.Color.DarkSlateGray;
            this.cboRegions.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.cboRegions.Location = new System.Drawing.Point(130, 46);
            this.cboRegions.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboRegions.MinimumSize = new System.Drawing.Size(63, 0);
            this.cboRegions.Name = "cboRegions";
            this.cboRegions.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.cboRegions.RectColor = System.Drawing.Color.DarkSlateGray;
            this.cboRegions.ScrollBarColor = System.Drawing.Color.Teal;
            this.cboRegions.ScrollBarStyleInherited = false;
            this.cboRegions.Size = new System.Drawing.Size(207, 33);
            this.cboRegions.SymbolSize = 24;
            this.cboRegions.TabIndex = 7;
            this.cboRegions.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.cboRegions.Watermark = "";
            this.cboRegions.SelectedIndexChanged += new System.EventHandler(this.cboRegions_SelectedIndexChanged);
            // 
            // lblErrMsg
            // 
            this.lblErrMsg.Font = new System.Drawing.Font("微软雅黑", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblErrMsg.ForeColor = System.Drawing.Color.Red;
            this.lblErrMsg.Location = new System.Drawing.Point(266, 440);
            this.lblErrMsg.Name = "lblErrMsg";
            this.lblErrMsg.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblErrMsg.Size = new System.Drawing.Size(287, 42);
            this.lblErrMsg.TabIndex = 8;
            this.lblErrMsg.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FrmSetting
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.ClientSize = new System.Drawing.Size(1090, 513);
            this.ControlBoxFillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(75)))), ((int)(((byte)(101)))));
            this.Controls.Add(this.lblErrMsg);
            this.Controls.Add(this.btnConditionSave);
            this.Controls.Add(this.btnConnSave);
            this.Controls.Add(this.uiGroupBox2);
            this.Controls.Add(this.uiGroupBox1);
            this.ForeColor = System.Drawing.Color.White;
            this.Name = "FrmSetting";
            this.Padding = new System.Windows.Forms.Padding(0, 40, 0, 0);
            this.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(58)))), ((int)(((byte)(92)))));
            this.ShowIcon = false;
            this.Style = Sunny.UI.UIStyle.Custom;
            this.Text = "系统设置";
            this.TitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(30)))), ((int)(((byte)(40)))));
            this.TitleFont = new System.Drawing.Font("微软雅黑", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.TitleHeight = 40;
            this.ZoomScaleRect = new System.Drawing.Rectangle(19, 19, 1114, 626);
            this.Load += new System.EventHandler(this.FrmSetting_Load);
            this.uiGroupBox1.ResumeLayout(false);
            this.uiGroupBox1.PerformLayout();
            this.uiGroupBox2.ResumeLayout(false);
            this.uiGroupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UIGroupBox uiGroupBox1;
        private Sunny.UI.UIGroupBox uiGroupBox2;
        private Sunny.UI.UITextBox txtPort;
        private Sunny.UI.UIIPTextBox txtIP;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UIDoubleUpDown dudMax_T;
        private Sunny.UI.UIDoubleUpDown dudMin_T;
        private Sunny.UI.UIIntegerUpDown iudMax_H;
        private Sunny.UI.UIIntegerUpDown iudMin_H;
        private Sunny.UI.UILabel uiLabel5;
        private Sunny.UI.UILabel uiLabel7;
        private Sunny.UI.UILabel uiLabel6;
        private Sunny.UI.UILabel uiLabel8;
        private Sunny.UI.UIButton btnConnSave;
        private Sunny.UI.UIButton btnConditionSave;
        private Sunny.UI.UILabel uiLabel9;
        private Sunny.UI.UIComboBox cboRegions;
        private Sunny.UI.UILabel lblErrMsg;
    }
}