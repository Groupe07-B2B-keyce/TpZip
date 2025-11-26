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

            // ===== CRÉATION DES MENUS =====
            menuStrip1 = new MenuStrip();
            menuFichier = new ToolStripMenuItem("Fichier");
            menuEdition = new ToolStripMenuItem("Édition");
            menuOutils = new ToolStripMenuItem("Outils");
            menuAide = new ToolStripMenuItem("Aide");

            menuStrip1.BackColor = Color.White;
            menuStrip1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            menuStrip1.Items.AddRange(new ToolStripItem[]
            {
                menuFichier,
                menuEdition,
                menuOutils,
                menuAide
            });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 50;
            menuStrip1.Text = "menuStrip1";

            // Sous-menus Fichier
            menuFichier.DropDownItems.Add("Nouveau");
            menuFichier.DropDownItems.Add("Ouvrir");
            menuFichier.DropDownItems.Add("Enregistrer");
            menuFichier.DropDownItems.Add("Quitter");

            // Sous-menus Édition
            menuEdition.DropDownItems.Add("Copier");
            menuEdition.DropDownItems.Add("Coller");
            menuEdition.DropDownItems.Add("Supprimer");

            // Outils
            menuOutils.DropDownItems.Add("Options");

            // Aide
            menuAide.DropDownItems.Add("À propos");


            // ===== CONTENU EXISTANT =====
            listViewFiles = new ListView();
            treeViewFolders = new TreeView();
            btnZip = new Button();
            txtPath = new TextBox();
            btnUnzip = new Button();
            btnUp = new Button();
            textBox1 = new TextBox();
            imageListIcons = new ImageList(components);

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
            // btnZip
            // 
            btnZip.BackgroundImage = Properties.Resources.Polish_20251123_114023688;
            btnZip.BackgroundImageLayout = ImageLayout.Stretch;
            btnZip.Cursor = Cursors.Hand;
            btnZip.Location = new Point(12, 34);
            btnZip.Name = "btnZip";
            btnZip.Size = new Size(84, 74);
            btnZip.TabIndex = 2;
            btnZip.UseVisualStyleBackColor = true;
            btnZip.Click += btnZip_Click;
            // 
            // txtPath
            // 
            txtPath.BackColor = Color.FromArgb(192, 192, 255);
            txtPath.BorderStyle = BorderStyle.FixedSingle;
            txtPath.Location = new Point(43, 105);
            txtPath.Name = "txtPath";
            txtPath.Size = new Size(756, 23);
            txtPath.TabIndex = 3;
            // 
            // btnUnzip
            // 
            btnUnzip.BackgroundImage = Properties.Resources.Screenshot_20251123_142340_Google;
            btnUnzip.BackgroundImageLayout = ImageLayout.Stretch;
            btnUnzip.Location = new Point(102, 34);
            btnUnzip.Name = "btnUnzip";
            btnUnzip.Size = new Size(76, 74);
            btnUnzip.TabIndex = 4;
            btnUnzip.UseVisualStyleBackColor = true;
            btnUnzip.Click += btnUnzip_Click;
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
            textBox1.Font = new Font("MS Reference Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(25, 85);
            textBox1.Margin = new Padding(1);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(219, 15);
            textBox1.TabIndex = 6;
            textBox1.Text = "Archiver     Extraire";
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
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 481);

            // AJOUT DU MENU
            Controls.Add(menuStrip1);

            // AJOUT DES AUTRES CONTRÔLES
            Controls.Add(textBox1);
            Controls.Add(btnUp);
            Controls.Add(btnUnzip);
            Controls.Add(txtPath);
            Controls.Add(btnZip);
            Controls.Add(treeViewFolders);
            Controls.Add(listViewFiles);

            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Zip.Keyce (DotKeyce 1.0)";
            Load += Form1_Load;

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuFichier;
        private ToolStripMenuItem menuEdition;
        private ToolStripMenuItem menuOutils;
        private ToolStripMenuItem menuAide;

        private ListView listViewFiles;
        private TreeView treeViewFolders;
        private Button btnZip;
        private TextBox txtPath;
        private Button btnUnzip;
        private Button btnUp;
        private TextBox textBox1;
        private ImageList imageListIcons;
    }
}
