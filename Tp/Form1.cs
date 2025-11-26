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

			// ==================== CE PC + DOSSIERS SPÉCIAUX ====================
			TreeNode cePcNode = new TreeNode("Ce PC");
			cePcNode.ImageIndex = 4;           // Change en 1 si tu n’as pas d’icône spéciale
			cePcNode.SelectedImageIndex = 4;
			cePcNode.Tag = "CE_PC";
			treeViewFolders.Nodes.Add(cePcNode);

			// ================= CE PC + BUREAU + DOCUMENTS + IMAGES etc. =================
			TreeNode cePc = new TreeNode("Ce PC");
			cePc.ImageIndex = 1;           // tu n’as pas d’icône spéciale → on met 1 (disque)
			cePc.SelectedImageIndex = 1;
			cePc.Tag = "CE_PC";
			treeViewFolders.Nodes.Add(cePc);

			// Bureau
			string bureau = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
			TreeNode nBureau = new TreeNode("Bureau");
			nBureau.Tag = bureau;
			nBureau.ImageIndex = 0;
			nBureau.SelectedImageIndex = 0;
			nBureau.Nodes.Add("*");
			cePc.Nodes.Add(nBureau);

			// Documents
			string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
			TreeNode nDocs = new TreeNode("Documents");
			nDocs.Tag = docs;
			nDocs.ImageIndex = 0;
			nDocs.SelectedImageIndex = 0;
			nDocs.Nodes.Add("*");
			cePc.Nodes.Add(nDocs);

			// Téléchargements
			string dl = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads";
			if (Directory.Exists(dl))
			{
				TreeNode nDl = new TreeNode("Téléchargements");
				nDl.Tag = dl;
				nDl.ImageIndex = 0;
				nDl.SelectedImageIndex = 0;
				nDl.Nodes.Add("*");
				cePc.Nodes.Add(nDl);
			}

			// Images
			string img = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
			TreeNode nImg = new TreeNode("Images");
			nImg.Tag = img;
			nImg.ImageIndex = 0;
			nImg.SelectedImageIndex = 0;
			nImg.Nodes.Add("*");
			cePc.Nodes.Add(nImg);

			// Disques (C:, D: etc.)
			foreach (var drive in DriveInfo.GetDrives())
			{
				if (drive.IsReady)
				{
					TreeNode d = new TreeNode(drive.Name);
					d.Tag = drive.RootDirectory.FullName;
					d.ImageIndex = 1;
					d.SelectedImageIndex = 1;
					d.Nodes.Add("*");
					cePc.Nodes.Add(d);
				}

				txtPath.TextChanged += txtPath_TextChanged;
			}

			cePc.Expand(); // on déplie "Ce PC" au démarrage

			// Dans BeforeExpand : sous-dossiers
			listViewFiles.Columns.Add("Nom", 400);
            listViewFiles.Columns.Add("Taille", 100);
        }

		private void treeViewFolders_AfterSelect(object sender, TreeViewEventArgs e)
		{
			string path = e.Node.Tag?.ToString() ?? "";
			if (Directory.Exists(path))
			{
				LoadDirectory(path);
			}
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
			if (listViewFiles.SelectedItems.Count == 0) return;

			string path = listViewFiles.SelectedItems[0].Tag.ToString();

			if (Directory.Exists(path))
			{
				LoadDirectory(path);
			}
			else if (File.Exists(path))
			{
				try
				{
					System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
					{
						FileName = path,
						UseShellExecute = true
					});
				}
				catch (Exception ex)
				{
					MessageBox.Show("Impossible d'ouvrir le fichier :\n" + ex.Message);
				}
			}
		}


		private void LoadDirectory(string path)
		{
			listViewFiles.Items.Clear();
			txtPath.Text = path;
			txtPath.Tag = path;   // ← indispensable pour que la recherche sache où chercher

			try
			{
				// === DOSSIERS ===
				foreach (var dir in Directory.GetDirectories(path))
				{
					DirectoryInfo info = new DirectoryInfo(dir);
					ListViewItem item = new ListViewItem(info.Name);
					item.SubItems.Add("<Dossier>");
					item.Tag = info.FullName;
					item.ImageIndex = 0;
					listViewFiles.Items.Add(item);
				}

				// === FICHIERS ===
				foreach (var file in Directory.GetFiles(path))
				{
					FileInfo info = new FileInfo(file);
					ListViewItem item = new ListViewItem(info.Name);

					// Taille jolie (comme Windows)
					string sizeText;
					if (info.Length >= 1024L * 1024 * 1024)
						sizeText = (info.Length / (1024.0 * 1024 * 1024)).ToString("0.00") + " Go";
					else if (info.Length >= 1024 * 1024)
						sizeText = (info.Length / (1024.0 * 1024)).ToString("0.00") + " Mo";
					else if (info.Length >= 1024)
						sizeText = (info.Length / 1024.0).ToString("0") + " Ko";
					else
						sizeText = info.Length + " o";

					item.SubItems.Add(sizeText);
					item.Tag = info.FullName;

					if (info.Extension.Equals(".keyce", StringComparison.OrdinalIgnoreCase))
						item.ImageIndex = 3;
					else
						item.ImageIndex = 2;

					listViewFiles.Items.Add(item);
				}
			}
			catch (UnauthorizedAccessException)
			{
				MessageBox.Show("Accès refusé à ce dossier.", "Erreur d'accès", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Erreur : " + ex.Message);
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


		private void txtPath_TextChanged(object sender, EventArgs e)
		{
			string saisie = txtPath.Text.Trim();

			// Si c'est un chemin valide → on y va directement
			if (Directory.Exists(saisie))
			{
				LoadDirectory(saisie);
				return;
			}

			// Sinon c'est une recherche dans le dossier actuel
			string dossierActuel = txtPath.Tag as string;
			if (string.IsNullOrEmpty(dossierActuel) || !Directory.Exists(dossierActuel))
				return;

			listViewFiles.Items.Clear();

			if (string.IsNullOrEmpty(saisie))
			{
				LoadDirectory(dossierActuel);
				return;
			}

			try
			{
				foreach (string d in Directory.GetDirectories(dossierActuel))
				{
					if (Path.GetFileName(d).IndexOf(saisie, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						ListViewItem i = new ListViewItem(Path.GetFileName(d));
						i.SubItems.Add("<Dossier>");
						i.Tag = d;
						i.ImageIndex = 0;
						listViewFiles.Items.Add(i);
					}
				}

				foreach (string f in Directory.GetFiles(dossierActuel))
				{
					FileInfo fi = new FileInfo(f);
					if (fi.Name.IndexOf(saisie, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						ListViewItem i = new ListViewItem(fi.Name);
						i.SubItems.Add(fi.Length < 1024 ? fi.Length + " o" :
									   fi.Length < 1048576 ? Math.Round(fi.Length / 1024.0) + " Ko" :
									   Math.Round(fi.Length / 1048576.0, 2) + " Mo");
						i.Tag = f;
						i.ImageIndex = fi.Extension.Equals(".keyce", StringComparison.OrdinalIgnoreCase) ? 3 : 2;
						listViewFiles.Items.Add(i);
					}
				}
			}
			catch { }
		}
	}

}