namespace BUZZER_APP
{
    partial class MainDialog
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainDialog));
            this.bt_Scan = new System.Windows.Forms.Button();
            this.lbox_BLE_list = new System.Windows.Forms.ListBox();
            this.bt_Connect = new System.Windows.Forms.Button();
            this.check_connection_timer = new System.Windows.Forms.Timer(this.components);
            this.scan_timer = new System.Windows.Forms.Timer(this.components);
            this.scan_tick_timer = new System.Windows.Forms.Timer(this.components);
            this.lb_ble_name = new System.Windows.Forms.Label();
            this.TranslateService = new System.Windows.Forms.Timer(this.components);
            this.bt_AutoConnect = new System.Windows.Forms.Button();
            this.reconnect_timer = new System.Windows.Forms.Timer(this.components);
            this.lb_SavedBLE_name = new System.Windows.Forms.Label();
            this.UpdateService = new System.Windows.Forms.Timer(this.components);
            this.bt_clear_auto = new System.Windows.Forms.Button();
            this.bt_demo1 = new System.Windows.Forms.Button();
            this.bt_demo2 = new System.Windows.Forms.Button();
            this.bt_demo3 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lb_player = new System.Windows.Forms.Label();
            this.lb_RESET = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lb_last = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lb_status = new System.Windows.Forms.Label();
            this.tb_delay = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // bt_Scan
            // 
            this.bt_Scan.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_Scan.Location = new System.Drawing.Point(16, 8);
            this.bt_Scan.Name = "bt_Scan";
            this.bt_Scan.Size = new System.Drawing.Size(113, 30);
            this.bt_Scan.TabIndex = 1;
            this.bt_Scan.Text = "SCAN";
            this.bt_Scan.UseVisualStyleBackColor = true;
            this.bt_Scan.Click += new System.EventHandler(this.bt_Scan_Click);
            // 
            // lbox_BLE_list
            // 
            this.lbox_BLE_list.BackColor = System.Drawing.SystemColors.Window;
            this.lbox_BLE_list.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbox_BLE_list.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lbox_BLE_list.FormattingEnabled = true;
            this.lbox_BLE_list.ItemHeight = 18;
            this.lbox_BLE_list.Location = new System.Drawing.Point(16, 44);
            this.lbox_BLE_list.Name = "lbox_BLE_list";
            this.lbox_BLE_list.Size = new System.Drawing.Size(241, 40);
            this.lbox_BLE_list.TabIndex = 3;
            this.lbox_BLE_list.SelectedIndexChanged += new System.EventHandler(this.lbxBLE_SelectedIndexChanged);
            this.lbox_BLE_list.DoubleClick += new System.EventHandler(this.lbox_BLE_list_DoubleClick);
            // 
            // bt_Connect
            // 
            this.bt_Connect.Enabled = false;
            this.bt_Connect.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_Connect.Location = new System.Drawing.Point(135, 8);
            this.bt_Connect.Name = "bt_Connect";
            this.bt_Connect.Size = new System.Drawing.Size(122, 30);
            this.bt_Connect.TabIndex = 2;
            this.bt_Connect.Text = "CONNECT";
            this.bt_Connect.UseVisualStyleBackColor = true;
            this.bt_Connect.Click += new System.EventHandler(this.btConnect_Click);
            // 
            // check_connection_timer
            // 
            this.check_connection_timer.Interval = 3000;
            this.check_connection_timer.Tick += new System.EventHandler(this.check_conenction_timer_Tick);
            // 
            // scan_timer
            // 
            this.scan_timer.Interval = 6000;
            this.scan_timer.Tick += new System.EventHandler(this.scan_timer_Tick);
            // 
            // scan_tick_timer
            // 
            this.scan_tick_timer.Interval = 330;
            this.scan_tick_timer.Tick += new System.EventHandler(this.scan_tick_timer_Tick);
            // 
            // lb_ble_name
            // 
            this.lb_ble_name.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lb_ble_name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_ble_name.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.lb_ble_name.ForeColor = System.Drawing.Color.Blue;
            this.lb_ble_name.Location = new System.Drawing.Point(263, 7);
            this.lb_ble_name.Name = "lb_ble_name";
            this.lb_ble_name.Size = new System.Drawing.Size(165, 31);
            this.lb_ble_name.TabIndex = 52;
            this.lb_ble_name.Text = "***";
            this.lb_ble_name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // TranslateService
            // 
            this.TranslateService.Enabled = true;
            this.TranslateService.Tick += new System.EventHandler(this.TranslateService_Tick);
            // 
            // bt_AutoConnect
            // 
            this.bt_AutoConnect.Enabled = false;
            this.bt_AutoConnect.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_AutoConnect.Location = new System.Drawing.Point(263, 46);
            this.bt_AutoConnect.Name = "bt_AutoConnect";
            this.bt_AutoConnect.Size = new System.Drawing.Size(129, 30);
            this.bt_AutoConnect.TabIndex = 77;
            this.bt_AutoConnect.Text = "Auto Connect";
            this.bt_AutoConnect.UseVisualStyleBackColor = true;
            this.bt_AutoConnect.Click += new System.EventHandler(this.bt_AutoConnect_Click);
            // 
            // reconnect_timer
            // 
            this.reconnect_timer.Interval = 1000;
            this.reconnect_timer.Tick += new System.EventHandler(this.reconnect_timer_Tick);
            // 
            // lb_SavedBLE_name
            // 
            this.lb_SavedBLE_name.BackColor = System.Drawing.SystemColors.Control;
            this.lb_SavedBLE_name.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_SavedBLE_name.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lb_SavedBLE_name.Location = new System.Drawing.Point(263, 82);
            this.lb_SavedBLE_name.Name = "lb_SavedBLE_name";
            this.lb_SavedBLE_name.Size = new System.Drawing.Size(165, 26);
            this.lb_SavedBLE_name.TabIndex = 87;
            this.lb_SavedBLE_name.Text = "BUZZER_LAVANG";
            this.lb_SavedBLE_name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // UpdateService
            // 
            this.UpdateService.Tick += new System.EventHandler(this.UpdateBarService_Tick);
            // 
            // bt_clear_auto
            // 
            this.bt_clear_auto.BackColor = System.Drawing.Color.Tomato;
            this.bt_clear_auto.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_clear_auto.ForeColor = System.Drawing.Color.White;
            this.bt_clear_auto.Location = new System.Drawing.Point(398, 45);
            this.bt_clear_auto.Name = "bt_clear_auto";
            this.bt_clear_auto.Size = new System.Drawing.Size(30, 30);
            this.bt_clear_auto.TabIndex = 88;
            this.bt_clear_auto.Text = "X";
            this.bt_clear_auto.UseVisualStyleBackColor = false;
            this.bt_clear_auto.Click += new System.EventHandler(this.bt_clear_auto_Click);
            // 
            // bt_demo1
            // 
            this.bt_demo1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_demo1.Location = new System.Drawing.Point(12, 254);
            this.bt_demo1.Name = "bt_demo1";
            this.bt_demo1.Size = new System.Drawing.Size(144, 37);
            this.bt_demo1.TabIndex = 90;
            this.bt_demo1.Text = "No lock out";
            this.bt_demo1.UseVisualStyleBackColor = true;
            this.bt_demo1.Click += new System.EventHandler(this.bt_demo1_Click);
            // 
            // bt_demo2
            // 
            this.bt_demo2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_demo2.Location = new System.Drawing.Point(162, 254);
            this.bt_demo2.Name = "bt_demo2";
            this.bt_demo2.Size = new System.Drawing.Size(133, 37);
            this.bt_demo2.TabIndex = 91;
            this.bt_demo2.Text = "LED chasing";
            this.bt_demo2.UseVisualStyleBackColor = true;
            this.bt_demo2.Click += new System.EventHandler(this.bt_demo2_Click);
            // 
            // bt_demo3
            // 
            this.bt_demo3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_demo3.Location = new System.Drawing.Point(301, 254);
            this.bt_demo3.Name = "bt_demo3";
            this.bt_demo3.Size = new System.Drawing.Size(120, 37);
            this.bt_demo3.TabIndex = 92;
            this.bt_demo3.Text = "Blinking";
            this.bt_demo3.UseVisualStyleBackColor = true;
            this.bt_demo3.Click += new System.EventHandler(this.bt_demo3_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(12, 174);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 24);
            this.label1.TabIndex = 93;
            this.label1.Text = "Last";
            // 
            // lb_player
            // 
            this.lb_player.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_player.ForeColor = System.Drawing.Color.Tomato;
            this.lb_player.Location = new System.Drawing.Point(104, 141);
            this.lb_player.Name = "lb_player";
            this.lb_player.Size = new System.Drawing.Size(77, 30);
            this.lb_player.TabIndex = 94;
            this.lb_player.Text = "#00";
            // 
            // lb_RESET
            // 
            this.lb_RESET.BackColor = System.Drawing.SystemColors.Info;
            this.lb_RESET.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_RESET.Font = new System.Drawing.Font("Arial", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_RESET.ForeColor = System.Drawing.Color.Crimson;
            this.lb_RESET.Location = new System.Drawing.Point(12, 303);
            this.lb_RESET.Name = "lb_RESET";
            this.lb_RESET.Size = new System.Drawing.Size(412, 59);
            this.lb_RESET.TabIndex = 96;
            this.lb_RESET.Text = "RESET";
            this.lb_RESET.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_RESET.Click += new System.EventHandler(this.lb_RESET_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(12, 144);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 24);
            this.label2.TabIndex = 97;
            this.label2.Text = "Current";
            // 
            // lb_last
            // 
            this.lb_last.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_last.ForeColor = System.Drawing.Color.Blue;
            this.lb_last.Location = new System.Drawing.Point(104, 171);
            this.lb_last.Name = "lb_last";
            this.lb_last.Size = new System.Drawing.Size(77, 30);
            this.lb_last.TabIndex = 98;
            this.lb_last.Text = "#00";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(262, 139);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(158, 24);
            this.label4.TabIndex = 99;
            this.label4.Text = "Lock out delay";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(12, 213);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 24);
            this.label3.TabIndex = 101;
            this.label3.Text = "Status";
            // 
            // lb_status
            // 
            this.lb_status.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_status.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_status.ForeColor = System.Drawing.Color.Black;
            this.lb_status.Location = new System.Drawing.Point(101, 205);
            this.lb_status.Name = "lb_status";
            this.lb_status.Size = new System.Drawing.Size(320, 37);
            this.lb_status.TabIndex = 102;
            this.lb_status.Text = "Lock out";
            this.lb_status.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tb_delay
            // 
            this.tb_delay.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_delay.ForeColor = System.Drawing.SystemColors.WindowText;
            this.tb_delay.Location = new System.Drawing.Point(262, 166);
            this.tb_delay.MaxLength = 30;
            this.tb_delay.Name = "tb_delay";
            this.tb_delay.ReadOnly = true;
            this.tb_delay.Size = new System.Drawing.Size(159, 35);
            this.tb_delay.TabIndex = 103;
            this.tb_delay.TabStop = false;
            this.tb_delay.Text = "10 s";
            this.tb_delay.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tb_delay.DoubleClick += new System.EventHandler(this.tb_delay_DoubleClick);
            this.tb_delay.KeyUp += new System.Windows.Forms.KeyEventHandler(this.tb_delay_KeyUp);
            this.tb_delay.Leave += new System.EventHandler(this.tb_delay_Leave);
            // 
            // MainDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(434, 372);
            this.Controls.Add(this.tb_delay);
            this.Controls.Add(this.lb_status);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lb_last);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lb_RESET);
            this.Controls.Add(this.lb_player);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.bt_demo3);
            this.Controls.Add(this.bt_demo2);
            this.Controls.Add(this.bt_demo1);
            this.Controls.Add(this.bt_clear_auto);
            this.Controls.Add(this.lb_SavedBLE_name);
            this.Controls.Add(this.bt_AutoConnect);
            this.Controls.Add(this.lb_ble_name);
            this.Controls.Add(this.bt_Connect);
            this.Controls.Add(this.lbox_BLE_list);
            this.Controls.Add(this.bt_Scan);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GAMESHOW BUZZER APP";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResizeBegin += new System.EventHandler(this.MainDialog_ResizeBegin);
            this.ResizeEnd += new System.EventHandler(this.MainDialog_ResizeEnd);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        public System.Windows.Forms.Button bt_Scan;
        public System.Windows.Forms.ListBox lbox_BLE_list;
        public System.Windows.Forms.Button bt_Connect;
        private System.Windows.Forms.Timer check_connection_timer;
        private System.Windows.Forms.Timer scan_timer;
        private System.Windows.Forms.Timer scan_tick_timer;
        private System.Windows.Forms.Label lb_ble_name;
        private System.Windows.Forms.Timer TranslateService;
        public System.Windows.Forms.Button bt_AutoConnect;
        private System.Windows.Forms.Timer reconnect_timer;
        private System.Windows.Forms.Label lb_SavedBLE_name;
        private System.Windows.Forms.Timer UpdateService;
        public System.Windows.Forms.Button bt_clear_auto;
        private System.Windows.Forms.Button bt_demo1;
        private System.Windows.Forms.Button bt_demo2;
        private System.Windows.Forms.Button bt_demo3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lb_player;
        private System.Windows.Forms.Label lb_RESET;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lb_last;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lb_status;
        private System.Windows.Forms.TextBox tb_delay;
    }
}