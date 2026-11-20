using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace AES128_GUI
{
    public partial class AES128_GUI : Form
    {
        private byte[] key;
        private byte[] roundKeys = new byte[176];

        private string inputFile = string.Empty;
        private string outPutDir = string.Empty;

        public AES128_GUI()
        {
            InitializeComponent();

            // Set default selected index for combo list
            CB_EncryptionSettings.SelectedIndex = 0;

            // Generate AES-128 Key
            SetKey(GenerateKey());

            // Set InputFileDialog settings
            InputFilesDialog.Multiselect = false;
            InputFilesDialog.FileName = "";

            // Set ImportKeyDialog settings
            KeyDialog.Title = "Import AES-128 key";
            KeyDialog.Filter = "AES Key Files (*.key)|*.key";
            KeyDialog.DefaultExt = "key";
            KeyDialog.Multiselect = false;
            KeyDialog.FileName = "";

            // Set DumpKeyDialog settings
            DumpKeyDialog.Title = "Dump AES-128 key";
            DumpKeyDialog.Filter = "AES Key Files (*.key)|*.key";
            DumpKeyDialog.DefaultExt = "key";
            DumpKeyDialog.AddExtension = true;
            DumpKeyDialog.OverwritePrompt = true;
            DumpKeyDialog.CheckPathExists = true;
            DumpKeyDialog.FileName = "AES128.key";
        }

        private void ThreadsSlider_ValueChanged(object sender, EventArgs e)
        {
            NumberOfThreads.Text = ThreadsSlider.Value.ToString();
        }

        private void BTN_GenerateKey_Click(object sender, EventArgs e)
        {
            SetKey(GenerateKey());
        }

        private byte[] GenerateKey()
        {
            return RandomNumberGenerator.GetBytes(16);
        }

        private void SetKey(byte[] newKey)
        {
            if (newKey.Length != 16)
            {
                throw new ArgumentException("Invalid AES-128 key.");
            }

            key = newKey;

            KeyExpansion(key, roundKeys);

            TB_Key.Text = Convert.ToHexString(key);
        }

        private void BTN_ChooseFile_Click(object sender, EventArgs e)
        {
            if (InputFilesDialog.ShowDialog(this) == DialogResult.OK)
            {
                inputFile = InputFilesDialog.FileName;

                TB_InputFile.Text = Path.GetFileName(inputFile);
            }
        }

        private void BTN_OutputDir_Click(object sender, EventArgs e)
        {
            if (OutputDirectoryDialog.ShowDialog(this) == DialogResult.OK)
            {
                outPutDir = OutputDirectoryDialog.SelectedPath;

                TB_OutputFile.Text = outPutDir;
            }
        }

        private void BTN_Encrypt_Click(object sender, EventArgs e)
        {
            // Validate input file
            if (!File.Exists(inputFile))
            {
                MessageBox.Show("Please select a valid input file.");
                return;
            }

            // Validate output directory
            if (!Directory.Exists(outPutDir))
            {
                MessageBox.Show("Please select a valid output directory.");
                return;
            }

            // Validate AES-128 key
            if (TB_Key.Text.Trim().Length != 32)
            {
                MessageBox.Show("Invalid AES-128 key.");
                return;
            }

            try
            {
                // Get encryption settings
                uint threadCount = (uint)ThreadsSlider.Value;
                int implementation = CB_EncryptionSettings.SelectedIndex;

                // Prepare output file path
                string outputFile = Path.Combine(outPutDir, Path.GetFileName(inputFile) + ".enc");

                // Confirm file overwrite
                if (!ConfirmOverwrite(outputFile))
                {
                    SetStatus("Encryption cancelled.");
                    return;
                }

                // Encrypt file
                double elapsedTime = EncryptFile(inputFile, outputFile, threadCount, implementation);

                ExecutionTime.Text = elapsedTime.ToString() + "ms";
                SetStatus("Successfully encrypted file.");
            }
            catch (Exception ex)
            {
                SetStatus("Encryption error." + ex.Message);
            }
        }

        private void BTN_Decrypt_Click(object sender, EventArgs e)
        {
            // Validate input file
            if (!File.Exists(inputFile))
            {
                MessageBox.Show("Please select a valid input file.");
                return;
            }

            // Validate file extension
            if (!Path.GetExtension(inputFile).Equals(
                ".enc", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Please select an encrypted file.");
                return;
            }

            // Validate output directory
            if (!Directory.Exists(outPutDir))
            {
                MessageBox.Show("Please select a valid output directory.");
                return;
            }

            // Validate AES-128 key
            if (TB_Key.Text.Trim().Length != 32)
            {
                MessageBox.Show("Invalid AES-128 key.");
                return;
            }

            try
            {
                // Get encryption settings
                uint threadCount = (uint)ThreadsSlider.Value;
                int implementation = CB_EncryptionSettings.SelectedIndex;

                // Remove .enc extension
                string outputFile = Path.Combine(outPutDir, Path.GetFileNameWithoutExtension(inputFile));

                // Confirm file overwrite
                if (!ConfirmOverwrite(outputFile))
                {
                    SetStatus("Encryption cancelled.");
                    return;
                }

                // Decrypt file
                double elapsedTime = DecryptFile(
                    inputFile,
                    outputFile,
                    threadCount,
                    implementation
                );

                ExecutionTime.Text = $"{elapsedTime:F3} ms";

                SetStatus("Successfully decrypted file.");
            }
            catch (Exception ex)
            {
                SetStatus("Decryption error: " + ex.Message);
            }
        }

        private void SetStatus(string message)
        {
            Status.Text = "Status: " + message;
        }

        private double EncryptFile(string inputFile, string outputFile, uint threadCount, int implementation)
        {
            // Read input file
            byte[] data = File.ReadAllBytes(inputFile);

            // Generate initial counter
            byte[] initialCounter = new byte[16];

            if (Utils_GenerateInitialCounter(initialCounter) == 0)
            {
                throw new Exception("Failed to generate initial counter.");
            }

            // Start measuring encryption time
            Stopwatch stopwatch = Stopwatch.StartNew();

            int result = Utils_CryptCTRParallel(
                data,
                (nuint)data.Length,
                roundKeys,
                initialCounter,
                threadCount,
                implementation
            );

            stopwatch.Stop();

            if (result == 0)
            {
                throw new Exception("Encryption failed.");
            }

            // Save initial counter and encrypted data
            using (FileStream file = new FileStream(
                outputFile, FileMode.Create, FileAccess.Write))
            {
                file.Write(initialCounter);
                file.Write(data);
            }

            return stopwatch.Elapsed.TotalMilliseconds;
        }

        private double DecryptFile(string inputFile, string outputFile, uint threadCount, int implementation)
        {
            // Read encrypted file
            byte[] fileData = File.ReadAllBytes(inputFile);

            // Validate file size
            if (fileData.Length < 16)
            {
                throw new Exception("Invalid encrypted file.");
            }

            // Extract initial counter
            byte[] initialCounter = new byte[16];

            Array.Copy(fileData, 0, initialCounter, 0, 16);

            // Extract encrypted data
            byte[] data = new byte[fileData.Length - 16]; // Prepare data container without 16byte header

            Array.Copy(fileData, 16, data, 0, data.Length); // We copy data to our data container without header so we start from 16th index

            // Start measuring decryption time
            Stopwatch stopwatch = Stopwatch.StartNew();

            int result = Utils_CryptCTRParallel(
                data,
                (nuint)data.Length,
                roundKeys,
                initialCounter,
                threadCount,
                implementation
            );

            stopwatch.Stop();

            if (result == 0)
            {
                throw new Exception("Decryption failed.");
            }

            // Save decrypted data
            using (FileStream file = new FileStream(
                outputFile, FileMode.Create, FileAccess.Write))
            {
                file.Write(data);
            }

            return stopwatch.Elapsed.TotalMilliseconds;
        }

        [DllImport("AES128_Utils.dll", ExactSpelling = true)]
        public static extern int Utils_CryptCTRParallel(
            [In, Out] byte[] data,
            nuint dataSize,
            [In] byte[] roundKeys,
            [In] byte[] initialCounter,
            uint threadCount,
            int implementation
        );

        [DllImport("AES128_Utils.dll", ExactSpelling = true)]
        public static extern int Utils_GenerateInitialCounter(
            [Out] byte[] initialCounter
        );

        [DllImport("AES128_CPP.dll", ExactSpelling = true)]
        public static extern void KeyExpansion(
            [In] byte[] key,
            [Out] byte[] roundKeys
        );

        private void BTN_ImportKey_Click(object sender, EventArgs e)
        {
            if (KeyDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                string filePath = KeyDialog.FileName;

                // Validate file extension
                if (!Path.GetExtension(filePath).Equals(
                    ".key", StringComparison.OrdinalIgnoreCase))
                {
                    SetStatus("Invalid key file extension.");
                    return;
                }

                // Read key from file
                string importedKey = File.ReadAllText(filePath).Trim();

                // Validate AES-128 key
                if (!IsValidKey(importedKey))
                {
                    SetStatus("Invalid AES-128 key.");
                    return;
                }

                // Convert HEX string to bytes and set key
                SetKey(Convert.FromHexString(importedKey));

                SetStatus("Successfully imported key.");
            }
            catch (Exception ex)
            {
                SetStatus("Key import error: " + ex.Message);
            }
        }

        private bool IsValidKey(string key)
        {
            if (key.Length != 32)
            {
                return false;
            }

            foreach (char c in key)
            {
                if (!Uri.IsHexDigit(c))
                {
                    return false;
                }
            }

            return true;
        }

        private void DumpKey_Click(object sender, EventArgs e)
        {
            if (DumpKeyDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                string filePath = DumpKeyDialog.FileName;

                // Validate file extension
                if (!Path.GetExtension(filePath).Equals(".key", StringComparison.OrdinalIgnoreCase))
                {
                    SetStatus("Invalid key file extension.");
                    return;
                }

                // Convert AES key to HEX string
                string keyHex = Convert.ToHexString(key);

                // Save key to file
                File.WriteAllText(filePath, keyHex);

                SetStatus("Successfully exported key.");
            }
            catch (Exception ex)
            {
                SetStatus("Key export error: " + ex.Message);
            }
        }

        private bool ConfirmOverwrite(string outputFile)
        {
            // Check if output file already exists
            if (!File.Exists(outputFile))
            {
                return true;
            }

            DialogResult result = MessageBox.Show(
                this,
                $"The file \"{Path.GetFileName(outputFile)}\" already exists.\n\n" +
                "Do you want to overwrite it?",
                "Confirm overwrite",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2
            );

            return result == DialogResult.Yes;
        }
    }
}
