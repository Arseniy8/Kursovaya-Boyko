using System;
using System.Collections.Generic;

namespace RepairApp.Models
{
    public enum OrderStatus
    {
        New,
        OnDiagnostics,
        WaitApprove,
        InProgress,
        Ready,
        Completed,
        Cancelled
    }

    public static class OrderStatusHelper
    {
        public static string GetStatusText(OrderStatus status)
        {
            switch (status)
            {
                case OrderStatus.New:
                    return "Принят";
                case OrderStatus.OnDiagnostics:
                    return "На диагностике";
                case OrderStatus.WaitApprove:
                    return "Ожидает согласования";
                case OrderStatus.InProgress:
                    return "В ремонте";
                case OrderStatus.Ready:
                    return "Готов";
                case OrderStatus.Completed:
                    return "Завершен";
                case OrderStatus.Cancelled:
                    return "Отменен";
                default:
                    return "Неизвестно";
            }
        }
    }

    public class RepairOrder
    {
        private int _id;
        private Client _client;
        private Device _device;
        private int _masterId;
        private string _deviceType = string.Empty;
        private string _deviceModel = string.Empty;
        private string _faultDescription = string.Empty;
        private DateTime _createdDate = DateTime.Now;
        private OrderStatus _status = OrderStatus.New;
        private List<RepairWork> _works = new List<RepairWork>();
        private List<SparePart> _spareParts = new List<SparePart>();
        private decimal _discountPercent;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public Client Client
        {
            get { return _client; }
            set { _client = value; }
        }

        public Device Device
        {
            get { return _device; }
            set { _device = value; }
        }

        public int MasterId
        {
            get { return _masterId; }
            set { _masterId = value; }
        }

        public string DeviceType
        {
            get { return _deviceType; }
            set { _deviceType = value ?? string.Empty; }
        }

        public string DeviceModel
        {
            get { return _deviceModel; }
            set { _deviceModel = value ?? string.Empty; }
        }

        public string FaultDescription
        {
            get { return _faultDescription; }
            set { _faultDescription = value ?? string.Empty; }
        }

        public DateTime CreatedDate
        {
            get { return _createdDate; }
            set { _createdDate = value; }
        }

        public OrderStatus Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public string StatusText
        {
            get { return OrderStatusHelper.GetStatusText(_status); }
        }

        public List<RepairWork> Works
        {
            get { return _works; }
            set { _works = value ?? new List<RepairWork>(); }
        }

        public List<SparePart> SpareParts
        {
            get { return _spareParts; }
            set { _spareParts = value ?? new List<SparePart>(); }
        }

        public decimal DiscountPercent
        {
            get { return _discountPercent; }
            set
            {
                if (value < 0 || value > 100)
                {
                    throw new ArgumentException("Скидка должна быть от 0 до 100%.");
                }
                _discountPercent = value;
            }
        }

        public decimal TotalCost
        {
            get { return CalculateTotalCost(); }
        }

        public void AddWork(RepairWork work)
        {
            if (work == null)
            {
                throw new ArgumentNullException("work", "Работа не может быть null.");
            }
            _works.Add(work);
        }

        public void AddSparePart(SparePart part)
        {
            if (part == null)
            {
                throw new ArgumentNullException("part", "Запчасть не может быть null.");
            }
            _spareParts.Add(part);
        }

        public decimal CalculateTotalCost()
        {
            decimal total = 0;

            for (int i = 0; i < _works.Count; i++)
            {
                total += _works[i].GetItemTotal();
            }

            for (int i = 0; i < _spareParts.Count; i++)
            {
                total += _spareParts[i].GetItemTotal();
            }

            if (_discountPercent > 0)
            {
                total -= total * (_discountPercent / 100m);
            }

            return total;
        }

        public List<ServiceItem> GetAllServiceItems()
        {
            List<ServiceItem> items = new List<ServiceItem>();
            foreach (RepairWork w in _works)
            {
                items.Add(w);
            }
            foreach (SparePart p in _spareParts)
            {
                items.Add(p);
            }
            return items;
        }
    }
}