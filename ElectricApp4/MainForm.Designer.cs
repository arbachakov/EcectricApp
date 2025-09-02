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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            dataGridViewInput = new DataGridView();
            createPWButton = new Button();
            textBoxLog = new RichTextBox();
            DeletePWButton = new Button();
            voltageGroupBox = new GroupBox();
            radioButton220_380 = new RadioButton();
            radioButton230_400 = new RadioButton();
            transformerGroupBox = new GroupBox();
            transformerResistanceMeasuLabel = new Label();
            tranlsformerResistanceLabel = new Label();
            transformerResistanceTextBox = new TextBox();
            transformerMeasuLabel = new Label();
            transformerPowerLabel = new Label();
            comboBox1 = new ComboBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInput).BeginInit();
            voltageGroupBox.SuspendLayout();
            transformerGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewInput
            // 
            dataGridViewInput.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInput.Location = new Point(190, 12);
            dataGridViewInput.Name = "dataGridViewInput";
            dataGridViewInput.Size = new Size(1380, 235);
            dataGridViewInput.TabIndex = 7;
            // 
            // createPWButton
            // 
            createPWButton.Location = new Point(12, 194);
            createPWButton.Name = "createPWButton";
            createPWButton.Size = new Size(82, 42);
            createPWButton.TabIndex = 10;
            createPWButton.Text = "Создать КЛ";
            createPWButton.UseVisualStyleBackColor = true;
            createPWButton.Click += CreatePWButton_Click;
            // 
            // textBoxLog
            // 
            textBoxLog.Location = new Point(190, 253);
            textBoxLog.Name = "textBoxLog";
            textBoxLog.Size = new Size(1380, 159);
            textBoxLog.TabIndex = 11;
            textBoxLog.Text = "";
            // 
            // DeletePWButton
            // 
            DeletePWButton.Location = new Point(100, 194);
            DeletePWButton.Name = "DeletePWButton";
            DeletePWButton.Size = new Size(82, 42);
            DeletePWButton.TabIndex = 14;
            DeletePWButton.Text = "Удалить КЛ";
            DeletePWButton.UseVisualStyleBackColor = true;
            DeletePWButton.Click += DeletePWButton_Click;
            // 
            // voltageGroupBox
            // 
            voltageGroupBox.Controls.Add(radioButton220_380);
            voltageGroupBox.Controls.Add(radioButton230_400);
            voltageGroupBox.Location = new Point(12, 12);
            voltageGroupBox.Name = "voltageGroupBox";
            voltageGroupBox.Size = new Size(172, 53);
            voltageGroupBox.TabIndex = 15;
            voltageGroupBox.TabStop = false;
            voltageGroupBox.Text = "Напряжение системы";
            // 
            // radioButton220_380
            // 
            radioButton220_380.AutoSize = true;
            radioButton220_380.Location = new Point(88, 22);
            radioButton220_380.Name = "radioButton220_380";
            radioButton220_380.Size = new Size(76, 19);
            radioButton220_380.TabIndex = 1;
            radioButton220_380.Text = "220/380 В";
            radioButton220_380.UseVisualStyleBackColor = true;
            // 
            // radioButton230_400
            // 
            radioButton230_400.AutoSize = true;
            radioButton230_400.Checked = true;
            radioButton230_400.Location = new Point(6, 22);
            radioButton230_400.Name = "radioButton230_400";
            radioButton230_400.Size = new Size(76, 19);
            radioButton230_400.TabIndex = 0;
            radioButton230_400.TabStop = true;
            radioButton230_400.Text = "230/400 В";
            radioButton230_400.UseVisualStyleBackColor = true;
            // 
            // transformerGroupBox
            // 
            transformerGroupBox.Controls.Add(transformerResistanceMeasuLabel);
            transformerGroupBox.Controls.Add(tranlsformerResistanceLabel);
            transformerGroupBox.Controls.Add(transformerResistanceTextBox);
            transformerGroupBox.Controls.Add(transformerMeasuLabel);
            transformerGroupBox.Controls.Add(transformerPowerLabel);
            transformerGroupBox.Controls.Add(comboBox1);
            transformerGroupBox.Location = new Point(12, 71);
            transformerGroupBox.Name = "transformerGroupBox";
            transformerGroupBox.Size = new Size(172, 117);
            transformerGroupBox.TabIndex = 16;
            transformerGroupBox.TabStop = false;
            transformerGroupBox.Text = "Трансформатор";
            // 
            // transformerResistanceMeasuLabel
            // 
            transformerResistanceMeasuLabel.AutoSize = true;
            transformerResistanceMeasuLabel.Location = new Point(102, 86);
            transformerResistanceMeasuLabel.Name = "transformerResistanceMeasuLabel";
            transformerResistanceMeasuLabel.Size = new Size(34, 15);
            transformerResistanceMeasuLabel.TabIndex = 5;
            transformerResistanceMeasuLabel.Text = ", кВА";
            // 
            // tranlsformerResistanceLabel
            // 
            tranlsformerResistanceLabel.AutoSize = true;
            tranlsformerResistanceLabel.Location = new Point(6, 65);
            tranlsformerResistanceLabel.Name = "tranlsformerResistanceLabel";
            tranlsformerResistanceLabel.Size = new Size(97, 15);
            tranlsformerResistanceLabel.TabIndex = 4;
            tranlsformerResistanceLabel.Text = "Сопротивление:";
            // 
            // transformerResistanceTextBox
            // 
            transformerResistanceTextBox.Location = new Point(6, 83);
            transformerResistanceTextBox.Name = "transformerResistanceTextBox";
            transformerResistanceTextBox.Size = new Size(90, 23);
            transformerResistanceTextBox.TabIndex = 3;
            // 
            // transformerMeasuLabel
            // 
            transformerMeasuLabel.AutoSize = true;
            transformerMeasuLabel.Location = new Point(82, 42);
            transformerMeasuLabel.Name = "transformerMeasuLabel";
            transformerMeasuLabel.Size = new Size(34, 15);
            transformerMeasuLabel.TabIndex = 2;
            transformerMeasuLabel.Text = ", кВА";
            // 
            // transformerPowerLabel
            // 
            transformerPowerLabel.AutoSize = true;
            transformerPowerLabel.Location = new Point(6, 21);
            transformerPowerLabel.Name = "transformerPowerLabel";
            transformerPowerLabel.Size = new Size(70, 15);
            transformerPowerLabel.TabIndex = 1;
            transformerPowerLabel.Text = "Мощность:";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(6, 39);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(70, 23);
            comboBox1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(14, 253);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(170, 159);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 17;
            pictureBox1.TabStop = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1582, 424);
            Controls.Add(pictureBox1);
            Controls.Add(transformerGroupBox);
            Controls.Add(voltageGroupBox);
            Controls.Add(DeletePWButton);
            Controls.Add(textBoxLog);
            Controls.Add(createPWButton);
            Controls.Add(dataGridViewInput);
            Name = "MainForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridViewInput).EndInit();
            voltageGroupBox.ResumeLayout(false);
            voltageGroupBox.PerformLayout();
            transformerGroupBox.ResumeLayout(false);
            transformerGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);

        }

        #endregion
        private DataGridView dataGridViewInput;
        private Button createPWButton;
        private RichTextBox textBoxLog;
        private Button DeletePWButton;
        private GroupBox voltageGroupBox;
        private RadioButton radioButton220_380;
        private RadioButton radioButton230_400;
        private GroupBox transformerGroupBox;
        private Label transformerMeasuLabel;
        private Label transformerPowerLabel;
        private ComboBox comboBox1;
        private Label transformerResistanceMeasuLabel;
        private Label tranlsformerResistanceLabel;
        private TextBox transformerResistanceTextBox;
        private PictureBox pictureBox1;
    }
}
