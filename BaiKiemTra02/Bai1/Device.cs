using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Bai1
{
    public class Device : INotifyPropertyChanged
    {
        private string deviceId;
        private string deviceName;
        private string category;
        private decimal price;
        private int quantity;

        public string DeviceId
        {
            get => deviceId;
            set { deviceId = value; OnPropertyChanged(); }
        }

        public string DeviceName
        {
            get => deviceName;
            set { deviceName = value; OnPropertyChanged(); }
        }

        public string Category
        {
            get => category;
            set { category = value; OnPropertyChanged(); }
        }

        public decimal Price
        {
            get => price;
            set { price = value; OnPropertyChanged(); }
        }

        public int Quantity
        {
            get => quantity;
            set { quantity = value; OnPropertyChanged(); }
        }

        public Device(string id, string name, string category,
                      decimal price, int quantity)
        {
            DeviceId = id;
            DeviceName = name;
            Category = category;
            Price = price;
            Quantity = quantity;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(
                this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
