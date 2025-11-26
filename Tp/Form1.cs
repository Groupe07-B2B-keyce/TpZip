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
        private string receivedFilePath = string.Empty; // Chemin du dernier fichier reçu pour la fonction "coller"
        private UdpClient udpDiscovery;
        private TcpListener fileReceiver;
        private const int UDP_PORT = 50010;
        private const int TCP_PORT = 50020;
        private const int UDP_NOTIFICATION_PORT = 50030; // Nouveau port pour la notification
        public Form1()
        {
            InitializeComponent();
        }
        private void StartDiscoveryListener()
        {
            // Listener pour la découverte (répond aux requêtes DISCOVER_KEYCE)
            udpDiscovery = new UdpClient(UDP_PORT);

            Thread t = new Thread(() =>
            {
                while (true)
                {
                    try
                    {
                        IPEndPoint other = new IPEndPoint(IPAddress.Any, 0);
                        byte[] data = udpDiscovery.Receive(ref other);
                        string msg = Encoding.UTF8.GetString(data);

                        if (msg == "DISCOVER_KEYCE")
                        {
                            byte[] reply = Encoding.UTF8.GetBytes("KEYCE_ALIVE");
                            // Répondre directement à l'expéditeur
                            udpDiscovery.Send(reply, reply.Length, other);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Gérer les exceptions de l'UDP
                        Console.WriteLine("Erreur dans StartDiscoveryListener: " + ex.Message);
                    }
                }
            });

            t.IsBackground = true;
            t.Start();
        }
        // Cette fonction n'est plus utilisée dans l'architecture corrigée.
        // Le récepteur TCP gère l'acceptation des connexions.
        // Le transfert est initié par le récepteur (DownloadFile) qui se connecte à l'émetteur (SendFile).
        // L'émetteur doit avoir un listener TCP pour accepter la connexion du récepteur.
        // L'architecture précédente était confuse. Nous allons la simplifier.
        //
        // Nouvelle architecture :
        // 1. Émetteur : Découvre les pairs (UDP 50010).
        // 2. Émetteur : Pour chaque pair, appelle SendFile(ip, filePath).
        // 3. SendFile : Se connecte au pair sur TCP_PORT (50020).
        // 4. Récepteur : Doit avoir un listener TCP (StartFileReceiver) sur TCP_PORT (50020) pour accepter la connexion.
        //
        // L'ancienne fonction StartBroadcastListener est supprimée.
        // Le récepteur TCP (StartFileReceiver) doit être modifié pour gérer la réception.
        //
        // private void StartBroadcastListener() { ... } // Supprimé ou commenté.

        private void StartFileReceiver()
        {
            // Listener TCP pour recevoir les connexions des autres instances (quand elles appellent SendFile)
            fileReceiver = new TcpListener(IPAddress.Any, TCP_PORT);
            fileReceiver.Start();

            while (true)
            {
                try
                {
                    // Accepter la connexion d'un client (un autre PC qui envoie un fichier)
                    TcpClient client = fileReceiver.AcceptTcpClient();
                    // Gérer la réception du fichier dans un thread séparé pour ne pas bloquer le listener
                    Task.Run(() => ReceiveFile(client));
                }
                catch (Exception ex)
                {
                    // Gérer les exceptions du listener TCP
                    Console.WriteLine("Erreur dans StartFileReceiver: " + ex.Message);
                }
            }
        }
        // Cette fonction semble être une tentative d'implémenter le client TCP pour le transfert.
        // Dans l'architecture corrigée, le transfert est initié par l'émetteur (SendFile)
        // et reçu par le récepteur (ReceiveFile).
        // DownloadFile n'est plus nécessaire.
        //
        // private void DownloadFile(string ip, int port, string fileName) { ... } // Supprimé ou commenté.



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
        private void ReceiveFile(TcpClient client)
        {
            try
            {
                using var stream = client.GetStream();

                // 1. Lire la longueur du nom de fichier (4 octets)
                byte[] nameLenBytes = new byte[4];
                int bytesRead = stream.Read(nameLenBytes, 0, 4);
                if (bytesRead != 4) throw new IOException("Erreur de lecture de la longueur du nom de fichier.");
                int nameLen = BitConverter.ToInt32(nameLenBytes, 0);

                // 2. Lire le nom de fichier
                byte[] nameBytes = new byte[nameLen];
                bytesRead = stream.Read(nameBytes, 0, nameLen);
                if (bytesRead != nameLen) throw new IOException("Erreur de lecture du nom de fichier.");
                string fileName = Encoding.UTF8.GetString(nameBytes);

                // Définir le chemin de sauvegarde (par exemple, dans un dossier temporaire ou de téléchargement)
                // Pour l'instant, on utilise le bureau comme dans l'ancien code, mais sans SaveFileDialog
                string savePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);

                using (FileStream fs = new FileStream(savePath, FileMode.Create))
                {
                    // 3. Lire le contenu du fichier
                    stream.CopyTo(fs);
                }

                // 4. Notification et gestion du "coller"
                Invoke(() =>
                {
                    // Stocker le chemin du fichier reçu pour la fonction "coller"
                    receivedFilePath = savePath;

                    ShowNotification("Fichier reçu : " + fileName);
                    MessageBox.Show("✔ Fichier reçu !");
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur dans ReceiveFile: " + ex.Message);
                Invoke(() => MessageBox.Show("Erreur lors de la réception du fichier : " + ex.Message));
            }
            finally
            {
                client.Close();
            }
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

            // Dans BeforeExpand : sous-nœuds
            listViewFiles.Columns.Add("Nom", 400);
            listViewFiles.Columns.Add("Taille", 100);

            // Démarrer les listeners réseau
            StartDiscoveryListener();
            Task.Run(() => StartFileReceiver()); // Doit être asynchrone pour ne pas bloquer l'UI
        }
        private void SendFile(string ip, string filePath)
        {
            try
            {
                using TcpClient client = new TcpClient(ip, TCP_PORT);
                using NetworkStream stream = client.GetStream();

                // 1. Envoyer la longueur du nom de fichier (4 octets)
                byte[] nameBytes = Encoding.UTF8.GetBytes(Path.GetFileName(filePath));
                byte[] nameLen = BitConverter.GetBytes(nameBytes.Length);

                stream.Write(nameLen, 0, 4);

                // 2. Envoyer le nom de fichier
                stream.Write(nameBytes, 0, nameBytes.Length);

                // 3. Envoyer le contenu du fichier
                using FileStream fs = new FileStream(filePath, FileMode.Open);
                fs.CopyTo(stream); // Utilisation de CopyTo pour un transfert plus simple et efficace

                // Le client.Close() est appelé automatiquement par le 'using'
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'envoi du fichier à {ip}: {ex.Message}");
                // Afficher un message d'erreur si l'envoi échoue pour un appareil
                Invoke(() => MessageBox.Show($"Erreur lors de l'envoi du fichier à {ip}: {ex.Message}"));
            }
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

        private void btnPaste_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(receivedFilePath))
            {
                MessageBox.Show("Aucun fichier reçu à coller.");
                return;
            }

            // Simuler le "coller" en déplaçant le fichier reçu dans le dossier courant
            // (Le dossier courant est celui affiché dans txtPath)
            string currentPath = txtPath.Text;
            if (string.IsNullOrEmpty(currentPath) || !Directory.Exists(currentPath))
            {
                MessageBox.Show("Veuillez sélectionner un dossier de destination.");
                return;
            }

            try
            {
                string fileName = Path.GetFileName(receivedFilePath);
                string destinationPath = Path.Combine(currentPath, fileName);

                // Vérifier si le fichier existe déjà et demander confirmation
                if (File.Exists(destinationPath))
                {
                    if (MessageBox.Show($"Le fichier {fileName} existe déjà. Voulez-vous le remplacer ?", "Confirmation", MessageBoxButtons.YesNo) == DialogResult.No)
                    {
                        return;
                    }
                }

                File.Move(receivedFilePath, destinationPath, true);
                receivedFilePath = string.Empty; // Réinitialiser après le "coller"
                MessageBox.Show($"Fichier collé avec succès dans : {destinationPath}");

                // Recharger la vue pour afficher le nouveau fichier
                LoadDirectory(currentPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du collage du fichier : " + ex.Message);
            }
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
            foreach (var deviceIp in devices)
            {
                Task.Run(() => SendFile(deviceIp.ToString(), file));
            }
            MessageBox.Show($"✔ Fichier envoyé à {devices.Count} appareil(s) !");
        }

    }
}