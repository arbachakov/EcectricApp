namespace ElectricApp4
{
    partial class MainForm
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
            dataGridViewInput = new DataGridView();
            createPWButton = new Button();
            textBoxLog = new RichTextBox();
            SystemVoltageButton = new Button();
            DeletePWButton = new Button();
            SystemVoltageTextBox = new TextBox();
            SystemVoltageLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInput).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewInput
            // 
            dataGridViewInput.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInput.Location = new Point(12, 12);
            dataGridViewInput.Name = "dataGridViewInput";
            dataGridViewInput.Size = new Size(1558, 235);
            dataGridViewInput.TabIndex = 7;
            // 
            // createPWButton
            // 
            createPWButton.Location = new Point(250, 258);
            createPWButton.Name = "createPWButton";
            createPWButton.Size = new Size(113, 42);
            createPWButton.TabIndex = 10;
            createPWButton.Text = "Создать КЛ";
            createPWButton.UseVisualStyleBackColor = true;
            createPWButton.Click += CreatePWButton_Click;
            // 
            // textBoxLog
            // 
            textBoxLog.Location = new Point(12, 306);
            textBoxLog.Name = "textBoxLog";
            textBoxLog.Size = new Size(1558, 130);
            textBoxLog.TabIndex = 11;
            textBoxLog.Text = "";
            // 
            // SystemVoltageButton
            // 
            SystemVoltageButton.Location = new Point(475, 258);
            SystemVoltageButton.Name = "SystemVoltageButton";
            SystemVoltageButton.Size = new Size(214, 42);
            SystemVoltageButton.TabIndex = 12;
            SystemVoltageButton.Text = "Изменить напряжение системы";
            SystemVoltageButton.UseVisualStyleBackColor = true;
            SystemVoltageButton.Click += SystemVoltageButton_Click;
            // 
            // DeletePWButton
            // 
            DeletePWButton.Location = new Point(131, 258);
            DeletePWButton.Name = "DeletePWButton";
            DeletePWButton.Size = new Size(113, 42);
            DeletePWButton.TabIndex = 14;
            DeletePWButton.Text = "Удалить КЛ";
            DeletePWButton.UseVisualStyleBackColor = true;
            DeletePWButton.Click += DeletePWButton_Click;
            // 
            // UpdateVoltageButton
            // 
            UpdateVoltageButton = new Button();
            UpdateVoltageButton.Location = new Point(695, 258);
            UpdateVoltageButton.Name = "UpdateVoltageButton";
            UpdateVoltageButton.Size = new Size(113, 42);
            UpdateVoltageButton.TabIndex = 17;
            UpdateVoltageButton.Text = "Обновить ΣdU";
            UpdateVoltageButton.UseVisualStyleBackColor = true;
            UpdateVoltageButton.Click += UpdateVoltageButton_Click;
            Controls.Add(UpdateVoltageButton);
            // 
            // SystemVoltageTextBox
            // 
            SystemVoltageTextBox.Location = new Point(369, 269);
            SystemVoltageTextBox.Name = "SystemVoltageTextBox";
            SystemVoltageTextBox.Size = new Size(100, 23);
            SystemVoltageTextBox.TabIndex = 15;
            // 
            // SystemVoltageLabel
            // 
            SystemVoltageLabel.AutoSize = true;
            SystemVoltageLabel.Location = new Point(695, 269);
            SystemVoltageLabel.Name = "SystemVoltageLabel";
            SystemVoltageLabel.Size = new Size(131, 15);
            SystemVoltageLabel.TabIndex = 16;
            SystemVoltageLabel.Text = "Напряжение системы:";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1582, 448);
            Controls.Add(SystemVoltageLabel);
            Controls.Add(SystemVoltageTextBox);
            Controls.Add(DeletePWButton);
            Controls.Add(SystemVoltageButton);
            Controls.Add(textBoxLog);
            Controls.Add(createPWButton);
            Controls.Add(dataGridViewInput);
            Name = "MainForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridViewInput).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private DataGridView dataGridViewInput;
        private Button createPWButton;
        private RichTextBox textBoxLog;
        private Button SystemVoltageButton;
        private Button DeletePWButton;
        private TextBox SystemVoltageTextBox;
        private Label SystemVoltageLabel;
        private Button UpdateVoltageButton;
    }
}
