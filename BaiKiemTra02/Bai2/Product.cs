using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.IO;

namespace Bai2
{
    public class Product : INotifyPropertyChanged
    {
        private string productId;
        private string productName;
        private string category;
        private decimal price;
        private int quantity;
        private string imagePath;

        public string ProductId
        {
            get => productId;
            set
            {
                productId = value;
                OnPropertyChanged();
            }
        }

        public string ProductName
        {
            get => productName;
            set
            {
                productName = value;
                OnPropertyChanged();
            }
        }

        public string Category
        {
            get => category;
            set
            {
                category = value;
                OnPropertyChanged();
            }
        }

        public decimal Price
        {
            get => price;
            set
            {
                price = value;
                OnPropertyChanged();
            }
        }

        public int Quantity
        {
            get => quantity;
            set
            {
                quantity = value;
                OnPropertyChanged();
            }
        }

        public string ImagePath
        {
            get => imagePath;
            set
            {
                imagePath = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ImageFileName));
            }
        }

        public string ImageFileName
        {
            get
            {
                if (string.IsNullOrWhiteSpace(ImagePath))
                    return "";

                return Path.GetFileName(ImagePath);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName)
            );
        }
    }
}
