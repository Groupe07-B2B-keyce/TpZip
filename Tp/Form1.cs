using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Xml.Linq;


namespace Tp
{
    public partial class Form1 : Form
    {
        private UdpClient udpDiscovery;
        private TcpListener fileReceiver;
        private const int UDP_PORT = 50010;
        private const int TCP_PORT = 50020;
        public Form1()
        {
            InitializeComponent();
        }
        private void StartDiscoveryListener()
        {
            udpDiscovery = new UdpClient(UDP_PORT);

            Thread t = new Thread(() =>
            {
                while (true)
                {
                    IPEndPoint other = new IPEndPoint(IPAddress.Any, 0);
                    byte[] data = udpDiscovery.Receive(ref other);
                    string msg = Encoding.UTF8.GetString(data);

                    if (msg == "DISCOVER_KEYCE")
                    {
                        byte[] reply = Encoding.UTF8.GetBytes("KEYCE_ALIVE");
                        udpDiscovery.Send(reply, reply.Length, other);
                    }
                }
            });

            t.IsBackground = true;
            t.Start();
        }
        private List<IPAddress> DiscoverDevices()
        {
            List<IPAddress> found = new List<IPAddress>();
            UdpClient client = new UdpClient();

            client.EnableBroadcast = true;

            byte[] msg = Encoding.UTF8.GetBytes("DISCOVER_KEYCE");
            client.Send(msg, msg.Length, new IPEndPoint(IPAddress.Broadcast, UDP_PORT));

            var start = DateTime.Now;

            while ((DateTime.Now - start).TotalSeconds < 1.5)
            {
                if (client.Available > 0)
                {
                    IPEndPoint other = new IPEndPoint(IPAddress.Any, 0);
                    byte[] resp = client.Receive(ref other);

                    if (Encoding.UTF8.GetString(resp) == "KEYCE_ALIVE")
                        found.Add(other.Address);
                }
            }

            return found;
        }
        private void StartFileReceiver()
        {
            fileReceiver = new TcpListener(IPAddress.Any, TCP_PORT);
            fileReceiver.Start();

            Thread t = new Thread(() =>
            {
                while (true)
                {
                    TcpClient client = fileReceiver.AcceptTcpClient();
                    ReceiveFile(client);
                }
            });

            t.IsBackground = true;
            t.Start();
        }
        private void ReceiveFile(TcpClient client)
        {
            using var stream = client.GetStream();

            byte[] nameLenBytes = new byte[4];
            stream.Read(nameLenBytes, 0, 4);
            int nameLen = BitConverter.ToInt32(nameLenBytes, 0);

            byte[] nameBytes = new byte[nameLen];
            stream.Read(nameBytes, 0, nameLen);
            string fileName = Encoding.UTF8.GetString(nameBytes);

            Invoke(() =>
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.FileName = fileName;
                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                using FileStream fs = new FileStream(sfd.FileName, FileMode.Create);
                byte[] buffer = new byte[4096];
                int br;

                while ((br = stream.Read(buffer, 0, buffer.Length)) > 0)
                    fs.Write(buffer, 0, br);

                MessageBox.Show("✔ Fichier reçu !");
                Invoke(() =>
                {
                    ShowNotification("Fichier reçu : " + fileName);
                });
            });
        }
        private void ShowNotification(string msg)
        {
            var balloon = new NotifyIcon();
            balloon.Visible = true;
            balloon.Icon = SystemIcons.Information;
            balloon.BalloonTipTitle = "Keyce Drop";
            balloon.BalloonTipText = msg;
            balloon.ShowBalloonTip(3000);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StartDiscoveryListener();
            StartFileReceiver();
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
        private void SendFile(string ip, string filePath)
        {
            using TcpClient client = new TcpClient(ip, TCP_PORT);
            using NetworkStream stream = client.GetStream();

            byte[] nameBytes = Encoding.UTF8.GetBytes(Path.GetFileName(filePath));
            byte[] nameLen = BitConverter.GetBytes(nameBytes.Length);

            stream.Write(nameLen, 0, 4);
            stream.Write(nameBytes, 0, nameBytes.Length);

            using FileStream fs = new FileStream(filePath, FileMode.Open);
            byte[] buffer = new byte[4096];
            int br;

            while ((br = fs.Read(buffer, 0, buffer.Length)) > 0)
                stream.Write(buffer, 0, br);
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
            }
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            fbd.Description = "Choisissez où extraire l’archive";

            if (fbd.ShowDialog() != DialogResult.OK)
                return;
            try
            {
                ZipFile.ExtractToDirectory(path, fbd.SelectedPath);
                MessageBox.Show("✔ Archive extraite avec succès !");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l’extraction : " + ex.Message);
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

        }

        private void btnShare_Click_Click(object sender, EventArgs e)
        {

        }

        private void btnShare_Click(object sender, EventArgs e)
        {
            // 1️⃣ Vérifier sélection
            if (listViewFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("Sélectionnez un fichier.");
                return;
            }

            string file = listViewFiles.SelectedItems[0].Tag.ToString();
            var devices = DiscoverDevices();

            if (devices.Count == 0)
            {
                MessageBox.Show("Aucun PC trouvé.");
                return;
            }

            // 2️⃣ Si plusieurs appareils → choisir
            string selectedIp = devices[0].ToString(); // simplification

            SendFile(selectedIp, file);
            MessageBox.Show("✔ Fichier envoyé !");
        }

    }
}