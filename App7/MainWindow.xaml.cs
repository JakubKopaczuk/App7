using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace App7
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Person> contacts;
        private int nextId = 1;

        public MainWindow()
        {
            InitializeComponent();
            contacts = new ObservableCollection<Person>();
            dgContacts.ItemsSource = contacts;

            // Load some sample data
            AddContact("John", "Doe", 20, "john@example.com");
            AddContact("Jane", "Smith", 17, "jane@example.com");
            AddContact("Bob", "Johnson", 35, "bob@test.com");
        }

        private void AddContact(string firstName, string lastName, int age, string email)
        {
            contacts.Add(new Person 
            { 
                Id = nextId++, 
                FirstName = firstName, 
                LastName = lastName, 
                Age = age, 
                Email = email 
            });
        }

        // --- CRUD Operations ---

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtAge.Text, out int age))
            {
                AddContact(txtFirstName.Text, txtLastName.Text, age, txtEmail.Text);
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric age.");
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgContacts.SelectedItem is Person selectedPerson)
            {
                if (int.TryParse(txtAge.Text, out int age))
                {
                    selectedPerson.FirstName = txtFirstName.Text;
                    selectedPerson.LastName = txtLastName.Text;
                    selectedPerson.Age = age;
                    selectedPerson.Email = txtEmail.Text;

                    // The DataGrid will update automatically since Person implements INotifyPropertyChanged.
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Please enter a valid numeric age.");
                }
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgContacts.SelectedItem is Person selectedPerson)
            {
                contacts.Remove(selectedPerson);
                ClearInputs();
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearInputs();
        }

        private void DgContacts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgContacts.SelectedItem is Person selectedPerson)
            {
                txtFirstName.Text = selectedPerson.FirstName;
                txtLastName.Text = selectedPerson.LastName;
                txtAge.Text = selectedPerson.Age.ToString();
                txtEmail.Text = selectedPerson.Email;
            }
        }

        private void ClearInputs()
        {
            dgContacts.SelectedItem = null;
            txtFirstName.Clear();
            txtLastName.Clear();
            txtAge.Clear();
            txtEmail.Clear();
        }

        // --- LINQ Operations ---

        private void BtnFilter_Click(object sender, RoutedEventArgs e)
        {
            // Filtering: Where
            var filtered = contacts.Where(p => p.Age > 18).ToList();
            dgContacts.ItemsSource = filtered;
        }

        private void BtnSort_Click(object sender, RoutedEventArgs e)
        {
            // Sorting: OrderBy
            var sorted = contacts.OrderBy(p => p.LastName).ToList();
            dgContacts.ItemsSource = sorted;
        }

        private void BtnProject_Click(object sender, RoutedEventArgs e)
        {
            // Projection (Transformation): Select
            // We select an anonymous type with only FirstName and LastName, which DataGrid can auto-generate columns for.
            var projected = contacts.Select(p => new { p.FirstName, p.LastName }).ToList();
            dgContacts.ItemsSource = projected;
        }

        private void BtnCheck_Click(object sender, RoutedEventArgs e)
        {
            // Quantifier / Checking: Any
            bool hasMinors = contacts.Any(p => p.Age < 18);
            MessageBox.Show($"Are there any contacts under 18? {(hasMinors ? "Yes" : "No")}");
        }

        private void BtnAvg_Click(object sender, RoutedEventArgs e)
        {
            // Aggregation: Average
            if (contacts.Any())
            {
                double avgAge = contacts.Average(p => p.Age);
                MessageBox.Show($"Average Age: {avgAge:F1}");
            }
            else
            {
                MessageBox.Show("No contacts available to calculate average.");
            }
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            // Reset to original collection
            dgContacts.ItemsSource = contacts;
        }
    }
}