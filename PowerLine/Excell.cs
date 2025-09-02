using Microsoft.Extensions.FileProviders;
using OfficeOpenXml;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using System;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static Model.PowerLine;

namespace Model
{
    public static class Excell
    {

        private static readonly string _filePath = "data.xlsx";
        private static readonly FileInfo _fileInfo = new FileInfo(_filePath);

        public static Dictionary
            <(PowerLine.CabelCoreMat, PowerLine.Phase, PowerLine.LayingEnvironment),List<(double Section, double Current)>
            > CableData { get; private set; }
        public static Dictionary<CabelCoreMat, Dictionary<double, double>> ResistivityData { get; private set; }
        public static Dictionary<double, double> TransformerData { get; private set; }

        static Excell()
        {
            CableData = new Dictionary<(PowerLine.CabelCoreMat, PowerLine.Phase, PowerLine.LayingEnvironment), List<(double, double)>>();
            LoadData();
        }

        public static void LoadData()
        {
            try
            {
                using (var package = new ExcelPackage(_fileInfo))
                {
                    var workbook = package.Workbook;
                    Console.WriteLine($"Загружен файл: {_fileInfo.Name}");

                    // Проверяем существование таблиц
                    var worksheet = workbook.Worksheets[0];
                    Console.WriteLine("Таблицы на листе:");
                    foreach (var table in worksheet.Tables)
                    {
                        Console.WriteLine($"- {table.Name}: {table.Address}");
                    }

                    // Загружаем данные для меди
                    LoadCurrentTable(workbook, "CopperTable", PowerLine.CabelCoreMat.Copper);

                    // Загружаем данные для алюминия
                    LoadCurrentTable(workbook, "AluminumTable", PowerLine.CabelCoreMat.Aluminium);

                    LoadResistivityTable(workbook, "ResistivityTable");
                    LoadTransformerTable(workbook, "TransformerTable");

                    // Проверка результатов
                    Console.WriteLine("=== РЕЗУЛЬТАТЫ ЗАГРУЗКИ ===");
                    Console.WriteLine($"Трансформаторов: {TransformerData.Count}");
                    foreach (var transformer in TransformerData)
                    {
                        Console.WriteLine($"  {transformer.Key} кВА -> {transformer.Value} Ом");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private static void LoadTransformerTable(ExcelWorkbook workbook, string tableName)
        {
            TransformerData = new Dictionary<double, double>();

            var worksheet = workbook.Worksheets[0];
            var table = worksheet.Tables[tableName];

            if (table == null)
            {
                Console.WriteLine($"Таблица {tableName} не найдена.");
                return;
            }

            Console.WriteLine($"Найдена таблица {tableName} в диапазоне: {table.Address}");

            int startRow = table.Address.Start.Row + 1; // Пропускаем заголовок
            int endRow = table.Address.End.Row;
            int powerColumn = table.Address.Start.Column;     // Столбец с мощностью
            int resistanceColumn = powerColumn + 1;           // Столбец с сопротивлением

            Console.WriteLine($"Столбцы: мощность - {powerColumn}, сопротивление - {resistanceColumn}");

            for (int row = startRow; row <= endRow; row++)
            {
                double power = worksheet.Cells[row, powerColumn].GetValue<double>();
                double resistance = worksheet.Cells[row, resistanceColumn].GetValue<double>();

                // Проверяем, что данные валидны
                if (power > 0 && resistance > 0)
                {
                    TransformerData[power] = resistance;
                    Console.WriteLine($"Добавлен трансформатор: {power} кВА -> {resistance} Ом");
                }
                else if (power > 0)
                {
                    Console.WriteLine($"Пропущена строка {row}: мощность {power}, но сопротивление {resistance}");
                }
            }

            Console.WriteLine($"Итого загружено трансформаторов: {TransformerData.Count}");
        }

        private static void LoadResistivityTable(ExcelWorkbook workbook, string tableName)
        {
            ResistivityData = new Dictionary<CabelCoreMat, Dictionary<double, double>>
    {
        { CabelCoreMat.Copper, new Dictionary<double, double>() },
        { CabelCoreMat.Aluminium, new Dictionary<double, double>() }
    };

            var worksheet = workbook.Worksheets[0];
            var table = worksheet.Tables[tableName];

            if (table == null)
            {
                Console.WriteLine($"Таблица {tableName} не найдена.");
                return;
            }

            Console.WriteLine($"Найдена таблица {tableName} в диапазоне: {table.Address}");

            int startRow = table.Address.Start.Row + 1;
            int endRow = table.Address.End.Row;
            int sectionColumn = table.Address.Start.Column;      // Столбец с сечением
            int cuResistivityColumn = sectionColumn + 1;         // Столбец с сопротивлением меди
            int alResistivityColumn = sectionColumn + 2;         // Столбец с сопротивлением алюминия

            Console.WriteLine($"Столбцы: сечение - {sectionColumn}, медь - {cuResistivityColumn}, алюминий - {alResistivityColumn}");

            for (int row = startRow; row <= endRow; row++)
            {
                double section = worksheet.Cells[row, sectionColumn].GetValue<double>();
                double cuResistivity = worksheet.Cells[row, cuResistivityColumn].GetValue<double>();
                double alResistivity = worksheet.Cells[row, alResistivityColumn].GetValue<double>();

                if (section > 0)
                {
                    if (cuResistivity > 0)
                    {
                        ResistivityData[CabelCoreMat.Copper][section] = cuResistivity;
                        Console.WriteLine($"Медь: {section}мм² -> {cuResistivity} Ом/км");
                    }

                    if (alResistivity > 0)
                    {
                        ResistivityData[CabelCoreMat.Aluminium][section] = alResistivity;
                        Console.WriteLine($"Алюминий: {section}мм² -> {alResistivity} Ом/км");
                    }
                }
            }
        }

        private static void LoadCurrentTable(ExcelWorkbook workbook, string tableName, PowerLine.CabelCoreMat material)
        {
            var worksheet = workbook.Worksheets[0];
            var table = worksheet.Tables[tableName];

            if (table == null)
            {
                throw new InvalidOperationException($"Таблица {tableName} не найдена.");
            }

            int startRow = table.Address.Start.Row + 1; // Пропускаем заголовки
            int endRow = table.Address.End.Row;
            int startCal = table.Address.Start.Column;
            int endCol = table.Address.End.Column;
            
            string test = "";


            for (int row = startRow; row <= endRow; row++)
            {
                double section = worksheet.Cells[row, startCal].GetValue<double>(); // Сечение (столбец 1)
                double p1Air = worksheet.Cells[row, startCal + 1].GetValue<double>(); // P1_Air (столбец 2)
                double p1Earth = worksheet.Cells[row, startCal + 2].GetValue<double>(); // P1_Earth (столбец 3)
                double p3Air = worksheet.Cells[row, startCal + 3].GetValue<double>(); // P3_Air (столбец 4)
                double p3Earth = worksheet.Cells[row, startCal + 4].GetValue<double>(); // P3_Earth (столбец 5)

                // Добавляем данные для всех комбинаций
                AddToDictionary(material, PowerLine.Phase.P1, PowerLine.LayingEnvironment.Air, section, p1Air);
                AddToDictionary(material, PowerLine.Phase.P1, PowerLine.LayingEnvironment.Earth, section, p1Earth);
                AddToDictionary(material, PowerLine.Phase.P3, PowerLine.LayingEnvironment.Air, section, p3Air);
                AddToDictionary(material, PowerLine.Phase.P3, PowerLine.LayingEnvironment.Earth, section, p3Earth);
            }
        }

        private static void AddToDictionary(
            PowerLine.CabelCoreMat material,
            PowerLine.Phase phase,
            PowerLine.LayingEnvironment environment,
            double section,
            double current)
        {
            var key = (material, phase, environment);

            if (!CableData.ContainsKey(key))
            {
                CableData[key] = new List<(double, double)>();
            }

            CableData[key].Add((section, current));

            // Сортируем список по сечению
            CableData[key].Sort((x, y) => x.Section.CompareTo(y.Section));
        }

    }
}
