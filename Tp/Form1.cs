using System;
using System.IO;
using System.IO.Compression;
using System.Windows.Forms;

namespace Tp
{
    public partial class Form1 : Form
    {
        private string? clipboardPath = null; // pour copier/coller

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            treeViewFolders.ImageList = imageListIcons;
            listViewFiles.SmallImageList = imageListIcons;

            // Ajout des disques
            foreach (var drive in DriveInfo.GetDrives())
            {
                TreeNode node = new TreeNode(drive.Name)
                {
                    Tag = drive.RootDirectory.FullName,
                    ImageIndex = 1,
                    SelectedImageIndex = 1
                };
                node.Nodes.Add("*");
                treeViewFolders.Nodes.Add(node);
            }

            listViewFiles.Columns.Add("Nom", 400);
            listViewFiles.Columns.Add("Taille", 100);

            // MENU FONCTIONNEL
            menuFichier.DropDownItems.Clear();
            var menuNouveau = new ToolStripMenuItem("Nouveau");
            var nouveauDossier = new ToolStripMenuItem("Dossier");
            var nouveauFichier = new ToolStripMenuItem("Fichier");
            nouveauDossier.Click += NouveauDossier_Click;
            nouveauFichier.Click += NouveauFichier_Click;
            menuNouveau.DropDownItems.Add(nouveauDossier);
            menuNouveau.DropDownItems.Add(nouveauFichier);

            var ouvrir = new ToolStripMenuItem("Ouvrir");
            ouvrir.Click += Ouvrir_Click;

            var enregistrer = new ToolStripMenuItem("Enregistrer");
            enregistrer.Click += Enregistrer_Click;

            var quitter = new ToolStripMenuItem("Quitter");
            quitter.Click += (s, ev) => Close();

            menuFichier.DropDownItems.AddRange(new ToolStripItem[]
            {
                menuNouveau, ouvrir, enregistrer, quitter
            });

            menuEdition.DropDownItems.Clear();
            var copier = new ToolStripMenuItem("Copier");
            copier.Click += Copier_Click;
            var coller = new ToolStripMenuItem("Coller");
            coller.Click += Coller_Click;
            var supprimer = new ToolStripMenuItem("Supprimer");
            supprimer.Click += Supprimer_Click;

            menuEdition.DropDownItems.AddRange(new ToolStripItem[] { copier, coller, supprimer });

            menuOutils.DropDownItems.Clear();
            var options = new ToolStripMenuItem("Options");
            options.Click += (s, ev) => MessageBox.Show("Pas encore d'options configurées", "Options");
            menuOutils.DropDownItems.Add(options);

            menuAide.DropDownItems.Clear();
            var apropos = new ToolStripMenuItem("À propos");
            apropos.Click += (s, ev) => MessageBox.Show("Zip.Keyce 1.0\nDéveloppé par Keyce", "À propos");
            menuAide.DropDownItems.Add(apropos);
        }

        #region Navigation Dossiers & Fichiers

        private void treeViewFolders_BeforeExpand(object? sender, TreeViewCancelEventArgs e)
        {
            TreeNode node = e.Node;
            if (node.Nodes.Count == 1 && node.Nodes[0].Text == "*")
            {
                node.Nodes.Clear();
                try
                {
                    string? path = node.Tag?.ToString();
                    if (string.IsNullOrWhiteSpace(path)) return;

                    foreach (string dir in Directory.GetDirectories(path))
                    {
                        DirectoryInfo info = new DirectoryInfo(dir);
                        TreeNode subNode = new TreeNode(info.Name)
                        {
                            Tag = info.FullName,
                            ImageIndex = 0,
                            SelectedImageIndex = 0
                        };
                        if (Directory.GetDirectories(info.FullName).Length > 0)
                            subNode.Nodes.Add("*");
                        node.Nodes.Add(subNode);
                    }
                }
                catch { }
            }
        }

        private void treeViewFolders_AfterSelect(object? sender, TreeViewEventArgs e)
        {
            string? path = e.Node.Tag?.ToString();
            if (string.IsNullOrWhiteSpace(path)) return;

            txtPath.Text = path;
            LoadDirectory(path);
        }

        private void LoadDirectory(string? path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;

            listViewFiles.Items.Clear();
            try
            {
                // Dossiers
                foreach (var dir in Directory.GetDirectories(path))
                {
                    DirectoryInfo info = new DirectoryInfo(dir);
                    ListViewItem item = new ListViewItem(info.Name)
                    {
                        Tag = info.FullName,
                        ImageIndex = 0
                    };
                    item.SubItems.Add("<📁Dossier>");
                    listViewFiles.Items.Add(item);
                }

                // Fichiers
                foreach (var file in Directory.GetFiles(path))
                {
                    FileInfo info = new FileInfo(file);
                    ListViewItem item = new ListViewItem(info.Name)
                    {
                        Tag = info.FullName,
                        ImageIndex = info.Extension.Equals(".keyce", StringComparison.OrdinalIgnoreCase) ? 3 : 2
                    };
                    string displaySize = info.Length > 1024 * 1024
                        ? (info.Length / (1024 * 1024.0)).ToString("0.00") + " Mo"
                        : (info.Length / 1024.0).ToString("0") + " Ko";
                    item.SubItems.Add(displaySize);
                    listViewFiles.Items.Add(item);
                }
            }
            catch { }
        }

        private void btnUp_Click(object? sender, EventArgs e)
        {
            string? currentPath = txtPath.Text;
            if (string.IsNullOrWhiteSpace(currentPath)) return;

            DirectoryInfo dir = new DirectoryInfo(currentPath);
            if (dir.Parent == null) return;

            txtPath.Text = dir.Parent.FullName;
            LoadDirectory(dir.Parent.FullName);
        }

        private void listViewFiles_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (listViewFiles.SelectedItems.Count == 0) return;
            string? path = listViewFiles.SelectedItems[0].Tag?.ToString();
            if (!string.IsNullOrWhiteSpace(path) && Directory.Exists(path))
                txtPath.Text = path;
        }

        private void listViewFiles_MouseDoubleClick(object? sender, MouseEventArgs e)
        {
            if (listViewFiles.SelectedItems.Count == 0) return;

            string? path = listViewFiles.SelectedItems[0].Tag?.ToString();
            if (string.IsNullOrWhiteSpace(path)) return;

            if (Directory.Exists(path))
            {
                txtPath.Text = path;
                LoadDirectory(path);
            }
            else if (File.Exists(path))
            {
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                    {
                        FileName = path,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Impossible d'ouvrir le fichier : " + ex.Message);
                }
            }
        }

        #endregion

        #region ZIP & UNZIP

        private void btnZip_Click(object? sender, EventArgs e)
        {
            var selectedFiles = listViewFiles.SelectedItems;
            if (selectedFiles.Count == 0)
            {
                MessageBox.Show("Sélectionnez au moins un fichier.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Archive Keyce|*.keyce|Fichier ZIP|*.zip",
                Title = "Créer une archive ZIP"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            string zipPath = sfd.FileName;

            try
            {
                using (ZipArchive zip = ZipFile.Open(zipPath, ZipArchiveMode.Create))
                {
                    foreach (ListViewItem item in selectedFiles)
                    {
                        string? filePath = item.Tag?.ToString();
                        if (string.IsNullOrWhiteSpace(filePath)) continue;

                        if (Directory.Exists(filePath))
                            AddFolderToZip(zip, filePath, Path.GetFileName(filePath));
                        else if (File.Exists(filePath))
                            zip.CreateEntryFromFile(filePath, Path.GetFileName(filePath));
                    }
                }

                MessageBox.Show($"Archive '{Path.GetFileName(zipPath)}' créée avec succès !",
                                "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void AddFolderToZip(ZipArchive zip, string folderPath, string baseFolderName)
        {
            foreach (var file in Directory.GetFiles(folderPath))
            {
                string relativePath = Path.Combine(baseFolderName, Path.GetFileName(file));
                zip.CreateEntryFromFile(file, relativePath);
            }

            foreach (var dir in Directory.GetDirectories(folderPath))
                AddFolderToZip(zip, dir, Path.Combine(baseFolderName, Path.GetFileName(dir)));
        }

        private void btnUnzip_Click(object? sender, EventArgs e)
        {
            if (listViewFiles.SelectedItems.Count == 0) return;

            string? path = listViewFiles.SelectedItems[0].Tag?.ToString();
            if (string.IsNullOrWhiteSpace(path)) return;

            if (!File.Exists(path) || (!path.EndsWith(".zip") && !path.EndsWith(".keyce")))
            {
                MessageBox.Show("Le fichier sélectionné n'est pas une archive ZIP ou KEYCE.");
                return;
            }

            FolderBrowserDialog fbd = new FolderBrowserDialog { Description = "Sélectionnez le dossier de destination" };
            if (fbd.ShowDialog() != DialogResult.OK) return;

            try
            {
                ZipFile.ExtractToDirectory(path, fbd.SelectedPath);
                MessageBox.Show("Extraction terminée !");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        #endregion

        #region NOUVEAU FICHIER/DOSSIER

        private void NouveauDossier_Click(object? sender, EventArgs e)
        {
            string? currentPath = txtPath.Text;
            if (string.IsNullOrWhiteSpace(currentPath)) return;

            string newFolderPath = Path.Combine(currentPath, "Nouveau Dossier");
            int count = 1;

            while (Directory.Exists(newFolderPath))
            {
                newFolderPath = Path.Combine(currentPath, $"Nouveau Dossier ({count})");
                count++;
            }

            Directory.CreateDirectory(newFolderPath);
            LoadDirectory(currentPath);
        }

        private void NouveauFichier_Click(object? sender, EventArgs e)
        {
            string? currentPath = txtPath.Text;
            if (string.IsNullOrWhiteSpace(currentPath)) return;

            string newFilePath = Path.Combine(currentPath, "Nouveau fichier.txt");
            int count = 1;

            while (File.Exists(newFilePath))
            {
                newFilePath = Path.Combine(currentPath, $"Nouveau fichier ({count}).txt");
                count++;
            }

            File.Create(newFilePath).Close();
            LoadDirectory(currentPath);
        }

        #endregion

        #region MENU EDITION : Copier/Coller/Supprimer

        private void Copier_Click(object? sender, EventArgs e)
        {
            if (listViewFiles.SelectedItems.Count == 0) return;
            clipboardPath = listViewFiles.SelectedItems[0].Tag?.ToString();
            MessageBox.Show("Élément copié !");
        }

        private void Coller_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(clipboardPath)) return;
            string? destinationPath = txtPath.Text;
            if (string.IsNullOrWhiteSpace(destinationPath)) return;

            try
            {
                if (Directory.Exists(clipboardPath))
                {
                    string folderName = Path.GetFileName(clipboardPath);
                    string newPath = Path.Combine(destinationPath, folderName);
                    DirectoryCopy(clipboardPath, newPath);
                }
                else if (File.Exists(clipboardPath))
                {
                    string fileName = Path.GetFileName(clipboardPath);
                    string newFilePath = Path.Combine(destinationPath, fileName);
                    File.Copy(clipboardPath, newFilePath);
                }
                LoadDirectory(destinationPath);
                MessageBox.Show("Élément collé !");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void Supprimer_Click(object? sender, EventArgs e)
        {
            if (listViewFiles.SelectedItems.Count == 0) return;
            string? path = listViewFiles.SelectedItems[0].Tag?.ToString();
            if (string.IsNullOrWhiteSpace(path)) return;

            try
            {
                if (Directory.Exists(path)) Directory.Delete(path, true);
                else if (File.Exists(path)) File.Delete(path);
                LoadDirectory(txtPath.Text);
                MessageBox.Show("Élément supprimé !");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void DirectoryCopy(string sourceDirName, string destDirName)
        {
            DirectoryInfo dir = new DirectoryInfo(sourceDirName);
            DirectoryInfo[] dirs = dir.GetDirectories();
            if (!Directory.Exists(destDirName)) Directory.CreateDirectory(destDirName);
            foreach (FileInfo file in dir.GetFiles())
            {
                string tempPath = Path.Combine(destDirName, file.Name);
                file.CopyTo(tempPath, false);
            }
            foreach (DirectoryInfo subdir in dirs)
            {
                string tempPath = Path.Combine(destDirName, subdir.Name);
                DirectoryCopy(subdir.FullName, tempPath);
            }
        }

        #endregion

        #region MENU FICHIER : OUVRIR / ENREGISTRER

        private void Ouvrir_Click(object? sender, EventArgs e)
        {
            if (listViewFiles.SelectedItems.Count == 0) return;
            string? path = listViewFiles.SelectedItems[0].Tag?.ToString();
            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = path,
                    UseShellExecute = true
                });
            }
        }

        private void Enregistrer_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Fonction Enregistrer non implémentée pour l'instant.");
        }

        #endregion
    }
}
