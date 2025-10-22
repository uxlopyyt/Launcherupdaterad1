using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Windows.Forms;
using ICSharpCode.SharpZipLib.Zip;

namespace Levania_Launcher
{
    public partial class SplashScreen : Form
    {
        private string versionUrl = "https://raw.githubusercontent.com/uxlopyyt/Launcherupdaterad/main/version.txt";
        private string updateUrl = "https://raw.githubusercontent.com/uxlopyyt/Launcherupdaterad/main/update.zip";
        private string appFolderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MajoLauncher");
        private string versionFilePath;
        private string currentVersion;

        public SplashScreen()
        {
            InitializeComponent();
            EnsureAppDirectory();
            versionFilePath = Path.Combine(appFolderPath, "version.txt");
            currentVersion = File.Exists(versionFilePath) ? File.ReadAllText(versionFilePath).Trim() : "0.0.0";
            EnsureAppRunningFromAppData();
        }

        private void SplashScreen_Load(object sender, EventArgs e)
        {
            loader.Start();
        }

        private void loader_Tick(object sender, EventArgs e)
        {
            guna2Panel2.Width += 5;

            if (guna2Panel2.Width >= 0)
            {
                label2.Text = "Version Kontrol Ediliyor..";
                CheckVersion();
            }
            if (guna2Panel2.Width >= 150)
            {
                label2.Text = "Version Kontrol Edildi.";
            }
            if (guna2Panel2.Width >= guna2Panel1.Width)
            {
                LoginScreen ls = new LoginScreen();
                ls.Show();
                Hide();
                loader.Stop();
            }
        }

        private void EnsureAppDirectory()
        {
            if (!Directory.Exists(appFolderPath))
            {
                Directory.CreateDirectory(appFolderPath);
            }
        }

        private void EnsureAppRunningFromAppData()
        {
            string exePath = Path.Combine(appFolderPath, "LevaniaLauncher.exe");
            if (!Application.ExecutablePath.Equals(exePath, StringComparison.OrdinalIgnoreCase))
            {
                File.Copy(Application.ExecutablePath, exePath, true);
                Process.Start(exePath);
                Application.Exit();
            }
        }

        private void CheckVersion()
        {
            try
            {
                using (WebClient client = new WebClient())
                {
                    string remoteVersion = client.DownloadString(versionUrl).Trim();

                    if (remoteVersion != currentVersion)
                    {
                        loader.Stop();
                        DialogResult dialogResult = MessageBox.Show($"Yeni bir güncelleme mevcut! (Sürüm: {remoteVersion})\nGüncellemek ister misiniz?", "Güncelleme", MessageBoxButtons.YesNo);

                        if (dialogResult == DialogResult.Yes)
                        {
                            DownloadUpdate(remoteVersion);
                        }
                        else
                        {
                            Application.Exit();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Güncelleme kontrolü sırasında bir hata oluştu: {ex.Message}");
            }
        }

        private void DownloadUpdate(string newVersion)
        {
            try
            {
                using (WebClient client = new WebClient())
                {
                    string updateFilePath = Path.Combine(appFolderPath, "update.zip");
                    string extractPath = Path.Combine(appFolderPath, "UpdateTemp");
                    client.DownloadFile(updateUrl, updateFilePath);

                    if (Directory.Exists(extractPath))
                    {
                        Directory.Delete(extractPath, true);
                    }
                    Directory.CreateDirectory(extractPath);

                    using (FileStream fs = File.OpenRead(updateFilePath))
                    using (ZipFile zipFile = new ZipFile(fs))
                    {
                        foreach (ZipEntry entry in zipFile)
                        {
                            if (!entry.IsFile) continue;

                            string entryFileName = entry.Name;
                            string fullZipToPath = Path.Combine(extractPath, entryFileName);
                            string directoryName = Path.GetDirectoryName(fullZipToPath);

                            if (!Directory.Exists(directoryName))
                            {
                                Directory.CreateDirectory(directoryName);
                            }

                            using (Stream zipStream = zipFile.GetInputStream(entry))
                            using (FileStream streamWriter = File.Create(fullZipToPath))
                            {
                                zipStream.CopyTo(streamWriter);
                            }
                        }
                    }

                    foreach (var file in Directory.GetFiles(extractPath, "*", SearchOption.AllDirectories))
                    {
                        string destinationFile = Path.Combine(appFolderPath, file.Substring(extractPath.Length + 1));
                        string destinationDir = Path.GetDirectoryName(destinationFile);

                        if (!Directory.Exists(destinationDir))
                        {
                            Directory.CreateDirectory(destinationDir);
                        }
                        File.Copy(file, destinationFile, true);
                    }

                    File.WriteAllText(versionFilePath, newVersion);
                    Directory.Delete(extractPath, true);
                    File.Delete(updateFilePath);

                    MessageBox.Show("Güncelleme tamamlandı! Uygulama yeniden başlatılacak.");
                    Application.Restart();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Güncelleme indirme sırasında bir hata oluştu: {ex.Message}");
            }
        }
    }
}
