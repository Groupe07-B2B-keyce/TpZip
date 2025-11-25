using System.IO;
using System.IO.Compression;
using System.Xml.Linq;

namespace Tp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            treeViewFolders.ImageList = imageListIcons;
            listViewFiles.SmallImageList = imageListIcons;

            // Ajout des disques
            foreach (var drive in DriveInfo.GetDrives())
            {
                TreeNode node = new TreeNode(drive.Name);
                node.Tag = drive.RootDirectory.FullName;

                node.ImageIndex = 1;         // icône disque
                node.SelectedImageIndex = 1;

                node.Nodes.Add("*"); // sous-nœud temporaire pour permettre l'expansion

                treeViewFolders.Nodes.Add(node);
            }

            // Dans BeforeExpand : sous-dossiers
            listViewFiles.Columns.Add("Nom", 400);
            listViewFiles.Columns.Add("Taille", 100);
        }

        private void treeViewFolders_AfterSelect(object sender, TreeViewEventArgs e)
        {
            listViewFiles.Items.Clear();
            string? path = e.Node.Tag.ToString();
            txtPath.Text = path;
            try
            {
                //
                // 1️⃣ AFFICHER LES DOSSIERS
                //
                // Dossiers
                foreach (var dir in Directory.GetDirectories(path))
                {
                    DirectoryInfo info = new DirectoryInfo(dir);
                    ListViewItem item = new ListViewItem(info.Name);
                    item.SubItems.Add("<📁Dossier>");
                    item.Tag = info.FullName;
                    item.ImageIndex = 0; // icône dossier
                    listViewFiles.Items.Add(item);
                }

                // Fichiers
                foreach (var file in Directory.GetFiles(path))
                {
                    FileInfo info = new FileInfo(file);
                    ListViewItem item = new ListViewItem(info.Name);

                    // Taille
                    long size = info.Length;
                    string displaySize = size > 1024 * 1024
                        ? (size / (1024 * 1024.0)).ToString("0.00") + " Mo"
                        : (size / 1024.0).ToString("0") + " Ko";
                    item.SubItems.Add(displaySize);

                    item.Tag = info.FullName;

                    // Choix de l’icône
                    if (info.Extension.Equals(".keyce", StringComparison.OrdinalIgnoreCase))
                        item.ImageIndex = 3; // icône .keyce
                    else
                        item.ImageIndex = 2; // icône fichier générique

                    listViewFiles.Items.Add(item);
                }

                //
                // 2️⃣ AFFICHER LES FICHIERS
                //
                foreach (var file in Directory.GetFiles(path))
                {
                    FileInfo info = new FileInfo(file);

                    ListViewItem item = new ListViewItem(info.Name);

                    long size = info.Length;
                    string displaySize;

                    if (size > 1024 * 1024 * 1024)
                        displaySize = (size / (1024 * 1024 * 1024.0)).ToString("0.00") + " Go";
                    else if (size > 1024 * 1024)
                        displaySize = (size / (1024 * 1024.0)).ToString("0.00") + " Mo";
                    else
                        displaySize = (size / 1024.0).ToString("0") + " Ko";

                    item.SubItems.Add(displaySize);

                    item.Tag = info.FullName + "|FILE"; // On note que c'est un fichier

                    listViewFiles.Items.Add(item);
                }
            }
            catch { }
        }

        private void treeViewFolders_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            TreeNode node = e.Node;
            if (node.Nodes.Count == 1 && node.Nodes[0].Text == "*")
            {
                node.Nodes.Clear();

                try
                {
                    string path = node.Tag.ToString();
                    foreach (string directory in Directory.GetDirectories(path))
                    {
                        DirectoryInfo info = new DirectoryInfo(directory);

                        TreeNode subNode = new TreeNode(info.Name);
                        subNode.Tag = info.FullName;

                        subNode.ImageIndex = 0;         // icône dossier
                        subNode.SelectedImageIndex = 0;

                        if (Directory.GetDirectories(info.FullName).Length > 0)
                            subNode.Nodes.Add("*");

                        node.Nodes.Add(subNode);
                    }

                }
                catch { }
            }
        }

        private void btnZip_Click(object sender, EventArgs e)
        {
            var selectedFiles = listViewFiles.SelectedItems;

            if (selectedFiles.Count == 0)
            {
                MessageBox.Show("Sélectionnez au moins un fichier.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Archive Keyce|*.keyce|Fichier ZIP|*.zip";
            sfd.Title = "Créer une archive ZIP";

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            string zipPath = sfd.FileName;

            try
            {
                if (string.IsNullOrWhiteSpace(sfd.FileName))
                    return;
                using (ZipArchive zip = ZipFile.Open(zipPath, ZipArchiveMode.Create))
                {
                    foreach (ListViewItem item in selectedFiles)
                    {
                        string filePath = item.Tag.ToString();

                        if (Directory.Exists(filePath))
                        {
                            string folderName = Path.GetFileName(filePath);
                            AddFolderToZip(zip, filePath, folderName);
                        }
                        else if (File.Exists(filePath))
                        {
                            string fileName = Path.GetFileName(filePath);
                            zip.CreateEntryFromFile(filePath, fileName);
                        }
                    }
                }

                // Succès
                MessageBox.Show(
                    $"Archive '{Path.GetFileName(zipPath)}' créée avec succès !",
                    "Succès",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show(
                    "Accès refusé ! Vous n'avez pas la permission pour lire ou écrire dans ce dossier.",
                    "Erreur d'accès",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur : " + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

        }
        private void AddFolderToZip(ZipArchive zip, string folderPath, string baseFolderName)
        {
            // Ajout des fichiers
            foreach (var file in Directory.GetFiles(folderPath))
            {
                string relativePath = Path.Combine(baseFolderName, Path.GetFileName(file));
                zip.CreateEntryFromFile(file, relativePath);
            }

            // Parcours des sous-dossiers
            foreach (var dir in Directory.GetDirectories(folderPath))
            {
                string folderName = Path.GetFileName(dir);
                AddFolderToZip(zip, dir, Path.Combine(baseFolderName, folderName));
            }
        }

        private void listViewFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewFiles.SelectedItems.Count == 0)
                return;

            ListViewItem item = listViewFiles.SelectedItems[0];
            string path = item.Tag.ToString();

            if (Directory.Exists(path))
                txtPath.Text = path;
        }
        private void listViewFiles_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (listViewFiles.SelectedItems.Count == 0)
                return;

            ListViewItem item = listViewFiles.SelectedItems[0];
            string path = item.Tag.ToString();

            if (Directory.Exists(path))
            {
                // Si c’est un dossier → on charge son contenu
                txtPath.Text = path;
                LoadDirectory(path);
            }
            else if (File.Exists(path))
            {
                try
                {
                    // Ouvre le fichier avec l'application par défaut
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                    {
                        FileName = path,
                        UseShellExecute = true // IMPORTANT pour utiliser l'application par défaut
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Impossible d'ouvrir le fichier : " + ex.Message);
                }
            }
        }


        private void LoadDirectory(string path)
        {
            listViewFiles.Items.Clear();

            // 🔹 Dossiers
            // Dossiers
            foreach (var dir in Directory.GetDirectories(path))
            {
                DirectoryInfo info = new DirectoryInfo(dir);
                ListViewItem item = new ListViewItem(info.Name);
                item.SubItems.Add("<📁Dossier>");
                item.Tag = info.FullName;
                item.ImageIndex = 0; // icône dossier
                listViewFiles.Items.Add(item);
            }

            // Fichiers
            foreach (var file in Directory.GetFiles(path))
            {
                FileInfo info = new FileInfo(file);
                ListViewItem item = new ListViewItem(info.Name);

                // Taille
                long size = info.Length;
                string displaySize = size > 1024 * 1024
                    ? (size / (1024 * 1024.0)).ToString("0.00") + " Mo"
                    : (size / 1024.0).ToString("0") + " Ko";
                item.SubItems.Add(displaySize);

                item.Tag = info.FullName;

                // Choix de l’icône
                if (info.Extension.Equals(".keyce", StringComparison.OrdinalIgnoreCase))
                    item.ImageIndex = 3; // icône .keyce
                else
                    item.ImageIndex = 2; // icône fichier générique

                listViewFiles.Items.Add(item);
            }

            // 🔹 Fichiers
            foreach (var file in Directory.GetFiles(path))
            {
                FileInfo info = new FileInfo(file);
                ListViewItem item = new ListViewItem(info.Name);
                item.SubItems.Add((info.Length / 1024) + " Ko");
                item.Tag = info.FullName;
                listViewFiles.Items.Add(item);
            }
        }
        private void btnUnzip_Click(object sender, EventArgs e)
        {
            // Vérifier qu’un fichier est sélectionné
            if (listViewFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("Sélectionnez un fichier à décompresser.");
                return;
            }

            ListViewItem item = listViewFiles.SelectedItems[0];
            string path = item.Tag.ToString();

            // S’assurer que c’est bien un fichier .keyce ou .zip
            if (!File.Exists(path) ||
                (!path.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) &&
                 !path.EndsWith(".keyce", StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Le fichier sélectionné n'est pas une archive ZIP ou KEYCE.");
                return;
            }
        }
    
        private void btnUp_Click(object sender, EventArgs e)
        {
            string currentPath = txtPath.Text;

            // Si rien à afficher → on sort
            if (string.IsNullOrWhiteSpace(currentPath))
                return;

            // Si on est déjà à la racine → pas de parent
            DirectoryInfo dir = new DirectoryInfo(currentPath);
            if (dir.Parent == null)
                return;

            // On récupère le parent
            string parentPath = dir.Parent.FullName;

            // Mise à jour de la barre de chemin
            txtPath.Text = parentPath;

            // Recharge le contenu
            LoadDirectory(parentPath);
        }

    }
}