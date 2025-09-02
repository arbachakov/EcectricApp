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
            using (var package = new ExcelPackage(_fileInfo))
            {
                var workbook = package.Workbook;

                // Загружаем данные для меди
                LoadCurrentTable(workbook, "CopperTable", PowerLine.CabelCoreMat.Copper);

                // Загружаем данные для алюминия
                LoadCurrentTable(workbook, "AluminumTable", PowerLine.CabelCoreMat.Aluminium);

                LoadResistivityTable(workbook, "ResistivityTable");

                LoadTransformerTable(workbook, "TransformerTable");
            }
        }

        private static void LoadTransformerTable(ExcelWorkbook workbook, string tableName)
        {
            TransformerData = new Dictionary<double, double>();

            var worksheet = workbook.Worksheets[0];
            var table = worksheet.Tables[tableName];

            if (table == null) return;

            int startRow = table.Address.Start.Row + 1;
            int endRow = table.Address.End.Row;

            for (int row = startRow; row <= endRow; row++)
            {
                double power = worksheet.Cells[row, 1].GetValue<double>();
                double resistance = worksheet.Cells[row, 2].GetValue<double>();

                TransformerData[power] = resistance;
            }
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
                // Добавим сообщение для отладки
                Console.WriteLine($"Таблица {tableName} не найдена в Excel файле");
                return;
            }

            int startRow = table.Address.Start.Row + 1;
            int endRow = table.Address.End.Row;
            int startCol = table.Address.Start.Column;

            for (int row = startRow; row <= endRow; row++)
            {
                double section = worksheet.Cells[row, startCol].GetValue<double>();
                double cuResistivity = worksheet.Cells[row, startCol + 1].GetValue<double>();
                double alResistivity = worksheet.Cells[row, startCol + 2].GetValue<double>();

                if (cuResistivity > 0) ResistivityData[CabelCoreMat.Copper][section] = cuResistivity;
                if (alResistivity > 0) ResistivityData[CabelCoreMat.Aluminium][section] = alResistivity;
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
