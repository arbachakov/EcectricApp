using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricApp4
{
    public partial class MainForm
    {
        private void CreatePWButton_Click(object sender, EventArgs e)
        {
            // Универсальные параметры для всех ЛЭП
            var powerLine = new PowerLine
            {
                Mark = $"ЛЭП-{_powerLines.Count + 1}",
                Voltage = 0.38,
                Cos = 0.95,
                Power = 10,
                CabelCore = PowerLine.CabelCoreMat.Copper, // Все ЛЭП создаются с медными жилами
                LayEnv = PowerLine.LayingEnvironment.Air,  // Все ЛЭП создаются для воздушной прокладки
                Pha = PowerLine.Phase.P3,                 // Все ЛЭП создаются трёхфазными
                Length = 10
            };
            powerLine.SystemVoltage = SystemVoltage;

            // Если это не первая ЛЭП и выбран родитель - добавляем как дочернюю
            if (_powerLines.Count > 0 && dataGridViewInput.CurrentRow?.DataBoundItem is PowerLine parent)
            {
                parent.AddChild(powerLine);
            }

            // Добавляем ЛЭП в список
            _powerLines.Add(powerLine);

            // Принудительно вызываем проверку для новой ЛЭП
            powerLine.CheckAndUpdateSection();
            powerLine.GetCurrentRec(powerLine.Current);
            UpdateAllHints();
        }


        private void UpdateVoltageButton_Click(object sender, EventArgs e)
        {
            UpdateAllVoltageDrops();
        }

        //Ошибка с вводом ***ERROR***
        private void SystemVoltageButton_Click(object sender, EventArgs e)
        {
            if (double.TryParse(SystemVoltageTextBox.Text, out double voltage) && voltage > 0)
            {
                SystemVoltage = voltage;
            }
            else
            {
                MessageBox.Show("Введите корректное значение напряжения");
            }
        }

        private void UpdateSystemVoltageLabel()
        {
            SystemVoltageLabel.Text = $"Напряжение системы: {SystemVoltage} кВ";
        }

        private void UpdateAllVoltageDrops()
        {
            foreach (var powerLine in _powerLines)
            {
                powerLine.SystemVoltage = SystemVoltage;
                powerLine.UpdateResultVoltageDrop();
            }
        }

        private void DeletePWButton_Click(object sender, EventArgs e)
        {
            if (dataGridViewInput.CurrentRow == null) return;

            DataGridViewRow selectedRow = dataGridViewInput.CurrentRow;
            object dataItem = selectedRow.DataBoundItem;

            if (dataItem is PowerLine powerline)
            {
                powerline.Parent?.RemoveChild(powerline);
                _powerLines.Remove(powerline);
            }
            UpdateAllHints();
        }
    }
}
