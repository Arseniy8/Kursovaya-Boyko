using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;
using RepairApp.Models;

namespace RepairApp.Services
{
    public class WorkshopSaveData
    {
        public List<Client> Clients { get; set; }
        public List<Device> Devices { get; set; }
        public List<Master> Masters { get; set; }
        public List<RepairOrder> Orders { get; set; }

        public WorkshopSaveData()
        {
            Clients = new List<Client>();
            Devices = new List<Device>();
            Masters = new List<Master>();
            Orders = new List<RepairOrder>();
        }
    }

    public class JsonDataService
    {
        public WorkshopSaveData LoadData(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Путь к файлу не указан.");
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Файл не найден: " + filePath);
            }

            try
            {
                string json = File.ReadAllText(filePath);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new WorkshopSaveData();
                }

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                WorkshopSaveData data = serializer.Deserialize<WorkshopSaveData>(json);
                if (data == null)
                {
                    return new WorkshopSaveData();
                }

                if (data.Clients == null) data.Clients = new List<Client>();
                if (data.Devices == null) data.Devices = new List<Device>();
                if (data.Masters == null) data.Masters = new List<Master>();
                if (data.Orders == null) data.Orders = new List<RepairOrder>();

                // Восстанавливаем ссылки на клиентов и устройства из общих списков
                foreach (RepairOrder order in data.Orders)
                {
                    if (order.Client != null)
                    {
                        foreach (Client c in data.Clients)
                        {
                            if (c.Id == order.Client.Id)
                            {
                                order.Client = c;
                                break;
                            }
                        }
                    }

                    if (order.Device != null)
                    {
                        foreach (Device d in data.Devices)
                        {
                            if (d.Id == order.Device.Id)
                            {
                                order.Device = d;
                                break;
                            }
                        }
                    }
                }

                return data;
            }
            catch (Exception ex)
            {
                throw new Exception("Ошибка чтения или разбора JSON-файла: " + ex.Message);
            }
        }

        public void SaveData(string filePath, WorkshopSaveData data)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Не выбран файл для сохранения.");
            }

            if (data == null)
            {
                throw new ArgumentNullException("data", "Нет данных для сохранения.");
            }

            try
            {
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                string json = serializer.Serialize(data);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                throw new Exception("Ошибка сохранения файла: " + ex.Message);
            }
        }
    }
}