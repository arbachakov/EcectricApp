using OfficeOpenXml.Drawing.Chart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public partial class PowerLine
    {

        public void AddChild(PowerLine child)
        {
            if (child == null) throw new ArgumentNullException(nameof(child));
            if (child.Parent != null) throw new InvalidOperationException("ЛЭП уже имеет родителя.");

            child.Parent = this; // Устанавливаем текущую ЛЭП как родителя
            child.Level = this.Level + 1; // Уровень дочерней ЛЭП на 1 больше, чем у родителя
            Children.Add(child);
            UpdateMark();
        }

        public void RemoveChild(PowerLine child)
        {
            if (child == null) throw new ArgumentNullException(nameof(child));
            if (!Children.Contains(child)) throw new InvalidOperationException("ЛЭП не является дочерней.");

            child.Parent = null; // Убираем связь с родителем
            child.Level = 0; // Сбрасываем уровень
            Children.Remove(child);
            UpdateMark();
        }

        public void UpdateMark()
        {
            if (Parent == null)
            {
                // Если нет родителя, это корневая ЛЭП
                Mark = "ЛЭП-1";
                SystemVoltage = 0.38;
            }
            else
            {
                // Рекурсивно строим путь
                var parentIndex = Parent.Children.IndexOf(this) + 1; // Индекс текущей ЛЭП среди дочерних элементов родителя
                var parentMark = Parent.Mark;
                Mark = $"{parentMark}.{parentIndex}";
            }

            // Обновляем марки всех дочерних ЛЭП
            foreach (var child in Children)
            {
                child.UpdateMark();
            }
        }


        public void UpdateCurrent()
        {
            if (Voltage == 0.22)
            { 
                Current = Power / (Voltage * Cos * Math.Sqrt(3)); 
            }
            else if (Voltage == 0.38)
            {
                Current = Power / (Voltage * Cos);
            }
            GetCurrentRec(Current);
        }

        public void UpdateVoltageDrop(Phase phase, CabelCoreMat cabelCoreMat)
        {
            int n = 0;  double c = 0;
            if (phase == Phase.P1 && cabelCoreMat == CabelCoreMat.Aluminium)
            { n = 1; c = 7.4; }
            else if (phase == Phase.P1 && cabelCoreMat == CabelCoreMat.Copper)
            { n = 1; c = 12.1; }
            else if (phase == Phase.P3 && cabelCoreMat == CabelCoreMat.Aluminium)
            { n = 3; c = 44; }
            else if (phase == Phase.P3 && cabelCoreMat == CabelCoreMat.Copper)
            { n = 3; c = 72.4; }

            VoltageDrop = Power * Length / (Section * c * n);
            UpdateResultVoltageDrop();
        }


        public void UpdateResultVoltageDrop()
        {
            if (Parent == null)
            {
                // Для корневой ЛЭП: напряжение системы - падение на линии
                ResultVoltageDrop = SystemVoltage - VoltageDrop;
            }
            else
            {
                // Для дочерних ЛЭП: напряжение родителя - падение на линии
                ResultVoltageDrop = Parent.ResultVoltageDrop - VoltageDrop;
            }

            // Обновляем все дочерние ЛЭП
            foreach (var child in Children)
            {
                child.UpdateResultVoltageDrop();
            }
        }

        public void UpdateLineResistance()
        {
            // Сопротивление = удельное сопротивление * длина
            LineResistance = Resistivity * Length;
        }

        public void UpdateResistivityFromData()
        {
            if (CabelCore == CabelCoreMat.None || Section == 0)
            {
                Console.WriteLine($"Не заданы материал или сечение: CabelCore={CabelCore}, Section={Section}");
                return;
            }

            if (Excell.ResistivityData == null)
            {
                Console.WriteLine("ResistivityData не загружена");
                return;
            }

            if (!Excell.ResistivityData.TryGetValue(CabelCore, out var materialData))
            {
                Console.WriteLine($"Нет данных для материала: {CabelCore}");
                return;
            }

            if (!materialData.TryGetValue(Section, out double resistivity))
            {
                Console.WriteLine($"Нет данных для сечения {Section} мм² в материале {CabelCore}");
                return;
            }

            Resistivity = resistivity;
            Console.WriteLine($"Установлено удельное сопротивление: {resistivity} Ом/км для {CabelCore} {Section}мм²");
        }

        public void UpdateTransformerResistance()
        {
            if (TransformerPower > 0 && Excell.TransformerData.TryGetValue(TransformerPower, out double resistance))
            {
                TransformerResistance = resistance;
            }
            else
            {
                TransformerResistance = 0;
            }
        }

        public void CalculateUncouplingCurrentBreaker()
        {
            UncouplingCurrentBreaker = NominalCurrentBreaker * 1.13;
        }

        public void CheckAndUpdateSection()
        {


            if (CabelCore == CabelCoreMat.None || LayEnv == LayingEnvironment.None || Pha == Phase.None)
            {

                return;
            }

            var key = (CabelCore, Pha, LayEnv);
            if (!Excell.CableData.TryGetValue(key, out var sections))
            {

                return;
            }

            var suitableSection = sections.FirstOrDefault(s => s.Current >= Current);
            if (suitableSection.Section == 0)
            {

                return;
            }

            // Проверка на меньшее сечение
            var smallerSection = sections.LastOrDefault(s => s.Current < Current && s.Section < Section);
            if (smallerSection.Section > 0)
            {
                
            }
            UpdateResistivityFromData();

        }

        public void GetCurrentRec(double current)
        {

            foreach (var nominalCurrent in _nominalCurrents)
            {
                if (current < nominalCurrent)
                {
                    // Проверка на меньший номинал
                    if (NominalCurrentBreaker > nominalCurrent)
                    {
                        
                    }

                    return;
                }
            }

        }

        // Добавим в PowerLine.Methods.cs
        public void UpdateHintMessage()
        {
            if (CabelCore == CabelCoreMat.None || LayEnv == LayingEnvironment.None || Pha == Phase.None)
            {
                HintMessage = $"{Mark}: ❤️ Заполните все параметры кабеля";
                HintColor = System.Drawing.Color.Orange; // Предупреждение (не все параметры выбраны)
                return;
            }

            var key = (CabelCore, Pha, LayEnv);
            if (!Excell.CableData.TryGetValue(key, out var sections))
            {
                HintMessage = $"{Mark}: 💔 Нет данных для выбранной конфигурации";
                HintColor = System.Drawing.Color.Red; // Ошибка (нет данных)
                return;
            }

            var sb = new StringBuilder();
            bool hasError = false;
            bool hasWarning = false;

            // --- Проверка сечения ---
            var suitableSection = sections.FirstOrDefault(s => s.Current >= Current);
            var smallerSection = sections.LastOrDefault(s => s.Current < Current && s.Section < Section);

            if (suitableSection.Section == 0)
            {
                sb.AppendLine($"{Mark}: ⚠️ Ток {Current:F2}А превышает допустимый для всех сечений!");
                hasError = true;
            }
            else if (Section < suitableSection.Section)
            {
                sb.AppendLine($"{Mark}: ❌ Ошибка! Сечение {Section}мм² меньше допустимого ({suitableSection.Section}мм²)");
                hasError = true;
            }
            else if (Section > suitableSection.Section && smallerSection.Section > 0)
            {
                sb.AppendLine($"{Mark}: ⚠️ Можно выбрать меньшее сечение: {smallerSection.Section}мм²");
                hasWarning = true;
            }
            else if (Section != suitableSection.Section)
            {
                sb.AppendLine($"{Mark}: 💡 Рекомендуемое сечение: {suitableSection.Section}мм²");
            }

            // --- Проверка автомата ---
            var suitableBreaker = _nominalCurrents.FirstOrDefault(n => n >= Current);
            var smallerBreaker = _nominalCurrents.LastOrDefault(n => n < Current && n < NominalCurrentBreaker);

            if (suitableBreaker == 0)
            {
                sb.AppendLine($"{Mark}: ⚠️ Ток {Current:F2}А слишком велик для стандартных автоматов!");
                hasError = true;
            }
            else if (NominalCurrentBreaker < suitableBreaker)
            {
                sb.AppendLine($"{Mark}: ❌ Ошибка! Номинал автомата ({NominalCurrentBreaker}А) меньше требуемого ({suitableBreaker}А)");
                hasError = true;
            }
            else if (NominalCurrentBreaker > suitableBreaker && smallerBreaker > 0)
            {
                sb.AppendLine($"{Mark}: ⚠️ Можно выбрать меньший номинал: {smallerBreaker}А");
                hasWarning = true;
            }
            else if (NominalCurrentBreaker != suitableBreaker)
            {
                sb.AppendLine($"{Mark}: 💡 Рекомендуемый номинал автомата: {suitableBreaker}А");
            }

            // --- Определение цвета ---
            if (hasError)
            {
                HintColor = System.Drawing.Color.Red; // Ошибки (красный)
            }
            else if (hasWarning)
            {
                HintColor = System.Drawing.Color.Orange; // Предупреждения (оранжевый)
            }
            else if (sb.Length == 0)
            {
                HintMessage = $"{Mark}: ✅ Все параметры оптимальны!";
                HintColor = System.Drawing.Color.Green; // Все хорошо (зеленый)
            }
            else
            {
                HintColor = System.Drawing.Color.Blue; // Рекомендации (синий)
            }

            HintMessage = sb.ToString().Trim();
        }
    }
}
