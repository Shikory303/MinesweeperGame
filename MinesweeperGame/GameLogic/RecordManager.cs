using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.IO;
using Newtonsoft.Json;

namespace MinesweeperGame.GameLogic
{
    internal class RecordManager
    {
        private const string FileName = "records.json";
        private List<Record> records;

        public RecordManager()
        {
            records = LoadRecords();
        }

        // Добавить новый рекорд
        public void AddRecord(Record record)
        {
            bool f = false;
            foreach (var item in records)
            {
                if (item.PlayerName == record.PlayerName && item.Level == record.Level)
                {
                    if (item.Time > record.Time)
                    {
                        item.Time = record.Time;
                    }
                    f = true;
                    break;
                }
            }
            if(!f)
                records.Add(record);
            SaveRecords();
        }

        // Получить список рекордов
        public List<Record> GetRecords()
        {
            return records;
        }

        // Загрузить рекорды из файла
        private List<Record> LoadRecords()
        {
            if (File.Exists(FileName))
            {
                var json = File.ReadAllText(FileName);
                return JsonConvert.DeserializeObject<List<Record>>(json) ?? new List<Record>();
            }
            return new List<Record>();
        }

        // Сохранить рекорды в файл
        private void SaveRecords()
        {
            var json = JsonConvert.SerializeObject(records);
            File.WriteAllText(FileName, json);
        }
    }
}
