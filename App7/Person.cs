using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace App7
{
    public class Person : INotifyPropertyChanged
    {
        private int id;
        private string firstName = string.Empty;
        private string lastName = string.Empty;
        private int age;
        private string email = string.Empty;

        public int Id
        {
            get => id;
            set { id = value; OnPropertyChanged(); }
        }
        public string FirstName
        {
            get => firstName;
            set { firstName = value; OnPropertyChanged(); }
        }
        public string LastName
        {
            get => lastName;
            set { lastName = value; OnPropertyChanged(); }
        }
        public int Age
        {
            get => age;
            set { age = value; OnPropertyChanged(); }
        }
        public string Email
        {
            get => email;
            set { email = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
