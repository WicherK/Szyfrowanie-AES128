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
            FileSelectionWrapper = new GroupBox();
            FileSelectionContainer = new TableLayoutPanel();
            OutputFileContainerWrapper = new TableLayoutPanel();
            OutputFileContainer = new TableLayoutPanel();
            TB_OutputFile = new TextBox();
            button1 = new Button();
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
            ResultsWrapper = new GroupBox();
            ResultsContainer = new TableLayoutPanel();
            ExecutionTimeLabel = new Label();
            ExecutionTime = new Label();
            Status = new Label();
            FileDialog = new OpenFileDialog();
            AutoSelectTip = new ToolTip(components);
            MainContainer.SuspendLayout();
            Header.SuspendLayout();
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
            ResultsWrapper.SuspendLayout();
            ResultsContainer.SuspendLayout();
            SuspendLayout();
            // 
            // MainContainer
            // 
            MainContainer.ColumnCount = 1;
            MainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            MainContainer.Controls.Add(Header, 0, 0);
            MainContainer.Controls.Add(FileSelectionWrapper, 0, 1);
            MainContainer.Controls.Add(EncryptionMethodsWrapper, 0, 2);
            MainContainer.Controls.Add(ThreadsWrapper, 0, 3);
            MainContainer.Controls.Add(ResultsWrapper, 0, 4);
            MainContainer.Controls.Add(Status, 0, 5);
            MainContainer.Dock = DockStyle.Fill;
            MainContainer.Location = new Point(0, 0);
            MainContainer.Name = "MainContainer";
            MainContainer.Padding = new Padding(10);
            MainContainer.RowCount = 6;
            MainContainer.RowStyles.Add(new RowStyle());
            MainContainer.RowStyles.Add(new RowStyle());
            MainContainer.RowStyles.Add(new RowStyle());
            MainContainer.RowStyles.Add(new RowStyle());
            MainContainer.RowStyles.Add(new RowStyle());
            MainContainer.RowStyles.Add(new RowStyle());
            MainContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            MainContainer.Size = new Size(534, 587);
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
            Header.Location = new Point(13, 13);
            Header.Name = "Header";
            Header.Size = new Size(508, 48);
            Header.TabIndex = 0;
            Header.WrapContents = false;
            // 
            // HeaderLabel
            // 
            HeaderLabel.AutoSize = true;
            HeaderLabel.Font = new Font("Segoe UI", 14F);
            HeaderLabel.Location = new Point(3, 0);
            HeaderLabel.Name = "HeaderLabel";
            HeaderLabel.Padding = new Padding(0, 5, 0, 0);
            HeaderLabel.Size = new Size(136, 30);
            HeaderLabel.TabIndex = 0;
            HeaderLabel.Text = "File encryption";
            // 
            // HeaderLabel2
            // 
            HeaderLabel2.AutoSize = true;
            HeaderLabel2.Font = new Font("Segoe UI", 8F);
            HeaderLabel2.Location = new Point(3, 30);
            HeaderLabel2.Name = "HeaderLabel2";
            HeaderLabel2.Padding = new Padding(0, 5, 0, 0);
            HeaderLabel2.Size = new Size(158, 18);
            HeaderLabel2.TabIndex = 1;
            HeaderLabel2.Text = "AES128 - Counter Mode (CTR)";
            // 
            // FileSelectionWrapper
            // 
            FileSelectionWrapper.AutoSize = true;
            FileSelectionWrapper.Controls.Add(FileSelectionContainer);
            FileSelectionWrapper.Dock = DockStyle.Top;
            FileSelectionWrapper.Location = new Point(10, 74);
            FileSelectionWrapper.Margin = new Padding(0, 10, 0, 0);
            FileSelectionWrapper.Name = "FileSelectionWrapper";
            FileSelectionWrapper.Size = new Size(514, 122);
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
            FileSelectionContainer.Location = new Point(3, 19);
            FileSelectionContainer.Margin = new Padding(0);
            FileSelectionContainer.Name = "FileSelectionContainer";
            FileSelectionContainer.RowCount = 2;
            FileSelectionContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            FileSelectionContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            FileSelectionContainer.Size = new Size(508, 100);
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
            OutputFileContainerWrapper.Location = new Point(0, 50);
            OutputFileContainerWrapper.Margin = new Padding(0);
            OutputFileContainerWrapper.Name = "OutputFileContainerWrapper";
            OutputFileContainerWrapper.RowCount = 2;
            OutputFileContainerWrapper.RowStyles.Add(new RowStyle());
            OutputFileContainerWrapper.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            OutputFileContainerWrapper.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            OutputFileContainerWrapper.Size = new Size(508, 50);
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
            OutputFileContainer.Controls.Add(button1, 1, 0);
            OutputFileContainer.Dock = DockStyle.Fill;
            OutputFileContainer.Location = new Point(0, 21);
            OutputFileContainer.Margin = new Padding(0);
            OutputFileContainer.Name = "OutputFileContainer";
            OutputFileContainer.RowCount = 1;
            OutputFileContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            OutputFileContainer.Size = new Size(508, 29);
            OutputFileContainer.TabIndex = 0;
            // 
            // TB_OutputFile
            // 
            TB_OutputFile.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            TB_OutputFile.Location = new Point(3, 3);
            TB_OutputFile.Name = "TB_OutputFile";
            TB_OutputFile.PlaceholderText = "Choose file to encrypt...";
            TB_OutputFile.ReadOnly = true;
            TB_OutputFile.Size = new Size(375, 23);
            TB_OutputFile.TabIndex = 0;
            TB_OutputFile.TabStop = false;
            // 
            // button1
            // 
            button1.Dock = DockStyle.Fill;
            button1.Location = new Point(384, 3);
            button1.Name = "button1";
            button1.Size = new Size(121, 23);
            button1.TabIndex = 1;
            button1.Text = "Choose output...";
            button1.UseVisualStyleBackColor = true;
            // 
            // OutputFileHeader
            // 
            OutputFileHeader.AutoSize = true;
            OutputFileHeader.Dock = DockStyle.Bottom;
            OutputFileHeader.Font = new Font("Segoe UI", 9F);
            OutputFileHeader.Location = new Point(3, 0);
            OutputFileHeader.Name = "OutputFileHeader";
            OutputFileHeader.Padding = new Padding(3);
            OutputFileHeader.Size = new Size(502, 21);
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
            InputFileContainerWrapper.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            InputFileContainerWrapper.Size = new Size(508, 50);
            InputFileContainerWrapper.TabIndex = 1;
            InputFileContainerWrapper.Paint += InputFileContainerWrapper_Paint;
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
            InputFileContainer.Location = new Point(0, 21);
            InputFileContainer.Margin = new Padding(0);
            InputFileContainer.Name = "InputFileContainer";
            InputFileContainer.RowCount = 1;
            InputFileContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            InputFileContainer.Size = new Size(508, 29);
            InputFileContainer.TabIndex = 0;
            // 
            // BTN_ChooseFile
            // 
            BTN_ChooseFile.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            BTN_ChooseFile.Location = new Point(384, 3);
            BTN_ChooseFile.Name = "BTN_ChooseFile";
            BTN_ChooseFile.Size = new Size(121, 23);
            BTN_ChooseFile.TabIndex = 1;
            BTN_ChooseFile.Text = "Choose file...";
            BTN_ChooseFile.UseVisualStyleBackColor = true;
            // 
            // TB_InputFile
            // 
            TB_InputFile.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            TB_InputFile.Location = new Point(3, 3);
            TB_InputFile.Name = "TB_InputFile";
            TB_InputFile.PlaceholderText = "Choose file to encrypt...";
            TB_InputFile.ReadOnly = true;
            TB_InputFile.Size = new Size(375, 23);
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
            InputFileHeader.Padding = new Padding(3);
            InputFileHeader.Size = new Size(502, 21);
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
            EncryptionMethodsWrapper.Location = new Point(13, 206);
            EncryptionMethodsWrapper.Margin = new Padding(3, 10, 3, 3);
            EncryptionMethodsWrapper.Name = "EncryptionMethodsWrapper";
            EncryptionMethodsWrapper.Padding = new Padding(6);
            EncryptionMethodsWrapper.Size = new Size(508, 66);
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
            CB_EncryptionSettings.Location = new Point(6, 37);
            CB_EncryptionSettings.Name = "CB_EncryptionSettings";
            CB_EncryptionSettings.Size = new Size(496, 23);
            CB_EncryptionSettings.TabIndex = 0;
            // 
            // ImplementationLabel
            // 
            ImplementationLabel.AutoSize = true;
            ImplementationLabel.Dock = DockStyle.Top;
            ImplementationLabel.Location = new Point(6, 22);
            ImplementationLabel.Name = "ImplementationLabel";
            ImplementationLabel.Size = new Size(95, 15);
            ImplementationLabel.TabIndex = 1;
            ImplementationLabel.Text = "Implementation:";
            // 
            // ThreadsWrapper
            // 
            ThreadsWrapper.AutoSize = true;
            ThreadsWrapper.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ThreadsWrapper.Controls.Add(ThreadsContainerHorizontal);
            ThreadsWrapper.Dock = DockStyle.Top;
            ThreadsWrapper.Location = new Point(13, 285);
            ThreadsWrapper.Margin = new Padding(3, 10, 3, 3);
            ThreadsWrapper.Name = "ThreadsWrapper";
            ThreadsWrapper.Padding = new Padding(6);
            ThreadsWrapper.Size = new Size(508, 155);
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
            ThreadsContainerHorizontal.Location = new Point(6, 22);
            ThreadsContainerHorizontal.Name = "ThreadsContainerHorizontal";
            ThreadsContainerHorizontal.RowCount = 3;
            ThreadsContainerHorizontal.RowStyles.Add(new RowStyle());
            ThreadsContainerHorizontal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ThreadsContainerHorizontal.RowStyles.Add(new RowStyle());
            ThreadsContainerHorizontal.Size = new Size(496, 127);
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
            ThreadsContainer.Location = new Point(3, 24);
            ThreadsContainer.Name = "ThreadsContainer";
            ThreadsContainer.RowCount = 2;
            ThreadsContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ThreadsContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            ThreadsContainer.Size = new Size(490, 71);
            ThreadsContainer.TabIndex = 1;
            ThreadsContainer.Paint += ThreadsContainer_Paint;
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
            ThreadsSliderLabelsContainer.Location = new Point(3, 54);
            ThreadsSliderLabelsContainer.Name = "ThreadsSliderLabelsContainer";
            ThreadsSliderLabelsContainer.RowCount = 1;
            ThreadsSliderLabelsContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ThreadsSliderLabelsContainer.Size = new Size(484, 14);
            ThreadsSliderLabelsContainer.TabIndex = 3;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(13, 14);
            label1.TabIndex = 0;
            label1.Text = "1";
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Location = new Point(462, 0);
            label7.Name = "label7";
            label7.Size = new Size(19, 14);
            label7.TabIndex = 6;
            label7.Text = "64";
            // 
            // ThreadsSlider
            // 
            ThreadsSlider.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            ThreadsSlider.LargeChange = 1;
            ThreadsSlider.Location = new Point(3, 3);
            ThreadsSlider.Maximum = 64;
            ThreadsSlider.Minimum = 1;
            ThreadsSlider.Name = "ThreadsSlider";
            ThreadsSlider.Size = new Size(484, 45);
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
            ThreadsInfoContainer.Size = new Size(496, 21);
            ThreadsInfoContainer.TabIndex = 2;
            // 
            // NumberOfThreadsLabel
            // 
            NumberOfThreadsLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            NumberOfThreadsLabel.AutoSize = true;
            NumberOfThreadsLabel.Font = new Font("Segoe UI", 10F);
            NumberOfThreadsLabel.Location = new Point(3, 1);
            NumberOfThreadsLabel.Name = "NumberOfThreadsLabel";
            NumberOfThreadsLabel.Size = new Size(242, 19);
            NumberOfThreadsLabel.TabIndex = 0;
            NumberOfThreadsLabel.Text = "Number of threads";
            // 
            // NumberOfThreads
            // 
            NumberOfThreads.Anchor = AnchorStyles.Right;
            NumberOfThreads.AutoSize = true;
            NumberOfThreads.Font = new Font("Segoe UI", 12F);
            NumberOfThreads.Location = new Point(474, 0);
            NumberOfThreads.Name = "NumberOfThreads";
            NumberOfThreads.Size = new Size(19, 21);
            NumberOfThreads.TabIndex = 1;
            NumberOfThreads.Text = "1";
            // 
            // BTN_AutoThreads
            // 
            BTN_AutoThreads.Dock = DockStyle.Top;
            BTN_AutoThreads.Location = new Point(3, 101);
            BTN_AutoThreads.Name = "BTN_AutoThreads";
            BTN_AutoThreads.Size = new Size(490, 23);
            BTN_AutoThreads.TabIndex = 3;
            BTN_AutoThreads.Text = "Auto select";
            AutoSelectTip.SetToolTip(BTN_AutoThreads, "Program will automatically choose max available threads for your PC");
            BTN_AutoThreads.UseVisualStyleBackColor = true;
            // 
            // ResultsWrapper
            // 
            ResultsWrapper.AutoSize = true;
            ResultsWrapper.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ResultsWrapper.Controls.Add(ResultsContainer);
            ResultsWrapper.Dock = DockStyle.Top;
            ResultsWrapper.Location = new Point(13, 453);
            ResultsWrapper.Margin = new Padding(3, 10, 3, 3);
            ResultsWrapper.Name = "ResultsWrapper";
            ResultsWrapper.Size = new Size(508, 64);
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
            ResultsContainer.Controls.Add(ExecutionTimeLabel, 0, 0);
            ResultsContainer.Controls.Add(ExecutionTime, 0, 1);
            ResultsContainer.Dock = DockStyle.Fill;
            ResultsContainer.Location = new Point(3, 19);
            ResultsContainer.Margin = new Padding(0);
            ResultsContainer.Name = "ResultsContainer";
            ResultsContainer.RowCount = 2;
            ResultsContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            ResultsContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            ResultsContainer.Size = new Size(502, 42);
            ResultsContainer.TabIndex = 0;
            // 
            // ExecutionTimeLabel
            // 
            ExecutionTimeLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            ExecutionTimeLabel.AutoSize = true;
            ExecutionTimeLabel.Font = new Font("Segoe UI", 10F);
            ExecutionTimeLabel.Location = new Point(0, 2);
            ExecutionTimeLabel.Margin = new Padding(0);
            ExecutionTimeLabel.Name = "ExecutionTimeLabel";
            ExecutionTimeLabel.Size = new Size(101, 19);
            ExecutionTimeLabel.TabIndex = 0;
            ExecutionTimeLabel.Text = "Execution time:";
            // 
            // ExecutionTime
            // 
            ExecutionTime.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            ExecutionTime.AutoSize = true;
            ExecutionTime.Font = new Font("Segoe UI", 12F);
            ExecutionTime.Location = new Point(230, 21);
            ExecutionTime.Name = "ExecutionTime";
            ExecutionTime.Size = new Size(41, 21);
            ExecutionTime.TabIndex = 1;
            ExecutionTime.Text = "- ms";
            // 
            // Status
            // 
            Status.AutoSize = true;
            Status.Dock = DockStyle.Fill;
            Status.Location = new Point(13, 520);
            Status.Name = "Status";
            Status.Size = new Size(508, 57);
            Status.TabIndex = 2;
            Status.Text = "Status: Choose file to encrypt";
            Status.TextAlign = ContentAlignment.BottomLeft;
            // 
            // FileDialog
            // 
            FileDialog.FileName = "openFileDialog1";
            // 
            // AES128_GUI
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 243, 243);
            ClientSize = new Size(534, 587);
            Controls.Add(MainContainer);
            MinimumSize = new Size(550, 626);
            Name = "AES128_GUI";
            Text = "AES128 - File encryption";
            MainContainer.ResumeLayout(false);
            MainContainer.PerformLayout();
            Header.ResumeLayout(false);
            Header.PerformLayout();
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
            ResultsWrapper.ResumeLayout(false);
            ResultsWrapper.PerformLayout();
            ResultsContainer.ResumeLayout(false);
            ResultsContainer.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel MainContainer;
        private FlowLayoutPanel Header;
        private Label HeaderLabel;
        private Label HeaderLabel2;
        private GroupBox FileSelectionWrapper;
        private OpenFileDialog FileDialog;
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
        private TableLayoutPanel ResultsContainer;
        private Label ExecutionTimeLabel;
        private Label ExecutionTime;
        private Label Status;
        private Label ImplementationLabel;
        private ToolTip AutoSelectTip;
        private Button button1;
    }
}
