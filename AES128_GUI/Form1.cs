// ============================================================================
// Project:       AES-128 File Encryption
// Course:        Języki Asemblerowe
//
// Author:        kw316202
// Semester:      5
// Academic Year: 2026/2027
// Date:          04.12.2026
// Version:       1.0.0
//
// Description:
// AES-128 file encryption and decryption in CTR (Counter Mode).
// AES encrypts successive 128-bit counter blocks to generate a keystream,
// which is XORed with the input data. Each initial counter consists of
// a 96-bit nonce and a 32-bit counter.
//
// File description:
// Windows Forms interface for key management, file selection, encryption,
// decryption, implementation selection and performance measurements.
// Native C++ and x64 assembly implementations are accessed through P/Invoke.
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

        private bool isProcessing = false;

        public AES128_GUI()
        {
            InitializeComponent();

            // Set default selected index for combo list
            CB_EncryptionSettings.SelectedIndex = 0;

            // Configure available implementations
            CB_EncryptionSettings.Items.Clear();

            CB_EncryptionSettings.Items.Add("C++");
            CB_EncryptionSettings.Items.Add("ASM");

            if (Utils_IsAESNISupported() == 1)
            {
                CB_EncryptionSettings.Items.Add("ASM (AES-NI)");
            }

            CB_EncryptionSettings.SelectedIndex = 0;

            // Set default thread count
            SetDefaultThreadCount();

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

        private async void BTN_Encrypt_Click(object sender, EventArgs e)
        {
            if (isProcessing)
            {
                return;
            }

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
            if (!IsValidKey(TB_Key.Text.Trim()))
            {
                MessageBox.Show("Invalid AES-128 key.");
                return;
            }

            try
            {
                // Get encryption settings
                uint threadCount = (uint)ThreadsSlider.Value;
                int implementation = CB_EncryptionSettings.SelectedIndex;

                // Store input file path
                string sourceFile = inputFile;

                // Prepare output file path
                string outputFile = Path.Combine(outPutDir, Path.GetFileName(sourceFile) + ".enc");

                // Confirm overwrite
                if (!ConfirmOverwrite(outputFile))
                {
                    SetStatus("Encryption cancelled.");
                    return;
                }

                // Disable controls
                SetProcessingState(true);

                ExecutionTime.Text = "-";
                SetStatus("Encrypting file...");

                // Run encryption on a worker thread
                double elapsedTime = await Task.Run(() =>
                {
                    return EncryptFile(sourceFile, outputFile, threadCount, implementation);
                });

                // Update GUI
                ExecutionTime.Text = $"{elapsedTime:F3} ms";
                System.Windows.Forms.Clipboard.SetText(elapsedTime.ToString());

                SetStatus("Successfully encrypted file.");
            }
            catch (Exception ex)
            {
                SetStatus("Encryption error: " + ex.Message);
            }
            finally
            {
                // Restore controls
                SetProcessingState(false);
            }
        }

        private async void BTN_Decrypt_Click(object sender, EventArgs e)
        {
            if (isProcessing)
            {
                return;
            }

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
            if (!IsValidKey(TB_Key.Text.Trim()))
            {
                MessageBox.Show("Invalid AES-128 key.");
                return;
            }

            try
            {
                // Get decryption settings
                uint threadCount = (uint)ThreadsSlider.Value;
                int implementation = CB_EncryptionSettings.SelectedIndex;

                // Store input file path
                string sourceFile = inputFile;

                // Prepare output file path
                string outputFile = Path.Combine(outPutDir, Path.GetFileNameWithoutExtension(sourceFile));

                // Confirm overwrite
                if (!ConfirmOverwrite(outputFile))
                {
                    SetStatus("Decryption cancelled.");
                    return;
                }

                // Disable controls
                SetProcessingState(true);

                ExecutionTime.Text = "-";
                SetStatus("Decrypting file...");

                // Run decryption on a worker thread
                double elapsedTime = await Task.Run(() =>
                {
                    return DecryptFile(sourceFile, outputFile, threadCount, implementation);
                });

                // Update GUI
                ExecutionTime.Text = $"{elapsedTime:F3} ms";

                SetStatus("Successfully decrypted file.");
            }
            catch (Exception ex)
            {
                SetStatus("Decryption error: " + ex.Message);
            }
            finally
            {
                // Restore controls
                SetProcessingState(false);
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

            int result = Utils_CryptCTRParallel(data, (nuint)data.Length, roundKeys, initialCounter, threadCount, implementation);

            stopwatch.Stop();

            if (result == 0)
            {
                throw new Exception("Encryption failed.");
            }

            // Save initial counter and encrypted data
            using (FileStream file = new FileStream(outputFile, FileMode.Create, FileAccess.Write))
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

            int result = Utils_CryptCTRParallel(data, (nuint)data.Length, roundKeys, initialCounter, threadCount, implementation);

            stopwatch.Stop();

            if (result == 0)
            {
                throw new Exception("Decryption failed.");
            }

            // Save decrypted data
            using (FileStream file = new FileStream(outputFile, FileMode.Create, FileAccess.Write))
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

        [DllImport("AES128_Utils.dll", ExactSpelling = true)]
        public static extern int Utils_IsAESNISupported();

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
                if (!Path.GetExtension(filePath).Equals(".key", StringComparison.OrdinalIgnoreCase))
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

        private void SetDefaultThreadCount()
        {
            // Detect logical processors
            int logicalProcessors = Environment.ProcessorCount;

            // Limit thread count to supported range
            ThreadsSlider.Value = Math.Clamp(logicalProcessors, 1, 64);

            // Update thread count label
            NumberOfThreads.Text = ThreadsSlider.Value.ToString();
        }

        private void BTN_AutoThreads_Click(object sender, EventArgs e)
        {
            // Set default thread count
            SetDefaultThreadCount();
        }

        private void SetProcessingState(bool processing)
        {
            isProcessing = processing;

            // Progress bar animation
            ProcessingProgressBar.Visible = processing;

            ProcessingProgressBar.Style = processing ? ProgressBarStyle.Marquee : ProgressBarStyle.Blocks;

            ProcessingProgressBar.MarqueeAnimationSpeed = processing ? 30 : 0;

            BTN_Encrypt.Enabled = !processing;
            BTN_Decrypt.Enabled = !processing;

            BTN_GenerateKey.Enabled = !processing;
            BTN_ImportKey.Enabled = !processing;
            DumpKey.Enabled = !processing;

            BTN_ChooseFile.Enabled = !processing;
            BTN_OutputDir.Enabled = !processing;

            ThreadsSlider.Enabled = !processing;
            CB_EncryptionSettings.Enabled = !processing;

            TB_Key.ReadOnly = true;

            UseWaitCursor = processing;
        }

        private void GaloisFieldSpawn_BTN_Click(object sender, EventArgs e)
        {
            GaloisFieldSpawnerContainer.Text = "";
            for (int i = 1; i <= 100; i++)
            {
                GaloisFieldSpawnerContainer.Text += $"Galois Field - {i}\r\n";
            }
        }
    }
}
