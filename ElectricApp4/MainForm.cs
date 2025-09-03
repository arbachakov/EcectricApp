using Model;
using OfficeOpenXml;
using OfficeOpenXml.Drawing.Chart;
using System.ComponentModel;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Windows.Forms;

namespace ElectricApp4
{
    public partial class MainForm : Form
    {
        private readonly BindingList<PowerLine> _powerLines = new();
        private readonly StringBuilder _logMessages = new();
        private string _lastSortedColumn;
        private bool _isAscending = true;
        private PowerSystem _powerSystem = new PowerSystem();
        private Transformer _transformer = new Transformer();

        public MainForm()
        {

            InitializeComponent();
            InitializeDataGridView();
            // Затем настройка данных
            SetupDataGridViews();
            InitializeVoltageSystem();
            SetupLogTextBox();
            UpdateAllHints();
            try
            {
                Excell.LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных из Excel: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        public PowerSystem PowerSystem => _powerSystem;
        public Transformer PowerTransformer => _transformer;

        private void InitializeVoltageSystem()
        {
            // Связываем RadioButton с системой напряжения
            radioButton230_400.CheckedChanged += VoltageStandard_CheckedChanged;
            radioButton220_380.CheckedChanged += VoltageStandard_CheckedChanged;

            // Устанавливаем начальное значение
            radioButton230_400.Checked = true;
        }

        private void VoltageStandard_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton230_400.Checked)
                _powerSystem.CurrentStandard = PowerSystem.VoltageStandard.Standard230_400;
            else
                _powerSystem.CurrentStandard = PowerSystem.VoltageStandard.Standard220_380;

            // Обновляем все ЛЭП при изменении стандарта
            UpdateAllPowerLines();
        }

        private void UpdateAllPowerLines()
        {
            foreach (var powerLine in _powerLines)
            {
                powerLine.UpdateVoltageFromSystem(_powerSystem);
                powerLine.UpdateCurrent();
                powerLine.UpdateVoltageDrop(powerLine.Pha, powerLine.CabelCore);
            }
            UpdateAllHints();
        }

        private void SetupLogTextBox()
        {
            textBoxLog.Multiline = true;
            textBoxLog.ReadOnly = true;
        }

        // В MainForm.Designer.cs добавим обработку подсказок
        private void UpdateAllHints()
        {
            var allHints = new StringBuilder();
            System.Drawing.Color finalColor = System.Drawing.Color.Black;

            foreach (var line in _powerLines)
            {
                line.UpdateHintMessage();
                if (!string.IsNullOrEmpty(line.HintMessage))
                {
                    allHints.AppendLine(line.HintMessage);

                    // Выбираем "наиболее важный" цвет (красный > оранжевый > синий > зеленый)
                    if (line.HintColor == System.Drawing.Color.Red ||
                        (finalColor != System.Drawing.Color.Red && line.HintColor == System.Drawing.Color.Orange) ||
                        (finalColor != System.Drawing.Color.Red && finalColor != System.Drawing.Color.Orange && line.HintColor == System.Drawing.Color.Blue))
                    {
                        finalColor = line.HintColor;
                    }
                }
            }

            textBoxLog.Text = allHints.ToString();
            textBoxLog.ForeColor = finalColor;
        }
    }
}