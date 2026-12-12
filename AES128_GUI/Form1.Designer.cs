namespace AES128_GUI
{
    partial class AES128_GUI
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
            MainContainer = new TableLayoutPanel();
            Header = new FlowLayoutPanel();
            HeaderLabel = new Label();
            HeaderLabel2 = new Label();
            KeyGenerationWrapper = new GroupBox();
            KeyGenerationContainer = new TableLayoutPanel();
            TB_Key = new TextBox();
            BTN_GenerateKey = new Button();
            BTN_ImportKey = new Button();
            DumpKey = new Button();
            FileSelectionWrapper = new GroupBox();
            FileSelectionContainer = new TableLayoutPanel();
            OutputFileContainerWrapper = new TableLayoutPanel();
            OutputFileContainer = new TableLayoutPanel();
            TB_OutputFile = new TextBox();
            BTN_OutputDir = new Button();
            OutputFileHeader = new Label();
            InputFileContainerWrapper = new TableLayoutPanel();
            InputFileContainer = new TableLayoutPanel();
            BTN_ChooseFile = new Button();
            TB_InputFile = new TextBox();
            InputFileHeader = new Label();
            EncryptionMethodsWrapper = new GroupBox();
            CB_EncryptionSettings = new ComboBox();
            ImplementationLabel = new Label();
            ThreadsWrapper = new GroupBox();
            ThreadsContainerHorizontal = new TableLayoutPanel();
            ThreadsContainer = new TableLayoutPanel();
            ThreadsSliderLabelsContainer = new TableLayoutPanel();
            label1 = new Label();
            label7 = new Label();
            ThreadsSlider = new TrackBar();
            ThreadsInfoContainer = new TableLayoutPanel();
            NumberOfThreadsLabel = new Label();
            NumberOfThreads = new Label();
            BTN_AutoThreads = new Button();
            EncryptContainer = new TableLayoutPanel();
            BTN_Encrypt = new Button();
            BTN_Decrypt = new Button();
            ResultsWrapper = new GroupBox();
            ResultsContainer = new TableLayoutPanel();
            TimeContainer = new TableLayoutPanel();
            ExecutionTimeLabel = new Label();
            ExecutionTime = new Label();
            ProcessingProgressBar = new ProgressBar();
            Status = new Label();
            InputFilesDialog = new OpenFileDialog();
            AutoSelectTip = new ToolTip(components);
            OutputDirectoryDialog = new FolderBrowserDialog();
            KeyDialog = new OpenFileDialog();
            DumpKeyDialog = new SaveFileDialog();
            GaliosFieldWrapper = new GroupBox();
            GaloisFieldSpawnerContainer = new TextBox();
            GaloisFieldSpawn_BTN = new Button();
            GaloisFieldContainer = new TableLayoutPanel();
            MainContainer.SuspendLayout();
            Header.SuspendLayout();
            KeyGenerationWrapper.SuspendLayout();
            KeyGenerationContainer.SuspendLayout();
            FileSelectionWrapper.SuspendLayout();
            FileSelectionContainer.SuspendLayout();
            OutputFileContainerWrapper.SuspendLayout();
            OutputFileContainer.SuspendLayout();
            InputFileContainerWrapper.SuspendLayout();
            InputFileContainer.SuspendLayout();
            EncryptionMethodsWrapper.SuspendLayout();
            ThreadsWrapper.SuspendLayout();
            ThreadsContainerHorizontal.SuspendLayout();
            ThreadsContainer.SuspendLayout();
            ThreadsSliderLabelsContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ThreadsSlider).BeginInit();
            ThreadsInfoContainer.SuspendLayout();
            EncryptContainer.SuspendLayout();
            ResultsWrapper.SuspendLayout();
            ResultsContainer.SuspendLayout();
            TimeContainer.SuspendLayout();
            GaliosFieldWrapper.SuspendLayout();
            GaloisFieldContainer.SuspendLayout();
            SuspendLayout();
            // 
            // MainContainer
            // 
            MainContainer.ColumnCount = 1;
            MainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 587F));
            MainContainer.Controls.Add(Header, 0, 0);
            MainContainer.Controls.Add(KeyGenerationWrapper, 0, 1);
            MainContainer.Controls.Add(FileSelectionWrapper, 0, 2);
            MainContainer.Controls.Add(EncryptionMethodsWrapper, 0, 3);
            MainContainer.Controls.Add(ThreadsWrapper, 0, 4);
            MainContainer.Controls.Add(EncryptContainer, 0, 5);
            MainContainer.Controls.Add(ResultsWrapper, 0, 6);
            MainContainer.Controls.Add(GaliosFieldWrapper, 0, 7);
            MainContainer.Controls.Add(Status, 0, 8);
            MainContainer.Dock = DockStyle.Fill;
            MainContainer.Location = new Point(0, 0);
            MainContainer.Margin = new Padding(3, 4, 3, 4);
            MainContainer.Name = "MainContainer";
            MainContainer.Padding = new Padding(11, 13, 11, 13);
            MainContainer.RowCount = 9;
            MainContainer.RowStyles.Add(new RowStyle());
            MainContainer.RowStyles.Add(new RowStyle());
            MainContainer.RowStyles.Add(new RowStyle());
            MainContainer.RowStyles.Add(new RowStyle());
            MainContainer.RowStyles.Add(new RowStyle());
            MainContainer.RowStyles.Add(new RowStyle());
            MainContainer.RowStyles.Add(new RowStyle());
            MainContainer.RowStyles.Add(new RowStyle());
            MainContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            MainContainer.Size = new Size(610, 1053);
            MainContainer.TabIndex = 0;
            // 
            // Header
            // 
            Header.AutoSize = true;
            Header.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Header.Controls.Add(HeaderLabel);
            Header.Controls.Add(HeaderLabel2);
            Header.Dock = DockStyle.Top;
            Header.FlowDirection = FlowDirection.TopDown;
            Header.Location = new Point(14, 17);
            Header.Margin = new Padding(3, 4, 3, 4);
            Header.Name = "Header";
            Header.Size = new Size(582, 65);
            Header.TabIndex = 0;
            Header.WrapContents = false;
            // 
            // HeaderLabel
            // 
            HeaderLabel.AutoSize = true;
            HeaderLabel.Font = new Font("Segoe UI", 14F);
            HeaderLabel.Location = new Point(3, 0);
            HeaderLabel.Name = "HeaderLabel";
            HeaderLabel.Padding = new Padding(0, 7, 0, 0);
            HeaderLabel.Size = new Size(172, 39);
            HeaderLabel.TabIndex = 0;
            HeaderLabel.Text = "File encryption";
            // 
            // HeaderLabel2
            // 
            HeaderLabel2.AutoSize = true;
            HeaderLabel2.Font = new Font("Segoe UI", 8F);
            HeaderLabel2.Location = new Point(3, 39);
            HeaderLabel2.Name = "HeaderLabel2";
            HeaderLabel2.Padding = new Padding(0, 7, 0, 0);
            HeaderLabel2.Size = new Size(196, 26);
            HeaderLabel2.TabIndex = 1;
            HeaderLabel2.Text = "AES128 - Counter Mode (CTR)";
            // 
            // KeyGenerationWrapper
            // 
            KeyGenerationWrapper.AutoSize = true;
            KeyGenerationWrapper.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            KeyGenerationWrapper.Controls.Add(KeyGenerationContainer);
            KeyGenerationWrapper.Dock = DockStyle.Top;
            KeyGenerationWrapper.Location = new Point(14, 90);
            KeyGenerationWrapper.Margin = new Padding(3, 4, 3, 4);
            KeyGenerationWrapper.Name = "KeyGenerationWrapper";
            KeyGenerationWrapper.Padding = new Padding(3, 4, 3, 4);
            KeyGenerationWrapper.Size = new Size(582, 72);
            KeyGenerationWrapper.TabIndex = 4;
            KeyGenerationWrapper.TabStop = false;
            KeyGenerationWrapper.Text = "Encryption Key (HEX)";
            // 
            // KeyGenerationContainer
            // 
            KeyGenerationContainer.AutoSize = true;
            KeyGenerationContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            KeyGenerationContainer.ColumnCount = 4;
            KeyGenerationContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45.4545441F));
            KeyGenerationContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18.181818F));
            KeyGenerationContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18.181818F));
            KeyGenerationContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18.181818F));
            KeyGenerationContainer.Controls.Add(TB_Key, 0, 0);
            KeyGenerationContainer.Controls.Add(BTN_GenerateKey, 1, 0);
            KeyGenerationContainer.Controls.Add(BTN_ImportKey, 2, 0);
            KeyGenerationContainer.Controls.Add(DumpKey, 3, 0);
            KeyGenerationContainer.Dock = DockStyle.Top;
            KeyGenerationContainer.Location = new Point(3, 24);
            KeyGenerationContainer.Margin = new Padding(3, 4, 3, 4);
            KeyGenerationContainer.Name = "KeyGenerationContainer";
            KeyGenerationContainer.RowCount = 1;
            KeyGenerationContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            KeyGenerationContainer.Size = new Size(576, 44);
            KeyGenerationContainer.TabIndex = 0;
            // 
            // TB_Key
            // 
            TB_Key.Dock = DockStyle.Top;
            TB_Key.Enabled = false;
            TB_Key.Location = new Point(3, 4);
            TB_Key.Margin = new Padding(3, 4, 3, 4);
            TB_Key.Name = "TB_Key";
            TB_Key.Size = new Size(255, 27);
            TB_Key.TabIndex = 0;
            TB_Key.TabStop = false;
            // 
            // BTN_GenerateKey
            // 
            BTN_GenerateKey.Dock = DockStyle.Top;
            BTN_GenerateKey.Location = new Point(264, 4);
            BTN_GenerateKey.Margin = new Padding(3, 4, 3, 4);
            BTN_GenerateKey.Name = "BTN_GenerateKey";
            BTN_GenerateKey.Size = new Size(98, 31);
            BTN_GenerateKey.TabIndex = 1;
            BTN_GenerateKey.Text = "Generate Key";
            BTN_GenerateKey.UseVisualStyleBackColor = true;
            BTN_GenerateKey.Click += BTN_GenerateKey_Click;
            // 
            // BTN_ImportKey
            // 
            BTN_ImportKey.Dock = DockStyle.Fill;
            BTN_ImportKey.Location = new Point(368, 4);
            BTN_ImportKey.Margin = new Padding(3, 4, 3, 4);
            BTN_ImportKey.Name = "BTN_ImportKey";
            BTN_ImportKey.Size = new Size(98, 36);
            BTN_ImportKey.TabIndex = 2;
            BTN_ImportKey.Text = "Import Key...";
            BTN_ImportKey.UseVisualStyleBackColor = true;
            BTN_ImportKey.Click += BTN_ImportKey_Click;
            // 
            // DumpKey
            // 
            DumpKey.Dock = DockStyle.Fill;
            DumpKey.Location = new Point(472, 4);
            DumpKey.Margin = new Padding(3, 4, 3, 4);
            DumpKey.Name = "DumpKey";
            DumpKey.Size = new Size(101, 36);
            DumpKey.TabIndex = 3;
            DumpKey.Text = "Dump key...";
            DumpKey.UseVisualStyleBackColor = true;
            DumpKey.Click += DumpKey_Click;
            // 
            // FileSelectionWrapper
            // 
            FileSelectionWrapper.AutoSize = true;
            FileSelectionWrapper.Controls.Add(FileSelectionContainer);
            FileSelectionWrapper.Dock = DockStyle.Top;
            FileSelectionWrapper.Location = new Point(11, 179);
            FileSelectionWrapper.Margin = new Padding(0, 13, 0, 0);
            FileSelectionWrapper.Name = "FileSelectionWrapper";
            FileSelectionWrapper.Padding = new Padding(3, 4, 3, 4);
            FileSelectionWrapper.Size = new Size(588, 172);
            FileSelectionWrapper.TabIndex = 1;
            FileSelectionWrapper.TabStop = false;
            FileSelectionWrapper.Text = "File Selection";
            // 
            // FileSelectionContainer
            // 
            FileSelectionContainer.AutoSize = true;
            FileSelectionContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            FileSelectionContainer.ColumnCount = 1;
            FileSelectionContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            FileSelectionContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            FileSelectionContainer.Controls.Add(OutputFileContainerWrapper, 0, 1);
            FileSelectionContainer.Controls.Add(InputFileContainerWrapper, 0, 0);
            FileSelectionContainer.Dock = DockStyle.Top;
            FileSelectionContainer.Location = new Point(3, 24);
            FileSelectionContainer.Margin = new Padding(0);
            FileSelectionContainer.Name = "FileSelectionContainer";
            FileSelectionContainer.RowCount = 2;
            FileSelectionContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            FileSelectionContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            FileSelectionContainer.Size = new Size(582, 144);
            FileSelectionContainer.TabIndex = 0;
            // 
            // OutputFileContainerWrapper
            // 
            OutputFileContainerWrapper.AutoSize = true;
            OutputFileContainerWrapper.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            OutputFileContainerWrapper.ColumnCount = 1;
            OutputFileContainerWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            OutputFileContainerWrapper.Controls.Add(OutputFileContainer, 0, 1);
            OutputFileContainerWrapper.Controls.Add(OutputFileHeader, 0, 0);
            OutputFileContainerWrapper.Dock = DockStyle.Fill;
            OutputFileContainerWrapper.Location = new Point(0, 72);
            OutputFileContainerWrapper.Margin = new Padding(0);
            OutputFileContainerWrapper.Name = "OutputFileContainerWrapper";
            OutputFileContainerWrapper.RowCount = 2;
            OutputFileContainerWrapper.RowStyles.Add(new RowStyle());
            OutputFileContainerWrapper.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            OutputFileContainerWrapper.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            OutputFileContainerWrapper.Size = new Size(582, 72);
            OutputFileContainerWrapper.TabIndex = 2;
            // 
            // OutputFileContainer
            // 
            OutputFileContainer.AutoSize = true;
            OutputFileContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            OutputFileContainer.ColumnCount = 2;
            OutputFileContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
            OutputFileContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            OutputFileContainer.Controls.Add(TB_OutputFile, 0, 0);
            OutputFileContainer.Controls.Add(BTN_OutputDir, 1, 0);
            OutputFileContainer.Dock = DockStyle.Fill;
            OutputFileContainer.Location = new Point(0, 28);
            OutputFileContainer.Margin = new Padding(0);
            OutputFileContainer.Name = "OutputFileContainer";
            OutputFileContainer.RowCount = 1;
            OutputFileContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            OutputFileContainer.Size = new Size(582, 44);
            OutputFileContainer.TabIndex = 0;
            // 
            // TB_OutputFile
            // 
            TB_OutputFile.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            TB_OutputFile.Location = new Point(3, 8);
            TB_OutputFile.Margin = new Padding(3, 4, 3, 4);
            TB_OutputFile.Name = "TB_OutputFile";
            TB_OutputFile.PlaceholderText = "Choose file to encrypt...";
            TB_OutputFile.ReadOnly = true;
            TB_OutputFile.Size = new Size(430, 27);
            TB_OutputFile.TabIndex = 0;
            TB_OutputFile.TabStop = false;
            // 
            // BTN_OutputDir
            // 
            BTN_OutputDir.Dock = DockStyle.Fill;
            BTN_OutputDir.Location = new Point(439, 4);
            BTN_OutputDir.Margin = new Padding(3, 4, 3, 4);
            BTN_OutputDir.Name = "BTN_OutputDir";
            BTN_OutputDir.Size = new Size(140, 36);
            BTN_OutputDir.TabIndex = 1;
            BTN_OutputDir.Text = "Choose output...";
            BTN_OutputDir.UseVisualStyleBackColor = true;
            BTN_OutputDir.Click += BTN_OutputDir_Click;
            // 
            // OutputFileHeader
            // 
            OutputFileHeader.AutoSize = true;
            OutputFileHeader.Dock = DockStyle.Bottom;
            OutputFileHeader.Font = new Font("Segoe UI", 9F);
            OutputFileHeader.Location = new Point(3, 0);
            OutputFileHeader.Name = "OutputFileHeader";
            OutputFileHeader.Padding = new Padding(3, 4, 3, 4);
            OutputFileHeader.Size = new Size(576, 28);
            OutputFileHeader.TabIndex = 1;
            OutputFileHeader.Text = "Output File";
            // 
            // InputFileContainerWrapper
            // 
            InputFileContainerWrapper.AutoSize = true;
            InputFileContainerWrapper.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            InputFileContainerWrapper.ColumnCount = 1;
            InputFileContainerWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            InputFileContainerWrapper.Controls.Add(InputFileContainer, 0, 1);
            InputFileContainerWrapper.Controls.Add(InputFileHeader, 0, 0);
            InputFileContainerWrapper.Dock = DockStyle.Fill;
            InputFileContainerWrapper.Location = new Point(0, 0);
            InputFileContainerWrapper.Margin = new Padding(0);
            InputFileContainerWrapper.Name = "InputFileContainerWrapper";
            InputFileContainerWrapper.RowCount = 2;
            InputFileContainerWrapper.RowStyles.Add(new RowStyle());
            InputFileContainerWrapper.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            InputFileContainerWrapper.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            InputFileContainerWrapper.Size = new Size(582, 72);
            InputFileContainerWrapper.TabIndex = 1;
            // 
            // InputFileContainer
            // 
            InputFileContainer.AutoSize = true;
            InputFileContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            InputFileContainer.ColumnCount = 2;
            InputFileContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
            InputFileContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            InputFileContainer.Controls.Add(BTN_ChooseFile, 1, 0);
            InputFileContainer.Controls.Add(TB_InputFile, 0, 0);
            InputFileContainer.Dock = DockStyle.Fill;
            InputFileContainer.Location = new Point(0, 28);
            InputFileContainer.Margin = new Padding(0);
            InputFileContainer.Name = "InputFileContainer";
            InputFileContainer.RowCount = 1;
            InputFileContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            InputFileContainer.Size = new Size(582, 44);
            InputFileContainer.TabIndex = 0;
            // 
            // BTN_ChooseFile
            // 
            BTN_ChooseFile.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            BTN_ChooseFile.Location = new Point(439, 6);
            BTN_ChooseFile.Margin = new Padding(3, 4, 3, 4);
            BTN_ChooseFile.Name = "BTN_ChooseFile";
            BTN_ChooseFile.Size = new Size(140, 31);
            BTN_ChooseFile.TabIndex = 1;
            BTN_ChooseFile.Text = "Choose file...";
            BTN_ChooseFile.UseVisualStyleBackColor = true;
            BTN_ChooseFile.Click += BTN_ChooseFile_Click;
            // 
            // TB_InputFile
            // 
            TB_InputFile.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            TB_InputFile.Location = new Point(3, 8);
            TB_InputFile.Margin = new Padding(3, 4, 3, 4);
            TB_InputFile.Name = "TB_InputFile";
            TB_InputFile.PlaceholderText = "Choose file to encrypt...";
            TB_InputFile.ReadOnly = true;
            TB_InputFile.Size = new Size(430, 27);
            TB_InputFile.TabIndex = 0;
            TB_InputFile.TabStop = false;
            // 
            // InputFileHeader
            // 
            InputFileHeader.AutoSize = true;
            InputFileHeader.Dock = DockStyle.Bottom;
            InputFileHeader.Font = new Font("Segoe UI", 9F);
            InputFileHeader.Location = new Point(3, 0);
            InputFileHeader.Name = "InputFileHeader";
            InputFileHeader.Padding = new Padding(3, 4, 3, 4);
            InputFileHeader.Size = new Size(576, 28);
            InputFileHeader.TabIndex = 1;
            InputFileHeader.Text = "Input file";
            // 
            // EncryptionMethodsWrapper
            // 
            EncryptionMethodsWrapper.AutoSize = true;
            EncryptionMethodsWrapper.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            EncryptionMethodsWrapper.Controls.Add(CB_EncryptionSettings);
            EncryptionMethodsWrapper.Controls.Add(ImplementationLabel);
            EncryptionMethodsWrapper.Dock = DockStyle.Top;
            EncryptionMethodsWrapper.Location = new Point(14, 364);
            EncryptionMethodsWrapper.Margin = new Padding(3, 13, 3, 4);
            EncryptionMethodsWrapper.Name = "EncryptionMethodsWrapper";
            EncryptionMethodsWrapper.Padding = new Padding(7, 8, 7, 8);
            EncryptionMethodsWrapper.Size = new Size(582, 84);
            EncryptionMethodsWrapper.TabIndex = 2;
            EncryptionMethodsWrapper.TabStop = false;
            EncryptionMethodsWrapper.Text = "Encryption settings";
            // 
            // CB_EncryptionSettings
            // 
            CB_EncryptionSettings.Dock = DockStyle.Top;
            CB_EncryptionSettings.DropDownStyle = ComboBoxStyle.DropDownList;
            CB_EncryptionSettings.FormattingEnabled = true;
            CB_EncryptionSettings.Items.AddRange(new object[] { "C++", "ASM", "ASM-NI" });
            CB_EncryptionSettings.Location = new Point(7, 48);
            CB_EncryptionSettings.Margin = new Padding(3, 4, 3, 4);
            CB_EncryptionSettings.Name = "CB_EncryptionSettings";
            CB_EncryptionSettings.Size = new Size(568, 28);
            CB_EncryptionSettings.TabIndex = 0;
            // 
            // ImplementationLabel
            // 
            ImplementationLabel.AutoSize = true;
            ImplementationLabel.Dock = DockStyle.Top;
            ImplementationLabel.Location = new Point(7, 28);
            ImplementationLabel.Name = "ImplementationLabel";
            ImplementationLabel.Size = new Size(118, 20);
            ImplementationLabel.TabIndex = 1;
            ImplementationLabel.Text = "Implementation:";
            // 
            // ThreadsWrapper
            // 
            ThreadsWrapper.AutoSize = true;
            ThreadsWrapper.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ThreadsWrapper.Controls.Add(ThreadsContainerHorizontal);
            ThreadsWrapper.Dock = DockStyle.Top;
            ThreadsWrapper.Location = new Point(14, 465);
            ThreadsWrapper.Margin = new Padding(3, 13, 3, 4);
            ThreadsWrapper.Name = "ThreadsWrapper";
            ThreadsWrapper.Padding = new Padding(7, 8, 7, 8);
            ThreadsWrapper.Size = new Size(582, 202);
            ThreadsWrapper.TabIndex = 3;
            ThreadsWrapper.TabStop = false;
            ThreadsWrapper.Text = "Thread settings";
            // 
            // ThreadsContainerHorizontal
            // 
            ThreadsContainerHorizontal.AutoSize = true;
            ThreadsContainerHorizontal.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ThreadsContainerHorizontal.ColumnCount = 1;
            ThreadsContainerHorizontal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            ThreadsContainerHorizontal.Controls.Add(ThreadsContainer, 0, 1);
            ThreadsContainerHorizontal.Controls.Add(ThreadsInfoContainer, 0, 0);
            ThreadsContainerHorizontal.Controls.Add(BTN_AutoThreads, 0, 2);
            ThreadsContainerHorizontal.Dock = DockStyle.Top;
            ThreadsContainerHorizontal.Location = new Point(7, 28);
            ThreadsContainerHorizontal.Margin = new Padding(3, 4, 3, 4);
            ThreadsContainerHorizontal.Name = "ThreadsContainerHorizontal";
            ThreadsContainerHorizontal.RowCount = 3;
            ThreadsContainerHorizontal.RowStyles.Add(new RowStyle());
            ThreadsContainerHorizontal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ThreadsContainerHorizontal.RowStyles.Add(new RowStyle());
            ThreadsContainerHorizontal.Size = new Size(568, 166);
            ThreadsContainerHorizontal.TabIndex = 2;
            // 
            // ThreadsContainer
            // 
            ThreadsContainer.AutoSize = true;
            ThreadsContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ThreadsContainer.ColumnCount = 1;
            ThreadsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 85F));
            ThreadsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            ThreadsContainer.Controls.Add(ThreadsSliderLabelsContainer, 0, 1);
            ThreadsContainer.Controls.Add(ThreadsSlider, 0, 0);
            ThreadsContainer.Dock = DockStyle.Top;
            ThreadsContainer.Location = new Point(3, 32);
            ThreadsContainer.Margin = new Padding(3, 4, 3, 4);
            ThreadsContainer.Name = "ThreadsContainer";
            ThreadsContainer.RowCount = 2;
            ThreadsContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ThreadsContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            ThreadsContainer.Size = new Size(562, 91);
            ThreadsContainer.TabIndex = 1;
            // 
            // ThreadsSliderLabelsContainer
            // 
            ThreadsSliderLabelsContainer.ColumnCount = 7;
            ThreadsSliderLabelsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            ThreadsSliderLabelsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            ThreadsSliderLabelsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            ThreadsSliderLabelsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            ThreadsSliderLabelsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            ThreadsSliderLabelsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            ThreadsSliderLabelsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            ThreadsSliderLabelsContainer.Controls.Add(label1, 0, 0);
            ThreadsSliderLabelsContainer.Controls.Add(label7, 6, 0);
            ThreadsSliderLabelsContainer.Dock = DockStyle.Top;
            ThreadsSliderLabelsContainer.Location = new Point(3, 68);
            ThreadsSliderLabelsContainer.Margin = new Padding(3, 4, 3, 4);
            ThreadsSliderLabelsContainer.Name = "ThreadsSliderLabelsContainer";
            ThreadsSliderLabelsContainer.RowCount = 1;
            ThreadsSliderLabelsContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ThreadsSliderLabelsContainer.Size = new Size(556, 19);
            ThreadsSliderLabelsContainer.TabIndex = 3;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(17, 19);
            label1.TabIndex = 0;
            label1.Text = "1";
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Location = new Point(528, 0);
            label7.Name = "label7";
            label7.Size = new Size(25, 19);
            label7.TabIndex = 6;
            label7.Text = "64";
            // 
            // ThreadsSlider
            // 
            ThreadsSlider.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            ThreadsSlider.LargeChange = 1;
            ThreadsSlider.Location = new Point(3, 4);
            ThreadsSlider.Margin = new Padding(3, 4, 3, 4);
            ThreadsSlider.Maximum = 64;
            ThreadsSlider.Minimum = 1;
            ThreadsSlider.Name = "ThreadsSlider";
            ThreadsSlider.Size = new Size(556, 56);
            ThreadsSlider.TabIndex = 0;
            ThreadsSlider.TickFrequency = 8;
            ThreadsSlider.Value = 1;
            ThreadsSlider.ValueChanged += ThreadsSlider_ValueChanged;
            // 
            // ThreadsInfoContainer
            // 
            ThreadsInfoContainer.AutoSize = true;
            ThreadsInfoContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ThreadsInfoContainer.ColumnCount = 2;
            ThreadsInfoContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            ThreadsInfoContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            ThreadsInfoContainer.Controls.Add(NumberOfThreadsLabel, 0, 0);
            ThreadsInfoContainer.Controls.Add(NumberOfThreads, 1, 0);
            ThreadsInfoContainer.Dock = DockStyle.Top;
            ThreadsInfoContainer.Location = new Point(0, 0);
            ThreadsInfoContainer.Margin = new Padding(0);
            ThreadsInfoContainer.Name = "ThreadsInfoContainer";
            ThreadsInfoContainer.RowCount = 1;
            ThreadsInfoContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            ThreadsInfoContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            ThreadsInfoContainer.Size = new Size(568, 28);
            ThreadsInfoContainer.TabIndex = 2;
            // 
            // NumberOfThreadsLabel
            // 
            NumberOfThreadsLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            NumberOfThreadsLabel.AutoSize = true;
            NumberOfThreadsLabel.Font = new Font("Segoe UI", 10F);
            NumberOfThreadsLabel.Location = new Point(3, 2);
            NumberOfThreadsLabel.Name = "NumberOfThreadsLabel";
            NumberOfThreadsLabel.Size = new Size(278, 23);
            NumberOfThreadsLabel.TabIndex = 0;
            NumberOfThreadsLabel.Text = "Number of threads";
            // 
            // NumberOfThreads
            // 
            NumberOfThreads.Anchor = AnchorStyles.Right;
            NumberOfThreads.AutoSize = true;
            NumberOfThreads.Font = new Font("Segoe UI", 12F);
            NumberOfThreads.Location = new Point(542, 0);
            NumberOfThreads.Name = "NumberOfThreads";
            NumberOfThreads.Size = new Size(23, 28);
            NumberOfThreads.TabIndex = 1;
            NumberOfThreads.Text = "1";
            // 
            // BTN_AutoThreads
            // 
            BTN_AutoThreads.Dock = DockStyle.Top;
            BTN_AutoThreads.Location = new Point(3, 131);
            BTN_AutoThreads.Margin = new Padding(3, 4, 3, 4);
            BTN_AutoThreads.Name = "BTN_AutoThreads";
            BTN_AutoThreads.Size = new Size(562, 31);
            BTN_AutoThreads.TabIndex = 3;
            BTN_AutoThreads.Text = "Auto select";
            AutoSelectTip.SetToolTip(BTN_AutoThreads, "Program will automatically choose max available threads for your PC");
            BTN_AutoThreads.UseVisualStyleBackColor = true;
            BTN_AutoThreads.Click += BTN_AutoThreads_Click;
            // 
            // EncryptContainer
            // 
            EncryptContainer.AutoSize = true;
            EncryptContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            EncryptContainer.ColumnCount = 2;
            EncryptContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            EncryptContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            EncryptContainer.Controls.Add(BTN_Encrypt, 1, 0);
            EncryptContainer.Controls.Add(BTN_Decrypt, 0, 0);
            EncryptContainer.Dock = DockStyle.Top;
            EncryptContainer.Location = new Point(11, 684);
            EncryptContainer.Margin = new Padding(0, 13, 0, 0);
            EncryptContainer.Name = "EncryptContainer";
            EncryptContainer.Padding = new Padding(3, 4, 3, 4);
            EncryptContainer.RowCount = 1;
            EncryptContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            EncryptContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            EncryptContainer.Size = new Size(588, 64);
            EncryptContainer.TabIndex = 1;
            // 
            // BTN_Encrypt
            // 
            BTN_Encrypt.Dock = DockStyle.Fill;
            BTN_Encrypt.Location = new Point(294, 4);
            BTN_Encrypt.Margin = new Padding(0);
            BTN_Encrypt.MinimumSize = new Size(0, 47);
            BTN_Encrypt.Name = "BTN_Encrypt";
            BTN_Encrypt.Padding = new Padding(0, 0, 1, 0);
            BTN_Encrypt.Size = new Size(291, 56);
            BTN_Encrypt.TabIndex = 5;
            BTN_Encrypt.Text = "Encrypt File";
            BTN_Encrypt.UseVisualStyleBackColor = true;
            BTN_Encrypt.Click += BTN_Encrypt_Click;
            // 
            // BTN_Decrypt
            // 
            BTN_Decrypt.Dock = DockStyle.Fill;
            BTN_Decrypt.Location = new Point(3, 4);
            BTN_Decrypt.Margin = new Padding(0);
            BTN_Decrypt.MinimumSize = new Size(0, 47);
            BTN_Decrypt.Name = "BTN_Decrypt";
            BTN_Decrypt.Padding = new Padding(1, 0, 0, 0);
            BTN_Decrypt.Size = new Size(291, 56);
            BTN_Decrypt.TabIndex = 6;
            BTN_Decrypt.Text = "Decrypt File";
            BTN_Decrypt.UseVisualStyleBackColor = true;
            BTN_Decrypt.Click += BTN_Decrypt_Click;
            // 
            // ResultsWrapper
            // 
            ResultsWrapper.AutoSize = true;
            ResultsWrapper.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ResultsWrapper.Controls.Add(ResultsContainer);
            ResultsWrapper.Dock = DockStyle.Top;
            ResultsWrapper.Location = new Point(14, 761);
            ResultsWrapper.Margin = new Padding(3, 13, 3, 4);
            ResultsWrapper.Name = "ResultsWrapper";
            ResultsWrapper.Padding = new Padding(3, 4, 3, 4);
            ResultsWrapper.Size = new Size(582, 102);
            ResultsWrapper.TabIndex = 3;
            ResultsWrapper.TabStop = false;
            ResultsWrapper.Text = "Results";
            // 
            // ResultsContainer
            // 
            ResultsContainer.AutoSize = true;
            ResultsContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ResultsContainer.ColumnCount = 1;
            ResultsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            ResultsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            ResultsContainer.Controls.Add(TimeContainer, 0, 0);
            ResultsContainer.Controls.Add(ProcessingProgressBar, 0, 1);
            ResultsContainer.Dock = DockStyle.Top;
            ResultsContainer.Location = new Point(3, 24);
            ResultsContainer.Margin = new Padding(3, 4, 3, 4);
            ResultsContainer.Name = "ResultsContainer";
            ResultsContainer.RowCount = 2;
            ResultsContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            ResultsContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            ResultsContainer.Size = new Size(576, 74);
            ResultsContainer.TabIndex = 1;
            // 
            // TimeContainer
            // 
            TimeContainer.AutoSize = true;
            TimeContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            TimeContainer.ColumnCount = 2;
            TimeContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            TimeContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            TimeContainer.Controls.Add(ExecutionTimeLabel, 0, 0);
            TimeContainer.Controls.Add(ExecutionTime, 1, 0);
            TimeContainer.Dock = DockStyle.Fill;
            TimeContainer.Location = new Point(0, 0);
            TimeContainer.Margin = new Padding(0);
            TimeContainer.Name = "TimeContainer";
            TimeContainer.RowCount = 1;
            TimeContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            TimeContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            TimeContainer.Size = new Size(576, 37);
            TimeContainer.TabIndex = 0;
            // 
            // ExecutionTimeLabel
            // 
            ExecutionTimeLabel.AutoSize = true;
            ExecutionTimeLabel.Dock = DockStyle.Left;
            ExecutionTimeLabel.Font = new Font("Segoe UI", 10F);
            ExecutionTimeLabel.Location = new Point(0, 0);
            ExecutionTimeLabel.Margin = new Padding(0);
            ExecutionTimeLabel.Name = "ExecutionTimeLabel";
            ExecutionTimeLabel.Size = new Size(127, 37);
            ExecutionTimeLabel.TabIndex = 0;
            ExecutionTimeLabel.Text = "Execution time:";
            // 
            // ExecutionTime
            // 
            ExecutionTime.AutoSize = true;
            ExecutionTime.Dock = DockStyle.Right;
            ExecutionTime.Font = new Font("Segoe UI", 12F);
            ExecutionTime.Location = new Point(523, 0);
            ExecutionTime.Name = "ExecutionTime";
            ExecutionTime.Size = new Size(50, 37);
            ExecutionTime.TabIndex = 1;
            ExecutionTime.Text = "- ms";
            // 
            // ProcessingProgressBar
            // 
            ProcessingProgressBar.Dock = DockStyle.Fill;
            ProcessingProgressBar.Location = new Point(0, 37);
            ProcessingProgressBar.Margin = new Padding(0);
            ProcessingProgressBar.MarqueeAnimationSpeed = 30;
            ProcessingProgressBar.Name = "ProcessingProgressBar";
            ProcessingProgressBar.Size = new Size(576, 37);
            ProcessingProgressBar.Style = ProgressBarStyle.Marquee;
            ProcessingProgressBar.TabIndex = 1;
            ProcessingProgressBar.Visible = false;
            // 
            // Status
            // 
            Status.AutoSize = true;
            Status.Dock = DockStyle.Bottom;
            Status.Location = new Point(14, 1020);
            Status.Margin = new Padding(3, 13, 3, 0);
            Status.Name = "Status";
            Status.Size = new Size(582, 20);
            Status.TabIndex = 2;
            Status.Text = "Status: Choose file to encrypt";
            Status.TextAlign = ContentAlignment.BottomLeft;
            // 
            // InputFilesDialog
            // 
            InputFilesDialog.FileName = "openFileDialog1";
            // 
            // KeyDialog
            // 
            KeyDialog.FileName = "openFileDialog1";
            // 
            // GaliosFieldWrapper
            // 
            GaliosFieldWrapper.AutoSize = true;
            GaliosFieldWrapper.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            GaliosFieldWrapper.Controls.Add(GaloisFieldContainer);
            GaliosFieldWrapper.Dock = DockStyle.Top;
            GaliosFieldWrapper.Location = new Point(14, 870);
            GaliosFieldWrapper.Name = "GaliosFieldWrapper";
            GaliosFieldWrapper.Size = new Size(582, 127);
            GaliosFieldWrapper.TabIndex = 5;
            GaliosFieldWrapper.TabStop = false;
            GaliosFieldWrapper.Text = "GaloisField";
            // 
            // GaloisFieldSpawnerContainer
            // 
            GaloisFieldSpawnerContainer.Dock = DockStyle.Fill;
            GaloisFieldSpawnerContainer.Location = new Point(3, 38);
            GaloisFieldSpawnerContainer.Multiline = true;
            GaloisFieldSpawnerContainer.Name = "GaloisFieldSpawnerContainer";
            GaloisFieldSpawnerContainer.ReadOnly = true;
            GaloisFieldSpawnerContainer.ScrollBars = ScrollBars.Vertical;
            GaloisFieldSpawnerContainer.Size = new Size(570, 60);
            GaloisFieldSpawnerContainer.TabIndex = 0;
            // 
            // GaloisFieldSpawn_BTN
            // 
            GaloisFieldSpawn_BTN.Dock = DockStyle.Top;
            GaloisFieldSpawn_BTN.Location = new Point(3, 3);
            GaloisFieldSpawn_BTN.Name = "GaloisFieldSpawn_BTN";
            GaloisFieldSpawn_BTN.Size = new Size(570, 29);
            GaloisFieldSpawn_BTN.TabIndex = 1;
            GaloisFieldSpawn_BTN.Text = "Wypisz GaloisField 100 razy";
            GaloisFieldSpawn_BTN.UseVisualStyleBackColor = true;
            GaloisFieldSpawn_BTN.Click += GaloisFieldSpawn_BTN_Click;
            // 
            // GaloisFieldContainer
            // 
            GaloisFieldContainer.AutoSize = true;
            GaloisFieldContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            GaloisFieldContainer.ColumnCount = 1;
            GaloisFieldContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            GaloisFieldContainer.Controls.Add(GaloisFieldSpawn_BTN, 0, 0);
            GaloisFieldContainer.Controls.Add(GaloisFieldSpawnerContainer, 1, 0);
            GaloisFieldContainer.Dock = DockStyle.Top;
            GaloisFieldContainer.Location = new Point(3, 23);
            GaloisFieldContainer.Name = "GaloisFieldContainer";
            GaloisFieldContainer.RowCount = 2;
            GaloisFieldContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            GaloisFieldContainer.RowStyles.Add(new RowStyle());
            GaloisFieldContainer.Size = new Size(576, 101);
            GaloisFieldContainer.TabIndex = 2;
            // 
            // AES128_GUI
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 243, 243);
            ClientSize = new Size(610, 1053);
            Controls.Add(MainContainer);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(626, 1100);
            Name = "AES128_GUI";
            Text = "AES128 - File encryption";
            MainContainer.ResumeLayout(false);
            MainContainer.PerformLayout();
            Header.ResumeLayout(false);
            Header.PerformLayout();
            KeyGenerationWrapper.ResumeLayout(false);
            KeyGenerationWrapper.PerformLayout();
            KeyGenerationContainer.ResumeLayout(false);
            KeyGenerationContainer.PerformLayout();
            FileSelectionWrapper.ResumeLayout(false);
            FileSelectionWrapper.PerformLayout();
            FileSelectionContainer.ResumeLayout(false);
            FileSelectionContainer.PerformLayout();
            OutputFileContainerWrapper.ResumeLayout(false);
            OutputFileContainerWrapper.PerformLayout();
            OutputFileContainer.ResumeLayout(false);
            OutputFileContainer.PerformLayout();
            InputFileContainerWrapper.ResumeLayout(false);
            InputFileContainerWrapper.PerformLayout();
            InputFileContainer.ResumeLayout(false);
            InputFileContainer.PerformLayout();
            EncryptionMethodsWrapper.ResumeLayout(false);
            EncryptionMethodsWrapper.PerformLayout();
            ThreadsWrapper.ResumeLayout(false);
            ThreadsWrapper.PerformLayout();
            ThreadsContainerHorizontal.ResumeLayout(false);
            ThreadsContainerHorizontal.PerformLayout();
            ThreadsContainer.ResumeLayout(false);
            ThreadsContainer.PerformLayout();
            ThreadsSliderLabelsContainer.ResumeLayout(false);
            ThreadsSliderLabelsContainer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ThreadsSlider).EndInit();
            ThreadsInfoContainer.ResumeLayout(false);
            ThreadsInfoContainer.PerformLayout();
            EncryptContainer.ResumeLayout(false);
            ResultsWrapper.ResumeLayout(false);
            ResultsWrapper.PerformLayout();
            ResultsContainer.ResumeLayout(false);
            ResultsContainer.PerformLayout();
            TimeContainer.ResumeLayout(false);
            TimeContainer.PerformLayout();
            GaliosFieldWrapper.ResumeLayout(false);
            GaliosFieldWrapper.PerformLayout();
            GaloisFieldContainer.ResumeLayout(false);
            GaloisFieldContainer.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel MainContainer;
        private FlowLayoutPanel Header;
        private Label HeaderLabel;
        private Label HeaderLabel2;
        private GroupBox FileSelectionWrapper;
        private OpenFileDialog InputFilesDialog;
        private TableLayoutPanel FileSelectionContainer;
        private TableLayoutPanel InputFileContainer;
        private TextBox TB_InputFile;
        private Button BTN_ChooseFile;
        private TableLayoutPanel InputFileContainerWrapper;
        private Label InputFileHeader;
        private TableLayoutPanel OutputFileContainerWrapper;
        private TableLayoutPanel OutputFileContainer;
        private TextBox TB_OutputFile;
        private Label OutputFileHeader;
        private GroupBox EncryptionMethodsWrapper;
        private ComboBox CB_EncryptionSettings;
        private GroupBox ThreadsWrapper;
        private TableLayoutPanel ThreadsContainer;
        private TrackBar ThreadsSlider;
        private TableLayoutPanel ThreadsContainerHorizontal;
        private TableLayoutPanel ThreadsInfoContainer;
        private Label NumberOfThreadsLabel;
        private Label NumberOfThreads;
        private TableLayoutPanel ThreadsSliderLabelsContainer;
        private Label label1;
        private Label label7;
        private Button BTN_AutoThreads;
        private GroupBox ResultsWrapper;
        private TableLayoutPanel TimeContainer;
        private Label ExecutionTimeLabel;
        private Label ExecutionTime;
        private Label Status;
        private Label ImplementationLabel;
        private ToolTip AutoSelectTip;
        private Button BTN_OutputDir;
        private GroupBox KeyGenerationWrapper;
        private TableLayoutPanel KeyGenerationContainer;
        private TextBox TB_Key;
        private Button BTN_GenerateKey;
        private FolderBrowserDialog OutputDirectoryDialog;
        private Button BTN_Encrypt;
        private TableLayoutPanel EncryptContainer;
        private Button BTN_Decrypt;
        private Button BTN_ImportKey;
        private Button DumpKey;
        private OpenFileDialog KeyDialog;
        private SaveFileDialog DumpKeyDialog;
        private TableLayoutPanel ResultsContainer;
        private ProgressBar ProcessingProgressBar;
        private GroupBox GaliosFieldWrapper;
        private TextBox GaloisFieldSpawnerContainer;
        private Button GaloisFieldSpawn_BTN;
        private TableLayoutPanel GaloisFieldContainer;
    }
}
