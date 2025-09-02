using Model;
using OfficeOpenXml;
using OfficeOpenXml.Drawing.Chart;
using System.ComponentModel;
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
        private double _systemVoltage = 0.38;


        public MainForm()
        {

            InitializeComponent();
            InitializeDataGridView();
            // Затем настройка данных
            SetupDataGridViews();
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



        private void SetupLogTextBox()
        {
            textBoxLog.Multiline = true;
            textBoxLog.ReadOnly = true;
        }

        public double SystemVoltage
        {
            get => _systemVoltage;
            set
            {
                _systemVoltage = value;
                UpdateSystemVoltageLabel();
                UpdateAllVoltageDrops();
            }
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