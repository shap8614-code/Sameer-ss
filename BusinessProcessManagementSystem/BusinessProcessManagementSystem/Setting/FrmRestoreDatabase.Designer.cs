namespace BusinessProcessManagementSystem.Setting
{
    partial class FrmRestoreDatabase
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
            this.Panel1 = new System.Windows.Forms.Panel();
            this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnHelp = new System.Windows.Forms.ToolStripButton();
            this.btnSettings = new System.Windows.Forms.ToolStripButton();
            this.ToolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.Panel8 = new System.Windows.Forms.Panel();
            this.lblConfirmMessage = new System.Windows.Forms.Label();
            this.PicMessage = new System.Windows.Forms.PictureBox();
            this.Panel6 = new System.Windows.Forms.Panel();
            this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
            this.btn_Show = new System.Windows.Forms.ToolStripButton();
            this.ToolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.btn_brows = new System.Windows.Forms.ToolStripButton();
            this.ToolStripSeparator9 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.ToolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.txtNevigate = new System.Windows.Forms.ToolStripTextBox();
            this.Panel2 = new System.Windows.Forms.Panel();
            this.ListView1 = new System.Windows.Forms.ListView();
            this.colBackupName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Col2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Col3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Panel3 = new System.Windows.Forms.Panel();
            this.Label1 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.GroupBox1 = new System.Windows.Forms.GroupBox();
            this.Button2 = new System.Windows.Forms.Button();
            this.Button1 = new System.Windows.Forms.Button();
            this.TextBox1 = new System.Windows.Forms.TextBox();
            this.Panel1.SuspendLayout();
            this.ToolStrip1.SuspendLayout();
            this.Panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PicMessage)).BeginInit();
            this.Panel6.SuspendLayout();
            this.ToolStrip2.SuspendLayout();
            this.Panel2.SuspendLayout();
            this.Panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.GroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Panel1
            // 
            this.Panel1.Controls.Add(this.ToolStrip1);
            this.Panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.Panel1.Location = new System.Drawing.Point(0, 0);
            this.Panel1.Name = "Panel1";
            this.Panel1.Size = new System.Drawing.Size(654, 41);
            this.Panel1.TabIndex = 12;
            // 
            // ToolStrip1
            // 
            this.ToolStrip1.BackColor = System.Drawing.Color.Teal;
            this.ToolStrip1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnHelp,
            this.btnSettings,
            this.ToolStripLabel1});
            this.ToolStrip1.Location = new System.Drawing.Point(0, 0);
            this.ToolStrip1.Name = "ToolStrip1";
            this.ToolStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.ToolStrip1.Size = new System.Drawing.Size(654, 41);
            this.ToolStrip1.TabIndex = 0;
            this.ToolStrip1.Text = "ToolStrip1";
            // 
            // btnHelp
            // 
            this.btnHelp.AutoSize = false;
            this.btnHelp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnHelp.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(31, 31);
            this.btnHelp.ToolTipText = "مساعده";
            // 
            // btnSettings
            // 
            this.btnSettings.AutoSize = false;
            this.btnSettings.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnSettings.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(31, 31);
            this.btnSettings.ToolTipText = "إعدادات النسخ الاحتياطي";
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // ToolStripLabel1
            // 
            this.ToolStripLabel1.AutoSize = false;
            this.ToolStripLabel1.Font = new System.Drawing.Font("Sakkal Majalla", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ToolStripLabel1.ForeColor = System.Drawing.Color.White;
            this.ToolStripLabel1.Name = "ToolStripLabel1";
            this.ToolStripLabel1.Size = new System.Drawing.Size(520, 34);
            this.ToolStripLabel1.Text = "إسترجاع النُسخ الإحتياطيه";
            // 
            // Panel8
            // 
            this.Panel8.BackColor = System.Drawing.SystemColors.ControlLight;
            this.Panel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Panel8.Controls.Add(this.lblConfirmMessage);
            this.Panel8.Controls.Add(this.PicMessage);
            this.Panel8.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.Panel8.Location = new System.Drawing.Point(0, 481);
            this.Panel8.Name = "Panel8";
            this.Panel8.Size = new System.Drawing.Size(654, 30);
            this.Panel8.TabIndex = 15;
            // 
            // lblConfirmMessage
            // 
            this.lblConfirmMessage.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblConfirmMessage.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmMessage.ForeColor = System.Drawing.Color.Black;
            this.lblConfirmMessage.Location = new System.Drawing.Point(311, 0);
            this.lblConfirmMessage.Name = "lblConfirmMessage";
            this.lblConfirmMessage.Size = new System.Drawing.Size(315, 28);
            this.lblConfirmMessage.TabIndex = 2;
            this.lblConfirmMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // PicMessage
            // 
            this.PicMessage.Dock = System.Windows.Forms.DockStyle.Right;
            this.PicMessage.Location = new System.Drawing.Point(626, 0);
            this.PicMessage.Name = "PicMessage";
            this.PicMessage.Size = new System.Drawing.Size(26, 28);
            this.PicMessage.TabIndex = 0;
            this.PicMessage.TabStop = false;
            // 
            // Panel6
            // 
            this.Panel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Panel6.Controls.Add(this.ToolStrip2);
            this.Panel6.Dock = System.Windows.Forms.DockStyle.Top;
            this.Panel6.Location = new System.Drawing.Point(0, 41);
            this.Panel6.Name = "Panel6";
            this.Panel6.Size = new System.Drawing.Size(654, 36);
            this.Panel6.TabIndex = 527;
            // 
            // ToolStrip2
            // 
            this.ToolStrip2.AutoSize = false;
            this.ToolStrip2.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ToolStrip2.Font = new System.Drawing.Font("Sakkal Majalla", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btn_Show,
            this.ToolStripSeparator6,
            this.btn_brows,
            this.ToolStripSeparator9,
            this.ToolStripButton2,
            this.ToolStripSeparator4,
            this.txtNevigate});
            this.ToolStrip2.Location = new System.Drawing.Point(0, 0);
            this.ToolStrip2.Name = "ToolStrip2";
            this.ToolStrip2.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.ToolStrip2.Size = new System.Drawing.Size(652, 34);
            this.ToolStrip2.TabIndex = 4;
            this.ToolStrip2.Text = "ToolStrip2";
            // 
            // btn_Show
            // 
            this.btn_Show.ForeColor = System.Drawing.Color.Black;
            this.btn_Show.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Show.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btn_Show.Name = "btn_Show";
            this.btn_Show.Size = new System.Drawing.Size(49, 31);
            this.btn_Show.Text = "عرض";
            this.btn_Show.ToolTipText = "عرض النسخ الاحتياطية";
            // 
            // ToolStripSeparator6
            // 
            this.ToolStripSeparator6.Name = "ToolStripSeparator6";
            this.ToolStripSeparator6.Size = new System.Drawing.Size(6, 34);
            // 
            // btn_brows
            // 
            this.btn_brows.ForeColor = System.Drawing.Color.Black;
            this.btn_brows.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btn_brows.Name = "btn_brows";
            this.btn_brows.Size = new System.Drawing.Size(72, 31);
            this.btn_brows.Text = "استعراض";
            // 
            // ToolStripSeparator9
            // 
            this.ToolStripSeparator9.Name = "ToolStripSeparator9";
            this.ToolStripSeparator9.Size = new System.Drawing.Size(6, 34);
            // 
            // ToolStripButton2
            // 
            this.ToolStripButton2.ForeColor = System.Drawing.Color.Black;
            this.ToolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ToolStripButton2.Name = "ToolStripButton2";
            this.ToolStripButton2.Size = new System.Drawing.Size(48, 31);
            this.ToolStripButton2.Text = "إغلاق";
            this.ToolStripButton2.ToolTipText = "خروج ";
            // 
            // ToolStripSeparator4
            // 
            this.ToolStripSeparator4.Name = "ToolStripSeparator4";
            this.ToolStripSeparator4.Size = new System.Drawing.Size(6, 34);
            // 
            // txtNevigate
            // 
            this.txtNevigate.BackColor = System.Drawing.Color.White;
            this.txtNevigate.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNevigate.Name = "txtNevigate";
            this.txtNevigate.Size = new System.Drawing.Size(380, 34);
            this.txtNevigate.TextBoxTextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Panel2
            // 
            this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.Panel2.Controls.Add(this.ListView1);
            this.Panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.Panel2.Location = new System.Drawing.Point(0, 77);
            this.Panel2.Name = "Panel2";
            this.Panel2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Panel2.Size = new System.Drawing.Size(654, 279);
            this.Panel2.TabIndex = 533;
            // 
            // ListView1
            // 
            this.ListView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colBackupName,
            this.Col2,
            this.Col3});
            this.ListView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ListView1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ListView1.FullRowSelect = true;
            this.ListView1.GridLines = true;
            this.ListView1.HideSelection = false;
            this.ListView1.Location = new System.Drawing.Point(0, 0);
            this.ListView1.Name = "ListView1";
            this.ListView1.Size = new System.Drawing.Size(650, 275);
            this.ListView1.TabIndex = 1;
            this.ListView1.UseCompatibleStateImageBehavior = false;
            this.ListView1.View = System.Windows.Forms.View.Details;
            // 
            // colBackupName
            // 
            this.colBackupName.Text = "";
            this.colBackupName.Width = 27;
            // 
            // Col2
            // 
            this.Col2.Text = "BackupName";
            this.Col2.Width = 332;
            // 
            // Col3
            // 
            this.Col3.Text = "Backup Date";
            this.Col3.Width = 198;
            // 
            // Panel3
            // 
            this.Panel3.Controls.Add(this.Label1);
            this.Panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.Panel3.Location = new System.Drawing.Point(0, 356);
            this.Panel3.Name = "Panel3";
            this.Panel3.Size = new System.Drawing.Size(654, 27);
            this.Panel3.TabIndex = 534;
            // 
            // Label1
            // 
            this.Label1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.Location = new System.Drawing.Point(3, 3);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(280, 18);
            this.Label1.TabIndex = 0;
            this.Label1.Text = "....";
            this.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.GroupBox1);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(0, 383);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(654, 98);
            this.panel4.TabIndex = 535;
            // 
            // GroupBox1
            // 
            this.GroupBox1.Controls.Add(this.Button2);
            this.GroupBox1.Controls.Add(this.Button1);
            this.GroupBox1.Controls.Add(this.TextBox1);
            this.GroupBox1.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GroupBox1.Location = new System.Drawing.Point(6, 0);
            this.GroupBox1.Name = "GroupBox1";
            this.GroupBox1.Size = new System.Drawing.Size(642, 95);
            this.GroupBox1.TabIndex = 11;
            this.GroupBox1.TabStop = false;
            this.GroupBox1.Text = "مسار النسخة الاحتياطيه";
            // 
            // Button2
            // 
            this.Button2.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Button2.Location = new System.Drawing.Point(59, 56);
            this.Button2.Name = "Button2";
            this.Button2.Size = new System.Drawing.Size(153, 34);
            this.Button2.TabIndex = 16;
            this.Button2.Text = "إستعادة النسخه ";
            this.Button2.UseVisualStyleBackColor = true;
            // 
            // Button1
            // 
            this.Button1.FlatAppearance.BorderSize = 0;
            this.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Button1.Location = new System.Drawing.Point(12, 25);
            this.Button1.Name = "Button1";
            this.Button1.Size = new System.Drawing.Size(37, 23);
            this.Button1.TabIndex = 1;
            this.Button1.UseVisualStyleBackColor = true;
            // 
            // TextBox1
            // 
            this.TextBox1.BackColor = System.Drawing.Color.AliceBlue;
            this.TextBox1.Location = new System.Drawing.Point(59, 27);
            this.TextBox1.Name = "TextBox1";
            this.TextBox1.Size = new System.Drawing.Size(561, 23);
            this.TextBox1.TabIndex = 0;
            // 
            // FrmRestoreDatabase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(654, 511);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.Panel3);
            this.Controls.Add(this.Panel2);
            this.Controls.Add(this.Panel6);
            this.Controls.Add(this.Panel8);
            this.Controls.Add(this.Panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmRestoreDatabase";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "إسترجاع النُسخ الإحتياطيه";
            this.Load += new System.EventHandler(this.FrmRestoreDatabase_Load);
            this.Panel1.ResumeLayout(false);
            this.Panel1.PerformLayout();
            this.ToolStrip1.ResumeLayout(false);
            this.ToolStrip1.PerformLayout();
            this.Panel8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PicMessage)).EndInit();
            this.Panel6.ResumeLayout(false);
            this.ToolStrip2.ResumeLayout(false);
            this.ToolStrip2.PerformLayout();
            this.Panel2.ResumeLayout(false);
            this.Panel3.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.GroupBox1.ResumeLayout(false);
            this.GroupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.Panel Panel1;
        internal System.Windows.Forms.ToolStrip ToolStrip1;
        internal System.Windows.Forms.ToolStripButton btnHelp;
        internal System.Windows.Forms.ToolStripButton btnSettings;
        internal System.Windows.Forms.ToolStripLabel ToolStripLabel1;
        internal System.Windows.Forms.Panel Panel8;
        internal System.Windows.Forms.Label lblConfirmMessage;
        internal System.Windows.Forms.PictureBox PicMessage;
        internal System.Windows.Forms.Panel Panel6;
        internal System.Windows.Forms.ToolStrip ToolStrip2;
        internal System.Windows.Forms.ToolStripButton btn_Show;
        internal System.Windows.Forms.ToolStripSeparator ToolStripSeparator6;
        internal System.Windows.Forms.ToolStripButton btn_brows;
        internal System.Windows.Forms.ToolStripSeparator ToolStripSeparator9;
        internal System.Windows.Forms.ToolStripButton ToolStripButton2;
        internal System.Windows.Forms.ToolStripSeparator ToolStripSeparator4;
        internal System.Windows.Forms.ToolStripTextBox txtNevigate;
        internal System.Windows.Forms.Panel Panel2;
        internal System.Windows.Forms.ListView ListView1;
        internal System.Windows.Forms.ColumnHeader colBackupName;
        internal System.Windows.Forms.ColumnHeader Col2;
        internal System.Windows.Forms.ColumnHeader Col3;
        internal System.Windows.Forms.Panel Panel3;
        internal System.Windows.Forms.Label Label1;
        private System.Windows.Forms.Panel panel4;
        internal System.Windows.Forms.GroupBox GroupBox1;
        internal System.Windows.Forms.Button Button2;
        internal System.Windows.Forms.Button Button1;
        internal System.Windows.Forms.TextBox TextBox1;
    }
}