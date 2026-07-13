namespace XiahPacketLogger
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.attachToProcessToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.resetKeyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.resetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.list_interfaces = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.list_log = new System.Windows.Forms.ListView();
            this.logDate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.logText = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.stop_Button = new System.Windows.Forms.Button();
            this.port_dropbox = new System.Windows.Forms.ComboBox();
            this.list_packets = new System.Windows.Forms.ListView();
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.packet_hexBox = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.list_filter = new System.Windows.Forms.ListView();
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader9 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.disablefilter_button = new System.Windows.Forms.Button();
            this.disableallfilter_button = new System.Windows.Forms.Button();
            this.addfilter_button = new System.Windows.Forms.Button();
            this.clearlog_button = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(1655, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.attachToProcessToolStripMenuItem,
            this.resetKeyToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(44, 24);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // attachToProcessToolStripMenuItem
            // 
            this.attachToProcessToolStripMenuItem.Name = "attachToProcessToolStripMenuItem";
            this.attachToProcessToolStripMenuItem.Size = new System.Drawing.Size(199, 26);
            this.attachToProcessToolStripMenuItem.Text = "Attach to process";
            this.attachToProcessToolStripMenuItem.Click += new System.EventHandler(this.attachToProcessToolStripMenuItem_Click);
            // 
            // resetKeyToolStripMenuItem
            // 
            this.resetKeyToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.helpToolStripMenuItem,
            this.resetToolStripMenuItem});
            this.resetKeyToolStripMenuItem.Name = "resetKeyToolStripMenuItem";
            this.resetKeyToolStripMenuItem.Size = new System.Drawing.Size(199, 26);
            this.resetKeyToolStripMenuItem.Text = "Reset key";
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(120, 26);
            this.helpToolStripMenuItem.Text = "Help";
            this.helpToolStripMenuItem.Click += new System.EventHandler(this.helpToolStripMenuItem_Click);
            // 
            // resetToolStripMenuItem
            // 
            this.resetToolStripMenuItem.Name = "resetToolStripMenuItem";
            this.resetToolStripMenuItem.Size = new System.Drawing.Size(120, 26);
            this.resetToolStripMenuItem.Text = "Reset";
            this.resetToolStripMenuItem.Click += new System.EventHandler(this.resetToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(199, 26);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // list_interfaces
            // 
            this.list_interfaces.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1});
            this.list_interfaces.Location = new System.Drawing.Point(0, 64);
            this.list_interfaces.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.list_interfaces.Name = "list_interfaces";
            this.list_interfaces.Size = new System.Drawing.Size(572, 101);
            this.list_interfaces.TabIndex = 1;
            this.list_interfaces.TabStop = false;
            this.list_interfaces.UseCompatibleStateImageBehavior = false;
            this.list_interfaces.View = System.Windows.Forms.View.Details;
            this.list_interfaces.ItemSelectionChanged += new System.Windows.Forms.ListViewItemSelectionChangedEventHandler(this.list_interfaces_ItemSelectionChanged);
            this.list_interfaces.SelectedIndexChanged += new System.EventHandler(this.list_interfaces_SelectedIndexChanged);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Interfaces";
            this.columnHeader1.Width = 426;
            // 
            // list_log
            // 
            this.list_log.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.logDate,
            this.logText});
            this.list_log.Location = new System.Drawing.Point(0, 174);
            this.list_log.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.list_log.Name = "list_log";
            this.list_log.Size = new System.Drawing.Size(572, 174);
            this.list_log.TabIndex = 2;
            this.list_log.TabStop = false;
            this.list_log.UseCompatibleStateImageBehavior = false;
            this.list_log.View = System.Windows.Forms.View.Details;
            // 
            // logDate
            // 
            this.logDate.Text = "Date";
            this.logDate.Width = 110;
            // 
            // logText
            // 
            this.logText.Text = "Log";
            this.logText.Width = 316;
            // 
            // stop_Button
            // 
            this.stop_Button.Enabled = false;
            this.stop_Button.Location = new System.Drawing.Point(16, 33);
            this.stop_Button.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.stop_Button.Name = "stop_Button";
            this.stop_Button.Size = new System.Drawing.Size(107, 30);
            this.stop_Button.TabIndex = 4;
            this.stop_Button.TabStop = false;
            this.stop_Button.Text = "Stop";
            this.stop_Button.UseVisualStyleBackColor = true;
            this.stop_Button.Click += new System.EventHandler(this.stop_Button_Click);
            // 
            // port_dropbox
            // 
            this.port_dropbox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.port_dropbox.FormattingEnabled = true;
            this.port_dropbox.Items.AddRange(new object[] {
            "Login Server",
            "Channel Server"});
            this.port_dropbox.Location = new System.Drawing.Point(48, 4);
            this.port_dropbox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.port_dropbox.Name = "port_dropbox";
            this.port_dropbox.Size = new System.Drawing.Size(160, 24);
            this.port_dropbox.TabIndex = 5;
            this.port_dropbox.TabStop = false;
            this.port_dropbox.Tag = "";
            this.port_dropbox.SelectedIndexChanged += new System.EventHandler(this.port_dropbox_SelectedIndexChanged);
            // 
            // list_packets
            // 
            this.list_packets.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader6});
            this.list_packets.FullRowSelect = true;
            this.list_packets.Location = new System.Drawing.Point(581, 64);
            this.list_packets.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.list_packets.Name = "list_packets";
            this.list_packets.Size = new System.Drawing.Size(681, 282);
            this.list_packets.TabIndex = 10;
            this.list_packets.UseCompatibleStateImageBehavior = false;
            this.list_packets.View = System.Windows.Forms.View.Details;
            this.list_packets.SelectedIndexChanged += new System.EventHandler(this.list_packets_SelectedIndexChanged);
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Packet";
            this.columnHeader2.Width = 55;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Source";
            this.columnHeader3.Width = 150;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Destination";
            this.columnHeader4.Width = 150;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Size";
            this.columnHeader5.Width = 45;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "Function";
            // 
            // packet_hexBox
            // 
            this.packet_hexBox.BackColor = System.Drawing.SystemColors.Window;
            this.packet_hexBox.Location = new System.Drawing.Point(0, 370);
            this.packet_hexBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.packet_hexBox.Name = "packet_hexBox";
            this.packet_hexBox.ReadOnly = true;
            this.packet_hexBox.Size = new System.Drawing.Size(1263, 239);
            this.packet_hexBox.TabIndex = 11;
            this.packet_hexBox.Text = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FloralWhite;
            this.label1.Location = new System.Drawing.Point(0, 352);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 17);
            this.label1.TabIndex = 12;
            this.label1.Text = "Packet hex view";
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.BackColor = System.Drawing.Color.Transparent;
            this.linkLabel1.Location = new System.Drawing.Point(1132, 352);
            this.linkLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(112, 17);
            this.linkLabel1.TabIndex = 13;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "www.xiahdev.org";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // list_filter
            // 
            this.list_filter.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader7,
            this.columnHeader8,
            this.columnHeader9});
            this.list_filter.Location = new System.Drawing.Point(1272, 64);
            this.list_filter.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.list_filter.Name = "list_filter";
            this.list_filter.Size = new System.Drawing.Size(365, 546);
            this.list_filter.TabIndex = 14;
            this.list_filter.UseCompatibleStateImageBehavior = false;
            this.list_filter.View = System.Windows.Forms.View.Details;
            this.list_filter.SelectedIndexChanged += new System.EventHandler(this.list_filter_SelectedIndexChanged);
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "PacketName";
            this.columnHeader7.Width = 130;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "PacketID";
            this.columnHeader8.Width = 58;
            // 
            // columnHeader9
            // 
            this.columnHeader9.Text = "Filter";
            // 
            // disablefilter_button
            // 
            this.disablefilter_button.Location = new System.Drawing.Point(1409, 33);
            this.disablefilter_button.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.disablefilter_button.Name = "disablefilter_button";
            this.disablefilter_button.Size = new System.Drawing.Size(111, 30);
            this.disablefilter_button.TabIndex = 15;
            this.disablefilter_button.Text = "Disable filter";
            this.disablefilter_button.UseVisualStyleBackColor = true;
            this.disablefilter_button.Click += new System.EventHandler(this.disablefilter_button_Click);
            // 
            // disableallfilter_button
            // 
            this.disableallfilter_button.Location = new System.Drawing.Point(1528, 33);
            this.disableallfilter_button.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.disableallfilter_button.Name = "disableallfilter_button";
            this.disableallfilter_button.Size = new System.Drawing.Size(111, 30);
            this.disableallfilter_button.TabIndex = 16;
            this.disableallfilter_button.Text = "Disable all";
            this.disableallfilter_button.UseVisualStyleBackColor = true;
            this.disableallfilter_button.Click += new System.EventHandler(this.disableallfilter_button_Click);
            // 
            // addfilter_button
            // 
            this.addfilter_button.Location = new System.Drawing.Point(1272, 33);
            this.addfilter_button.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.addfilter_button.Name = "addfilter_button";
            this.addfilter_button.Size = new System.Drawing.Size(129, 30);
            this.addfilter_button.TabIndex = 17;
            this.addfilter_button.Text = "Add filter";
            this.addfilter_button.UseVisualStyleBackColor = true;
            this.addfilter_button.Click += new System.EventHandler(this.addfilter_button_Click);
            // 
            // clearlog_button
            // 
            this.clearlog_button.Location = new System.Drawing.Point(581, 34);
            this.clearlog_button.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.clearlog_button.Name = "clearlog_button";
            this.clearlog_button.Size = new System.Drawing.Size(100, 28);
            this.clearlog_button.TabIndex = 18;
            this.clearlog_button.Text = "Clear log";
            this.clearlog_button.UseVisualStyleBackColor = true;
            this.clearlog_button.Click += new System.EventHandler(this.clearlog_button_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GrayText;
            this.ClientSize = new System.Drawing.Size(1655, 619);
            this.Controls.Add(this.clearlog_button);
            this.Controls.Add(this.addfilter_button);
            this.Controls.Add(this.disableallfilter_button);
            this.Controls.Add(this.disablefilter_button);
            this.Controls.Add(this.list_filter);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.packet_hexBox);
            this.Controls.Add(this.list_packets);
            this.Controls.Add(this.port_dropbox);
            this.Controls.Add(this.stop_Button);
            this.Controls.Add(this.list_log);
            this.Controls.Add(this.list_interfaces);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Xiah PacketLogger";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem attachToProcessToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ListView list_interfaces;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ListView list_log;
        private System.Windows.Forms.ColumnHeader logDate;
        private System.Windows.Forms.ColumnHeader logText;
        private System.Windows.Forms.Button stop_Button;
        private System.Windows.Forms.ComboBox port_dropbox;
        private System.Windows.Forms.ListView list_packets;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.RichTextBox packet_hexBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.ToolStripMenuItem resetKeyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem resetToolStripMenuItem;
        private System.Windows.Forms.ListView list_filter;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.ColumnHeader columnHeader8;
        private System.Windows.Forms.Button disablefilter_button;
        private System.Windows.Forms.Button disableallfilter_button;
        private System.Windows.Forms.Button addfilter_button;
        private System.Windows.Forms.ColumnHeader columnHeader9;
        private System.Windows.Forms.Button clearlog_button;


    }
}

