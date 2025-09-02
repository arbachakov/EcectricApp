using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Model.PowerLine;

namespace ElectricApp4
{
    public partial class MainForm
    {
        private void SetupDataGridViews()
        {
            dataGridViewInput.AutoGenerateColumns = false;
            dataGridViewInput.DataSource = _powerLines;

            dataGridViewInput.CellValueChanged += DataGridViewInput_CellValueChanged;
            dataGridViewInput.AllowUserToAddRows = false;

            AddColumn(dataGridViewInput, "Марка", nameof(PowerLine.Mark));
            AddColumn(dataGridViewInput, "Напряжение, кВ", nameof(PowerLine.Voltage));
            AddColumn(dataGridViewInput, "Мощность, МВт", nameof(PowerLine.Power));
            AddColumn(dataGridViewInput, "Cos", nameof(PowerLine.Cos));
            AddColumn(dataGridViewInput, "L, км", nameof(PowerLine.Length));
            AddColumn(dataGridViewInput, "Материал", nameof(PowerLine.CabelCore), typeof(PowerLine.CabelCoreMat));
            AddColumn(dataGridViewInput, "Прокладка", nameof(PowerLine.LayEnv), typeof(PowerLine.LayingEnvironment));
            AddColumn(dataGridViewInput, "Фазность", nameof(PowerLine.Pha), typeof(PowerLine.Phase));

            AddColumn(dataGridViewInput, "Ток, А", nameof(PowerLine.Current));
            AddColumn(dataGridViewInput, "Номинальный ток Автомата, А", nameof(PowerLine.NominalCurrentBreaker));
            AddColumn(dataGridViewInput, "Ток нерасцепления Автомата, А", nameof(PowerLine.UncouplingCurrentBreaker));
            AddColumn(dataGridViewInput, "Сечение, мм2", nameof(PowerLine.Section));

            AddColumn(dataGridViewInput, "dU, кВ", nameof(PowerLine.VoltageDrop));
            AddColumn(dataGridViewInput, "ΣdU, кВ", nameof(PowerLine.ResultVoltageDrop));

            AddColumn(dataGridViewInput, "Мощность тр-ра, кВА", nameof(PowerLine.TransformerPower));
            AddColumn(dataGridViewInput, "Сопр. тр-ра, Ом", nameof(PowerLine.TransformerResistance));

            AddColumn(dataGridViewInput, "Уд. сопр., Ом/км", nameof(PowerLine.Resistivity));
            AddColumn(dataGridViewInput, "Сопр. ЛЭП, Ом", nameof(PowerLine.LineResistance));

            dataGridViewInput.ColumnHeaderMouseClick += DataGridViewInput_ColumnHeaderMouseClick;
        }

        private void InitializeDataGridView()
        {
            dataGridViewInput.DataError += (sender, e) =>
            {
                e.ThrowException = false;
                MessageBox.Show($"Ошибка ввода: {e.Exception.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };
        }

        private void AddColumn(DataGridView grid, string header, string property, Type enumType = null)
        {
            if (enumType != null && enumType.IsEnum)
            {

                // Получаем словарь с описаниями
                var descriptions = EnumHelper.GetEnumDescriptions(enumType);

                // Создаем колонку с выпадающим списком
                var comboBoxColumn = new DataGridViewComboBoxColumn
                {
                    HeaderText = header,
                    DataPropertyName = property, // Привязка к свойству
                    DataSource = new BindingSource(descriptions, null),
                    DisplayMember = "Value", // Отображаемое значение (текст из Description)
                    ValueMember = "Key"      // Значение для привязки (значение перечисления)
                };

                grid.Columns.Add(comboBoxColumn);
            }
            else if (property == nameof(PowerLine.TransformerPower))
            {
                var transformerPowers = Excell.TransformerData?.Keys.ToList() ?? new List<double>();

                // Добавляем 0 как значение по умолчанию
                if (!transformerPowers.Contains(0))
                    transformerPowers.Insert(0, 0);

                var comboBoxColumn = new DataGridViewComboBoxColumn
                {
                    HeaderText = header,
                    DataPropertyName = property,
                    DataSource = transformerPowers,
                    ValueType = typeof(double)
                };

                grid.Columns.Add(comboBoxColumn);
            }
            else
            {
                grid.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = header,
                    DataPropertyName = property
                });
            }
        }

        private void DataGridViewInput_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            DataGridViewColumn column = dataGridViewInput.Columns[e.ColumnIndex];
            string propertyName = column.DataPropertyName;

            if (string.IsNullOrEmpty(propertyName))
                return;

            // Определяем направление сортировки
            if (propertyName == _lastSortedColumn)
            {
                _isAscending = !_isAscending; // Меняем направление, если кликнули по тому же столбцу
            }
            else
            {
                _lastSortedColumn = propertyName;
                _isAscending = true; // Новый столбец - сортируем по возрастанию
            }

            // Сортируем данные
            var dataSource = dataGridViewInput.DataSource as BindingList<PowerLine>;
            if (dataSource != null)
            {
                SortData(dataSource, propertyName, _isAscending);
            }

            // Обновляем иконки сортировки
            UpdateSortGlyph(column);
        }

        private void SortData(BindingList<PowerLine> list, string propertyName, bool ascending)
        {
            if (list.Count == 0) return;

            // Создаем временный список для сортировки
            var sortedList = ascending
                ? new BindingList<PowerLine>(list.OrderBy(x => GetPropertyValue(x, propertyName)).ToList())
                : new BindingList<PowerLine>(list.OrderByDescending(x => GetPropertyValue(x, propertyName)).ToList());

            // Очищаем и добавляем отсортированные элементы
            list.Clear();
            foreach (var item in sortedList)
            {
                list.Add(item);
            }
        }

        private object GetPropertyValue(PowerLine item, string propertyName)
        {
            return item.GetType().GetProperty(propertyName)?.GetValue(item, null);
        }

        private void UpdateSortGlyph(DataGridViewColumn sortedColumn)
        {
            // Сбрасываем иконки у всех столбцов
            foreach (DataGridViewColumn column in dataGridViewInput.Columns)
            {
                column.HeaderCell.SortGlyphDirection = SortOrder.None;
            }

            // Устанавливаем иконку для текущего столбца
            sortedColumn.HeaderCell.SortGlyphDirection = _isAscending
                ? SortOrder.Ascending
                : SortOrder.Descending;
        }

        private void DataGridViewInput_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= _powerLines.Count) return;
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var powerLine = _powerLines[e.RowIndex];
                if (powerLine != null)
                {
                    // Если изменилась мощность трансформатора - обновляем сопротивление
                    if (dataGridViewInput.Columns[e.ColumnIndex].DataPropertyName == nameof(PowerLine.TransformerPower))
                    {
                        powerLine.UpdateTransformerResistance();
                    }

                    powerLine.CheckAndUpdateSection(); // Проверяем сечение при изменении параметров
                    UpdateAllHints();
                }
            }
        }

        //private void DataGridViewInput_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        //{
        //    if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= _powerLines.Count) return;

        //    var powerLine = _powerLines[e.RowIndex];
        //    if (powerLine != null)
        //    {
        //        // Если изменилась мощность трансформатора - обновляем сопротивление
        //        if (e.ColumnIndex >= 0 && dataGridViewInput.Columns[e.ColumnIndex].DataPropertyName == nameof(PowerLine.TransformerPower))
        //        {
        //            powerLine.UpdateTransformerResistance();
        //        }

        //        powerLine.CheckAndUpdateSection();
        //        UpdateAllHints();
        //    }
        //}

    }
}
