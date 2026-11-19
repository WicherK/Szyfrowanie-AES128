namespace AES128_GUI
{
    public partial class AES128_GUI : Form
    {
        public AES128_GUI()
        {
            InitializeComponent();

            // Set default selected index for combo list
            CB_EncryptionSettings.SelectedIndex = 0;
        }

        private void InputFileContainerWrapper_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ThreadsContainer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ThreadsSlider_ValueChanged(object sender, EventArgs e)
        {
            NumberOfThreads.Text = ThreadsSlider.Value.ToString();
        }
    }
}
