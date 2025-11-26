namespace Tp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            listViewFiles = new ListView();
            treeViewFolders = new TreeView();
            txtPath = new TextBox();
            btnUp = new Button();
            textBox1 = new TextBox();
            imageListIcons = new ImageList(components);
            button1 = new Button();
            toolStrip1 = new ToolStrip();
            btnZip = new ToolStripButton();
            btnUnzip = new ToolStripButton();
            btnShare = new ToolStripButton();
            SeparatorReseau = new ToolStripSeparator();
            Autre = new ToolStripSeparator();
            toolStripButton1 = new ToolStripButton();
            toolStripButton2 = new ToolStripButton();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // listViewFiles
            // 
            listViewFiles.BackColor = Color.FromArgb(192, 192, 255);
            listViewFiles.BorderStyle = BorderStyle.None;
            listViewFiles.Location = new Point(219, 134);
            listViewFiles.Name = "listViewFiles";
            listViewFiles.Size = new Size(580, 344);
            listViewFiles.TabIndex = 0;
            listViewFiles.UseCompatibleStateImageBehavior = false;
            listViewFiles.View = View.Details;
            listViewFiles.SelectedIndexChanged += listViewFiles_SelectedIndexChanged;
            listViewFiles.MouseDoubleClick += listViewFiles_MouseDoubleClick;
            // 
            // treeViewFolders
            // 
            treeViewFolders.BackColor = Color.FromArgb(192, 192, 255);
            treeViewFolders.BorderStyle = BorderStyle.None;
            treeViewFolders.Location = new Point(12, 134);
            treeViewFolders.Name = "treeViewFolders";
            treeViewFolders.Size = new Size(201, 344);
            treeViewFolders.TabIndex = 1;
            treeViewFolders.BeforeExpand += treeViewFolders_BeforeExpand;
            treeViewFolders.AfterSelect += treeViewFolders_AfterSelect;
            // 
            // txtPath
            // 
            txtPath.BackColor = Color.FromArgb(192, 192, 255);
            txtPath.BorderStyle = BorderStyle.FixedSingle;
            txtPath.Location = new Point(43, 105);
            txtPath.Name = "txtPath";
            txtPath.Size = new Size(756, 23);
            txtPath.TabIndex = 3;
            txtPath.TextChanged += txtPath_TextChanged;
            // 
            // btnUp
            // 
            btnUp.BackgroundImage = Properties.Resources.Capture_d_écran_2025_11_23_001400;
            btnUp.BackgroundImageLayout = ImageLayout.Stretch;
            btnUp.Cursor = Cursors.Hand;
            btnUp.FlatStyle = FlatStyle.Popup;
            btnUp.Location = new Point(12, 105);
            btnUp.Name = "btnUp";
            btnUp.Size = new Size(25, 23);
            btnUp.TabIndex = 5;
            btnUp.UseVisualStyleBackColor = true;
            btnUp.Click += btnUp_Click;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Cursor = Cursors.IBeam;
            textBox1.Font = new Font("Book Antiqua", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(23, 81);
            textBox1.Margin = new Padding(1);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(257, 20);
            textBox1.TabIndex = 6;
            textBox1.Text = "Archiver     Extraire      Partager ";
            // 
            // imageListIcons
            // 
            imageListIcons.ColorDepth = ColorDepth.Depth32Bit;
            imageListIcons.ImageStream = (ImageListStreamer)resources.GetObject("imageListIcons.ImageStream");
            imageListIcons.TransparentColor = Color.Transparent;
            imageListIcons.Images.SetKeyName(0, "Capture d'écran 2025-11-25 173940.png");
            imageListIcons.Images.SetKeyName(1, "disque.png");
            imageListIcons.Images.SetKeyName(2, "fichier.png");
            imageListIcons.Images.SetKeyName(3, "kecy.png");
            // 
            // button1
            // 
            button1.Location = new Point(317, 35);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 8;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // toolStrip1
            // 
            toolStrip1.AutoSize = false;
            toolStrip1.ImageScalingSize = new Size(84, 74);
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnZip, btnUnzip, SeparatorReseau, btnShare, toolStripButton1, Autre, toolStripButton2 });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Margin = new Padding(0, 10, 0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.RenderMode = ToolStripRenderMode.Professional;
            toolStrip1.RightToLeft = RightToLeft.No;
            toolStrip1.Size = new Size(800, 81);
            toolStrip1.Stretch = true;
            toolStrip1.TabIndex = 9;
            toolStrip1.Text = "toolStrip1";
            // 
            // btnZip
            // 
            btnZip.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnZip.Image = Properties.Resources.Polish_20251123_1140236881;
            btnZip.ImageTransparentColor = Color.Magenta;
            btnZip.Name = "btnZip";
            btnZip.Size = new Size(88, 78);
            btnZip.Text = "toolStripButton1";
            btnZip.Click += btnZip_Click;
            // 
            // btnUnzip
            // 
            btnUnzip.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnUnzip.Image = Properties.Resources.dezip;
            btnUnzip.ImageTransparentColor = Color.Magenta;
            btnUnzip.Name = "btnUnzip";
            btnUnzip.Size = new Size(88, 78);
            btnUnzip.Text = "toolStripButton1";
            btnUnzip.Click += btnUnzip_Click;
            // 
            // btnShare
            // 
            btnShare.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnShare.Image = Properties.Resources.partage;
            btnShare.ImageTransparentColor = Color.Magenta;
            btnShare.Name = "btnShare";
            btnShare.Size = new Size(88, 78);
            btnShare.Text = "toolStripButton2";
            btnShare.Click += this.btnShare_Click;
            // 
            // SeparatorReseau
            // 
            SeparatorReseau.BackColor = Color.OrangeRed;
            SeparatorReseau.ForeColor = Color.OrangeRed;
            SeparatorReseau.Name = "SeparatorReseau";
            SeparatorReseau.Size = new Size(6, 81);
            // 
            // Autre
            // 
            Autre.BackColor = Color.OrangeRed;
            Autre.ForeColor = Color.OrangeRed;
            Autre.Name = "Autre";
            Autre.Size = new Size(6, 81);
            // 
            // toolStripButton1
            // 
            toolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton1.Image = Properties.Resources.recive;
            toolStripButton1.ImageTransparentColor = Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new Size(88, 78);
            toolStripButton1.Text = "toolStripButton1";
            // 
            // toolStripButton2
            // 
            toolStripButton2.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton2.Image = Properties.Resources.info;
            toolStripButton2.ImageTransparentColor = Color.Magenta;
            toolStripButton2.Name = "toolStripButton2";
            toolStripButton2.Size = new Size(88, 78);
            toolStripButton2.Text = "toolStripButton2";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 481);
            Controls.Add(toolStrip1);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Controls.Add(btnUp);
            Controls.Add(txtPath);
            Controls.Add(treeViewFolders);
            Controls.Add(listViewFiles);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Zip.Keyce (DotKeyce 1.0)";
            Load += Form1_Load;
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView listViewFiles;
        private TreeView treeViewFolders;
        private TextBox txtPath;
        private Button btnUp;
        private TextBox textBox1;
        private ImageList imageListIcons;
        private Button button1;
        private ToolStrip toolStrip1;
        private ToolStripButton btnZip;
        private ToolStripButton btnUnzip;
        private ToolStripButton btnShare;
        private ToolStripSeparator SeparatorReseau;
        private ToolStripSeparator Autre;
        private ToolStripButton toolStripButton1;
        private ToolStripButton toolStripButton2;
    }
}
