using System.ComponentModel;

namespace Translator.View
{
    public partial class TranslatorForm : Form, ITranslatorView
    {
        public event Action? RunCodeRequest;
        public event Action<string>? FileOpened;
        public event Action? SaveFileRequest;
        public event Action? CloseFileRequest;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CurrentFile
        {
            get => FileNameLabel.Text;
            set => FileNameLabel.Text = value;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CurrentCode
        {
            get => CodeTextBox.Text;
            set => CodeTextBox.Text = value;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string OutputText
        {
            get => OutputLabel.Text;
            set
            {
                OutputLabel.Text = value;
                OutputLabel.SelectionStart = OutputLabel.TextLength;
                OutputLabel.ScrollToCaret();
            }
        }

        public TranslatorForm()
        {
            InitializeComponent();
        }

        private void SaveButton_Click(object sender, EventArgs e) => SaveFileRequest?.Invoke();
        private void OpenButton_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dlg = new() { Filter = "TYAP files (*.tyap)|*.tyap" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            FileOpened?.Invoke(dlg.FileName);
        }
        private void CloseButton_Click(object sender, EventArgs e) => CloseFileRequest?.Invoke();
        private void RunButton_Click(object sender, EventArgs e) => RunCodeRequest?.Invoke();
    }
}
