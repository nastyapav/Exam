using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;  

namespace MyTracker
{
    public static class AppData
    {
        // имена
        private static string fileName = "spends.json";
        private static string logName = "app_log.txt";
        public static List<Spend> list = new List<Spend>();
        public static decimal limit = 0;
        //запуск программы
        public static void Start()
        {
            WriteLog("Приложение запущено");
            Load(); 
        }
        //закрытие программы
        public static void Stop()
        {
            Save(); 
            WriteLog("Приложение закрыто");
        }
        // добавить трату
        public static void Add(Spend s)
        {
            list.Add(s);
            WriteLog("Добавлено: " + s.Name + " на сумму " + s.Price);
            Save();
        }
        // изменить трату
        public static void Edit(int index, Spend oldSpend, Spend newSpend)
        {
            if (index >= 0 && index < list.Count)
            {
                list[index] = newSpend;
                WriteLog("Изменено: " + oldSpend.Name);
                Save();
            }
        }
        // удалить трату
        public static void Delete(int index)
        {
            if (index >= 0 && index < list.Count)
            {
                list.RemoveAt(index);
                WriteLog("Удалена трата");
                Save();
            }
        }
        // oчистить месяц
        public static void ClearMonth(DateTime date)
        {
            // цикл для удаления
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (list[i].Day.Year == date.Year && list[i].Day.Month == date.Month)
                {
                    list.RemoveAt(i);
                }
            }
            WriteLog("Очищен месяц: " + date.ToString("MM.yyyy"));
            Save();
        }
        //посчитать сумму за месяц
        public static decimal GetSum(DateTime date)
        {
            decimal sum = 0;
            foreach (Spend s in list)
            {
                if (s.Day.Year == date.Year && s.Day.Month == date.Month)
                {
                    sum = sum + s.Price;
                }
            }
            return sum;
        }
        //статистика по категориям 
        public static Dictionary<string, decimal> GetStats(DateTime date)
        {
            Dictionary<string, decimal> stats = new Dictionary<string, decimal>();

            foreach (Spend s in list)
            {
                // проверяю, тот ли это месяц
                if (s.Day.Year == date.Year && s.Day.Month == date.Month)
                {
                    //если категория уже есть в словаре, прибавляем к ней
                    if (stats.ContainsKey(s.Type))
                    {
                        stats[s.Type] = stats[s.Type] + s.Price;
                    }
                    else
                    {
                        //если категории нет, создаем новую
                        stats.Add(s.Type, s.Price);
                    }
                }
            }
            return stats;
        }
        //работа с файлами 
        private static void Save()
        {
            var data = new { list, limit };
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            // это все в файл
            File.WriteAllText(fileName, json);
        }
        private static void Load()
        {
            if (File.Exists(fileName))
            {
                try
                {
                    string json = File.ReadAllText(fileName);
                    var data = JsonSerializer.Deserialize<DataPack>(json);

                    if (data != null)
                    {
                        list = data.list;
                        limit = data.limit;
                    }
                    WriteLog("Данные загружены из файла");
                }
                catch (Exception ex)
                {
                    WriteLog("Ошибка чтения файла: " + ex.Message);
                }
            }
            else
            {
                WriteLog("Файл не найден. Начнем с чистого листа.");
            }
        }
        public static void WriteLog(string text)
        {
            string time = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            string line = "[" + time + "] " + text;

            //строку в конец файла
            File.AppendAllText(logName, line + Environment.NewLine);
        }
        //вспомогательный класс для чтения файла
        private class DataPack
        {
            public List<Spend> list { get; set; }
            public decimal limit { get; set; }
        }
    }
}