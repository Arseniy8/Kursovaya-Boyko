using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using RepairApp.Models;
using RepairApp.Services;

namespace RepairApp
{
    public partial class MainWindow : Window
    {
        private List<Client> _clients = new List<Client>();
        private List<Device> _devices = new List<Device>();
        private List<Master> _masters = new List<Master>();
        private List<RepairOrder> _orders = new List<RepairOrder>();

        private JsonDataService _dataService = new JsonDataService();
        private string _currentFilePath;
        private bool _hasUnsavedChanges;

        private int _nextOrderId = 1;
        private int _nextClientId = 1;
        private int _nextDeviceId = 1;

        private RepairOrder _selectedOrder;
        private RepairWork _selectedWork;
        private SparePart _selectedPart;
        private AppUser _currentUser;

        public MainWindow(AppUser currentUser)
        {
            InitializeComponent();

            _currentUser = currentUser;
            if (_currentUser == null)
            {
                MessageBox.Show("Пользователь не выбран. Программа будет закрыта.");
                Close();
                return;
            }

            TxtUserInfo.Text = "Пользователь: " + _currentUser.Username + " (" + _currentUser.Role + ")";
            ApplyRolePermissions();

            LoadStatusComboBox();
            SeedSampleMasters();
            UpdateNextIds();
            RefreshOrdersView();
        }
        public MainWindow() : this(new AppUser("Мастер", UserRole.Мастер))
        {
        }
        private void LoadStatusComboBox()
        {
            CmbStatus.Items.Clear();
            foreach (OrderStatus st in Enum.GetValues(typeof(OrderStatus)))
            {
                ComboBoxItem item = new ComboBoxItem();
                item.Tag = st;
                item.Content = OrderStatusHelper.GetStatusText(st);
                CmbStatus.Items.Add(item);
            }
        }

        private void SeedSampleMasters()
        {
            _masters.Add(new Master(1, "Сидоров П.К.", "Холодильники"));
            _masters.Add(new Master(2, "Смирнов А.В.", "Стиральные машины"));
            _masters.Add(new Master(3, "Козлов Д.И.", "Мелкая бытовая техника"));

            CmbMaster.ItemsSource = null;
            CmbMaster.ItemsSource = _masters;
            if (_masters.Count > 0)
            {
                CmbMaster.SelectedIndex = 0;
            }
        }

        private void UpdateNextIds()
        {
            int maxOrder = 0;
            foreach (RepairOrder o in _orders)
            {
                if (o.Id > maxOrder) maxOrder = o.Id;
            }
            _nextOrderId = maxOrder + 1;

            int maxClient = 0;
            foreach (Client c in _clients)
            {
                if (c.Id > maxClient) maxClient = c.Id;
            }
            _nextClientId = maxClient + 1;

            int maxDevice = 0;
            foreach (Device d in _devices)
            {
                if (d.Id > maxDevice) maxDevice = d.Id;
            }
            _nextDeviceId = maxDevice + 1;
        }

        private void ApplyRolePermissions()
        {
            if (_currentUser == null)
            {
                return;
            }

            if (_currentUser.Role == UserRole.Мастер)
            {
                BtnCreateOrder.Visibility = Visibility.Collapsed;
                DiscountPanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                BtnCreateOrder.Visibility = Visibility.Visible;
                DiscountPanel.Visibility = Visibility.Visible;
            }
        }

        // Ищем существующего клиента по ФИО и телефону, чтобы не создавать дубликат каждый раз
        private Client FindOrCreateClient(string fullName, string phone)
        {
            string cleanName = (fullName ?? "").Trim();
            string cleanPhone = (phone ?? "").Trim();

            foreach (Client existing in _clients)
            {
                if (string.Equals(existing.FullName, cleanName, StringComparison.OrdinalIgnoreCase) &&
                    existing.Phone == cleanPhone)
                {
                    return existing;
                }
            }

            Client newClient = new Client(_nextClientId++, cleanName, cleanPhone);
            _clients.Add(newClient);
            return newClient;
        }

        private void BtnCreateOrder_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser == null || _currentUser.Role == UserRole.Мастер)
            {
                MessageBox.Show("У роли «Мастер» нет прав на создание заказа.");
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtClientName.Text))
            {
                MessageBox.Show("Введите ФИО клиента!");
                return;
            }

            Client client = FindOrCreateClient(TxtClientName.Text, TxtPhone.Text);

            Device device = new Device(
                _nextDeviceId++,
                TxtDeviceType.Text.Trim(),
                TxtDeviceBrand.Text.Trim(),
                TxtDeviceModel.Text.Trim(),
                TxtSerialNumber.Text.Trim()
            );
            _devices.Add(device);

            Master selectedMaster = CmbMaster.SelectedItem as Master;
            int masterId = selectedMaster != null ? selectedMaster.Id : 0;

            RepairOrder order = new RepairOrder();
            order.Id = _nextOrderId++;
            order.Client = client;
            order.Device = device;
            order.MasterId = masterId;
            order.DeviceType = device.Type;
            order.DeviceModel = device.Model;
            order.FaultDescription = TxtFault.Text.Trim();
            order.CreatedDate = DateTime.Now;
            order.Status = OrderStatus.New;

            _orders.Add(order);
            _hasUnsavedChanges = true;
            RefreshOrdersView();
            MessageBox.Show("Заказ №" + order.Id + " создан!");
        }

        // Поиск через foreach и if (по ФИО клиента, телефону и номеру заказа) + сортировка
        private void RefreshOrdersView()
        {
            string query = TxtSearch != null ? TxtSearch.Text.Trim().ToLower() : "";
            List<RepairOrder> filtered = new List<RepairOrder>();

            foreach (RepairOrder order in _orders)
            {
                bool match = false;

                if (string.IsNullOrEmpty(query))
                {
                    match = true;
                }
                else
                {
                    string orderIdStr = order.Id.ToString().ToLower();
                    string clientName = (order.Client != null && order.Client.FullName != null)
                        ? order.Client.FullName.ToLower() : "";
                    string clientPhone = (order.Client != null && order.Client.Phone != null)
                        ? order.Client.Phone.ToLower() : "";

                    if (orderIdStr.Contains(query) || clientName.Contains(query) || clientPhone.Contains(query))
                    {
                        match = true;
                    }
                }

                if (match)
                {
                    filtered.Add(order);
                }
            }

            int sortIndex = CmbSort != null ? CmbSort.SelectedIndex : 0;
            for (int i = 0; i < filtered.Count - 1; i++)
            {
                for (int j = 0; j < filtered.Count - 1 - i; j++)
                {
                    bool swap = false;
                    if (sortIndex == 0)
                    {
                        if (filtered[j].CreatedDate < filtered[j + 1].CreatedDate) swap = true;
                    }
                    else if (sortIndex == 1)
                    {
                        if (filtered[j].CreatedDate > filtered[j + 1].CreatedDate) swap = true;
                    }
                    else if (sortIndex == 2)
                    {
                        if (filtered[j].TotalCost > filtered[j + 1].TotalCost) swap = true;
                    }
                    else if (sortIndex == 3)
                    {
                        if (filtered[j].TotalCost < filtered[j + 1].TotalCost) swap = true;
                    }

                    if (swap)
                    {
                        RepairOrder temp = filtered[j];
                        filtered[j] = filtered[j + 1];
                        filtered[j + 1] = temp;
                    }
                }
            }

            DgOrders.ItemsSource = null;
            DgOrders.ItemsSource = filtered;
            if (_selectedOrder != null && filtered.Contains(_selectedOrder))
            {
                DgOrders.SelectedItem = _selectedOrder;
            }
            UpdateTotalInfo();
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            RefreshOrdersView();
        }

        private void CmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                RefreshOrdersView();
            }
        }

        private void DgOrders_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedOrder = DgOrders.SelectedItem as RepairOrder;

            if (_selectedOrder != null)
            {
                DgWorks.ItemsSource = null;
                DgWorks.ItemsSource = _selectedOrder.Works;

                DgParts.ItemsSource = null;
                DgParts.ItemsSource = _selectedOrder.SpareParts;

                TxtDiscount.Text = _selectedOrder.DiscountPercent.ToString(CultureInfo.InvariantCulture);

                CmbStatus.SelectionChanged -= CmbStatus_SelectionChanged;
                foreach (object obj in CmbStatus.Items)
                {
                    ComboBoxItem item = obj as ComboBoxItem;
                    if (item != null && item.Tag is OrderStatus && (OrderStatus)item.Tag == _selectedOrder.Status)
                    {
                        CmbStatus.SelectedItem = item;
                        break;
                    }
                }
                CmbStatus.SelectionChanged += CmbStatus_SelectionChanged;

                UpdateTotalInfo();
            }
            else
            {
                DgWorks.ItemsSource = null;
                DgParts.ItemsSource = null;
                TxtTotalInfo.Text = "";
            }
        }

        private void CmbStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_selectedOrder == null)
            {
                return;
            }

            ComboBoxItem item = CmbStatus.SelectedItem as ComboBoxItem;
            if (item != null && item.Tag is OrderStatus)
            {
                _selectedOrder.Status = (OrderStatus)item.Tag;
                _hasUnsavedChanges = true;
                RefreshOrdersView();
            }
        }

        private void BtnAddWork_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedOrder == null)
            {
                MessageBox.Show("Выберите заказ!");
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtWorkName.Text))
            {
                MessageBox.Show("Введите название работы!");
                return;
            }

            decimal cost;
            if (!decimal.TryParse(TxtWorkCost.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out cost) || cost < 0)
            {
                MessageBox.Show("Стоимость работы должна быть числом не меньше 0!");
                return;
            }

            int qty;
            if (!int.TryParse(TxtWorkQty.Text, out qty) || qty <= 0)
            {
                MessageBox.Show("Количество работы должно быть целым числом больше 0!");
                return;
            }

            try
            {
                RepairWork work = new RepairWork(TxtWorkName.Text.Trim(), cost, qty);
                _selectedOrder.AddWork(work);
                _hasUnsavedChanges = true;
                RefreshWorksAndParts();
                TxtWorkName.Clear();
                TxtWorkCost.Clear();
                TxtWorkQty.Text = "1";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка проверки");
            }
        }

        private void BtnAddPart_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedOrder == null)
            {
                MessageBox.Show("Выберите заказ!");
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtPartName.Text))
            {
                MessageBox.Show("Введите название запчасти!");
                return;
            }

            decimal cost;
            if (!decimal.TryParse(TxtPartCost.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out cost) || cost < 0)
            {
                MessageBox.Show("Стоимость запчасти должна быть числом не меньше 0!");
                return;
            }

            int qty;
            if (!int.TryParse(TxtPartQty.Text, out qty) || qty <= 0)
            {
                MessageBox.Show("Количество запчасти должно быть целым числом больше 0!");
                return;
            }

            try
            {
                SparePart part = new SparePart(TxtPartName.Text.Trim(), cost, qty);
                _selectedOrder.AddSparePart(part);
                _hasUnsavedChanges = true;
                RefreshWorksAndParts();
                TxtPartName.Clear();
                TxtPartCost.Clear();
                TxtPartQty.Text = "1";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка проверки");
            }
        }

        private void BtnRemoveWork_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedWork != null && _selectedOrder != null)
            {
                MessageBoxResult res = MessageBox.Show("Удалить выбранную работу?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (res == MessageBoxResult.Yes)
                {
                    _selectedOrder.Works.Remove(_selectedWork);
                    _hasUnsavedChanges = true;
                    RefreshWorksAndParts();
                }
            }
            else
            {
                MessageBox.Show("Выберите работу в таблице для удаления!");
            }
        }

        private void BtnRemovePart_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPart != null && _selectedOrder != null)
            {
                MessageBoxResult res = MessageBox.Show("Удалить выбранную запчасть?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (res == MessageBoxResult.Yes)
                {
                    _selectedOrder.SpareParts.Remove(_selectedPart);
                    _hasUnsavedChanges = true;
                    RefreshWorksAndParts();
                }
            }
            else
            {
                MessageBox.Show("Выберите запчасть в таблице для удаления!");
            }
        }

        private void DgWorks_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedWork = DgWorks.SelectedItem as RepairWork;
        }

        private void DgParts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedPart = DgParts.SelectedItem as SparePart;
        }

        private void BtnApplyDiscount_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser == null || _currentUser.Role == UserRole.Мастер)
            {
                MessageBox.Show("У роли «Мастер» нет прав на изменение скидки.");
                return;
            }

            if (_selectedOrder == null)
            {
                MessageBox.Show("Выберите заказ!");
                return;
            }

            decimal discount;
            if (!decimal.TryParse(TxtDiscount.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out discount))
            {
                MessageBox.Show("Введите корректное число для скидки!");
                return;
            }

            try
            {
                _selectedOrder.DiscountPercent = discount;
                _hasUnsavedChanges = true;
                RefreshOrdersView();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка проверки");
            }
        }

        private void RefreshWorksAndParts()
        {
            if (_selectedOrder == null)
            {
                return;
            }

            DgWorks.ItemsSource = null;
            DgWorks.ItemsSource = _selectedOrder.Works;

            DgParts.ItemsSource = null;
            DgParts.ItemsSource = _selectedOrder.SpareParts;

            RefreshOrdersView();
        }

        private void UpdateTotalInfo()
        {
            if (_selectedOrder != null)
            {
                string discountText = _selectedOrder.DiscountPercent > 0
                    ? " (Скидка " + _selectedOrder.DiscountPercent.ToString("0.##", CultureInfo.InvariantCulture) + "%)"
                    : "";
                string totalStr = _selectedOrder.TotalCost.ToString("0.00", CultureInfo.InvariantCulture) + " руб.";
                TxtTotalInfo.Text = "Итого: " + totalStr + discountText;
            }
        }

        // Работа с файлами: создать, открыть, сохранить, удалить
        private void BtnNewFile_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "JSON файлы (*.json)|*.json|Все файлы (*.*)|*.*";
            dialog.FileName = "orders.json";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _currentFilePath = dialog.FileName;
                    _clients.Clear();
                    _devices.Clear();
                    _orders.Clear();
                    _selectedOrder = null;
                    UpdateNextIds();

                    WorkshopSaveData emptyData = new WorkshopSaveData();
                    foreach (Master m in _masters)
                    {
                        emptyData.Masters.Add(m);
                    }
                    _dataService.SaveData(_currentFilePath, emptyData);

                    TxtCurrentFile.Text = "Файл: " + Path.GetFileName(_currentFilePath);
                    _hasUnsavedChanges = false;
                    RefreshOrdersView();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка создания файла");
                }
            }
        }

        private void BtnOpenFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "JSON файлы (*.json)|*.json|Все файлы (*.*)|*.*";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    WorkshopSaveData loaded = _dataService.LoadData(dialog.FileName);
                    _currentFilePath = dialog.FileName;
                    _clients = loaded.Clients;
                    _devices = loaded.Devices;
                    if (loaded.Masters != null && loaded.Masters.Count > 0)
                    {
                        _masters = loaded.Masters;
                        CmbMaster.ItemsSource = null;
                        CmbMaster.ItemsSource = _masters;
                    }
                    _orders = loaded.Orders;
                    _selectedOrder = null;
                    UpdateNextIds();

                    TxtCurrentFile.Text = "Файл: " + Path.GetFileName(_currentFilePath);
                    _hasUnsavedChanges = false;
                    RefreshOrdersView();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка открытия файла");
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_currentFilePath))
            {
                SaveFileDialog dialog = new SaveFileDialog();
                dialog.Filter = "JSON файлы (*.json)|*.json|Все файлы (*.*)|*.*";
                dialog.FileName = "orders.json";

                if (dialog.ShowDialog() != true)
                {
                    return;
                }
                _currentFilePath = dialog.FileName;
            }

            try
            {
                WorkshopSaveData saveData = new WorkshopSaveData();
                saveData.Clients = _clients;
                saveData.Devices = _devices;
                saveData.Masters = _masters;
                saveData.Orders = _orders;

                _dataService.SaveData(_currentFilePath, saveData);
                TxtCurrentFile.Text = "Файл: " + Path.GetFileName(_currentFilePath);
                _hasUnsavedChanges = false;
                MessageBox.Show("Данные сохранены в файл: " + _currentFilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка сохранения");
            }
        }

        private void BtnDeleteFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "JSON файлы (*.json)|*.json|Все файлы (*.*)|*.*";
            if (!string.IsNullOrWhiteSpace(_currentFilePath) && File.Exists(_currentFilePath))
            {
                dialog.FileName = _currentFilePath;
            }

            if (dialog.ShowDialog() == true)
            {
                MessageBoxResult confirm = MessageBox.Show(
                    "Удалить файл «" + Path.GetFileName(dialog.FileName) + "»?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (confirm == MessageBoxResult.Yes)
                {
                    try
                    {
                        File.Delete(dialog.FileName);
                        if (_currentFilePath == dialog.FileName)
                        {
                            _currentFilePath = null;
                            TxtCurrentFile.Text = "Файл: не выбран";
                        }
                        MessageBox.Show("Файл удалён.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении файла: " + ex.Message);
                    }
                }
            }
        }

        // Квитанция в TXT с полиморфизмом ServiceItem.GetReceiptLine()
        private void BtnSaveReceipt_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedOrder == null)
            {
                MessageBox.Show("Выберите заказ для сохранения квитанции!");
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            dialog.FileName = "Квитанция_заказ_" + _selectedOrder.Id + ".txt";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("КВИТАНЦИЯ ПО ЗАКАЗУ №" + _selectedOrder.Id);
                    sb.AppendLine("Дата: " + _selectedOrder.CreatedDate.ToString("dd.MM.yyyy HH:mm"));
                    sb.AppendLine("Статус: " + OrderStatusHelper.GetStatusText(_selectedOrder.Status));

                    if (_selectedOrder.Client != null)
                    {
                        sb.AppendLine("Клиент: " + _selectedOrder.Client.FullName + ", тел.: " + _selectedOrder.Client.Phone);
                    }

                    if (_selectedOrder.Device != null)
                    {
                        sb.AppendLine("Устройство: " + _selectedOrder.Device.ToString());
                    }
                    else
                    {
                        sb.AppendLine("Устройство: " + _selectedOrder.DeviceType + " " + _selectedOrder.DeviceModel);
                    }

                    sb.AppendLine("Неисправность: " + _selectedOrder.FaultDescription);
                    sb.AppendLine("----------------------------------------");

                    List<ServiceItem> items = _selectedOrder.GetAllServiceItems();
                    foreach (ServiceItem item in items)
                    {
                        sb.AppendLine(item.GetReceiptLine());
                    }

                    sb.AppendLine("----------------------------------------");
                    sb.AppendLine("Скидка: " + _selectedOrder.DiscountPercent.ToString("0.##", CultureInfo.InvariantCulture) + "%");
                    sb.AppendLine("Итого: " + _selectedOrder.TotalCost.ToString("0.00", CultureInfo.InvariantCulture) + " руб.");

                    File.WriteAllText(dialog.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Квитанция сохранена в TXT.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении квитанции: " + ex.Message);
                }
            }
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            if (_hasUnsavedChanges)
            {
                MessageBoxResult result = MessageBox.Show(
                    "Вы уверены, что хотите выйти без сохранения?",
                    "Предупреждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.No)
                {
                    e.Cancel = true;
                }
            }
        }
    }
}