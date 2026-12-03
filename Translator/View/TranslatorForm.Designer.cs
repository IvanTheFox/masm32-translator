namespace Translator.View
{
    partial class TranslatorForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            OutputLabel = new TextBox();
            CodeTextBox = new TextBox();
            label1 = new Label();
            FileNameLabel = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            SaveButton = new Button();
            OpenButton = new Button();
            CloseButton = new Button();
            RunButton = new Button();
            tableLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(OutputLabel, 0, 4);
            tableLayoutPanel1.Controls.Add(CodeTextBox, 0, 2);
            tableLayoutPanel1.Controls.Add(label1, 0, 3);
            tableLayoutPanel1.Controls.Add(FileNameLabel, 0, 1);
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(3);
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 75F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Size = new Size(1184, 761);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // OutputLabel
            // 
            OutputLabel.BackColor = Color.FromArgb(30, 30, 30);
            OutputLabel.BorderStyle = BorderStyle.FixedSingle;
            OutputLabel.Dock = DockStyle.Fill;
            OutputLabel.Font = new Font("Cascadia Code", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            OutputLabel.ForeColor = Color.White;
            OutputLabel.Location = new Point(3, 591);
            OutputLabel.Margin = new Padding(0);
            OutputLabel.Multiline = true;
            OutputLabel.Name = "OutputLabel";
            OutputLabel.ReadOnly = true;
            OutputLabel.ScrollBars = ScrollBars.Vertical;
            OutputLabel.Size = new Size(1178, 167);
            OutputLabel.TabIndex = 6;
            // 
            // CodeTextBox
            // 
            CodeTextBox.AcceptsReturn = true;
            CodeTextBox.AcceptsTab = true;
            CodeTextBox.AllowDrop = true;
            CodeTextBox.BackColor = Color.FromArgb(30, 30, 30);
            CodeTextBox.BorderStyle = BorderStyle.FixedSingle;
            CodeTextBox.Dock = DockStyle.Fill;
            CodeTextBox.Font = new Font("Cascadia Code", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CodeTextBox.ForeColor = Color.White;
            CodeTextBox.Location = new Point(3, 68);
            CodeTextBox.Margin = new Padding(0);
            CodeTextBox.Multiline = true;
            CodeTextBox.Name = "CodeTextBox";
            CodeTextBox.ScrollBars = ScrollBars.Vertical;
            CodeTextBox.Size = new Size(1178, 498);
            CodeTextBox.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(35, 35, 35);
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Dock = DockStyle.Left;
            label1.Font = new Font("Cascadia Code", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(3, 569);
            label1.Margin = new Padding(0, 3, 0, 0);
            label1.Name = "label1";
            label1.Size = new Size(170, 22);
            label1.TabIndex = 2;
            label1.Text = "Информация о сборке:";
            // 
            // FileNameLabel
            // 
            FileNameLabel.AutoSize = true;
            FileNameLabel.BackColor = Color.FromArgb(35, 35, 35);
            FileNameLabel.BorderStyle = BorderStyle.FixedSingle;
            FileNameLabel.Dock = DockStyle.Left;
            FileNameLabel.Font = new Font("Cascadia Code", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FileNameLabel.Location = new Point(3, 46);
            FileNameLabel.Margin = new Padding(0, 3, 0, 0);
            FileNameLabel.Name = "FileNameLabel";
            FileNameLabel.Size = new Size(34, 22);
            FileNameLabel.TabIndex = 4;
            FileNameLabel.Text = "...";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(SaveButton);
            flowLayoutPanel1.Controls.Add(OpenButton);
            flowLayoutPanel1.Controls.Add(CloseButton);
            flowLayoutPanel1.Controls.Add(RunButton);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(3, 3);
            flowLayoutPanel1.Margin = new Padding(0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1178, 40);
            flowLayoutPanel1.TabIndex = 5;
            // 
            // SaveButton
            // 
            SaveButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            SaveButton.BackColor = Color.FromArgb(30, 30, 30);
            SaveButton.BackgroundImage = Properties.Resources.save_icon;
            SaveButton.BackgroundImageLayout = ImageLayout.Zoom;
            SaveButton.FlatStyle = FlatStyle.Flat;
            SaveButton.Location = new Point(0, 0);
            SaveButton.Margin = new Padding(0, 0, 5, 0);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(40, 40);
            SaveButton.TabIndex = 0;
            SaveButton.UseVisualStyleBackColor = false;
            SaveButton.Click += SaveButton_Click;
            // 
            // OpenButton
            // 
            OpenButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            OpenButton.BackColor = Color.FromArgb(30, 30, 30);
            OpenButton.BackgroundImage = Properties.Resources.open_icon;
            OpenButton.BackgroundImageLayout = ImageLayout.Zoom;
            OpenButton.FlatStyle = FlatStyle.Flat;
            OpenButton.Location = new Point(45, 0);
            OpenButton.Margin = new Padding(0, 0, 5, 0);
            OpenButton.Name = "OpenButton";
            OpenButton.Size = new Size(40, 40);
            OpenButton.TabIndex = 1;
            OpenButton.UseVisualStyleBackColor = false;
            OpenButton.Click += OpenButton_Click;
            // 
            // CloseButton
            // 
            CloseButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            CloseButton.BackColor = Color.FromArgb(30, 30, 30);
            CloseButton.BackgroundImage = Properties.Resources.close_icon;
            CloseButton.BackgroundImageLayout = ImageLayout.Zoom;
            CloseButton.FlatStyle = FlatStyle.Flat;
            CloseButton.Location = new Point(90, 0);
            CloseButton.Margin = new Padding(0, 0, 5, 0);
            CloseButton.Name = "CloseButton";
            CloseButton.Size = new Size(40, 40);
            CloseButton.TabIndex = 3;
            CloseButton.UseVisualStyleBackColor = false;
            CloseButton.Click += CloseButton_Click;
            // 
            // RunButton
            // 
            RunButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            RunButton.BackColor = Color.FromArgb(30, 30, 30);
            RunButton.BackgroundImage = Properties.Resources.run_icon;
            RunButton.BackgroundImageLayout = ImageLayout.Zoom;
            RunButton.FlatStyle = FlatStyle.Flat;
            RunButton.Location = new Point(135, 0);
            RunButton.Margin = new Padding(0, 0, 5, 0);
            RunButton.Name = "RunButton";
            RunButton.Size = new Size(40, 40);
            RunButton.TabIndex = 2;
            RunButton.UseVisualStyleBackColor = false;
            RunButton.Click += RunButton_Click;
            // 
            // TranslatorForm
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.FromArgb(20, 20, 20);
            ClientSize = new Size(1184, 761);
            Controls.Add(tableLayoutPanel1);
            Font = new Font("Cascadia Code", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5);
            Name = "TranslatorForm";
            Text = "Транслятор (ТЯП и МТ)";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private TextBox CodeTextBox;
        private Label label1;
        private Label FileNameLabel;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button SaveButton;
        private Button OpenButton;
        private Button RunButton;
        private Button CloseButton;
        private TextBox OutputLabel;
    }
}