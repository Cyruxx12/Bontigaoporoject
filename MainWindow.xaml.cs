using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace Bontigaoporoject
{
    public partial class MainWindow : Window
    {
        // Collection for DataGrid
        private ObservableCollection<Customer> customers = new ObservableCollection<Customer>();

        // Track selected item
        private Customer selectedCustomer = null;

        public MainWindow()
        {
            InitializeComponent();
            dataGrid.ItemsSource = customers;
        }

        // SAVE BUTTON
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtFullname.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text) ||
                comboBoxProgram.SelectedItem == null)
            {
                MessageBox.Show("Please fill all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string status = GetSelectedStatus();

            if (string.IsNullOrEmpty(status))
            {
                MessageBox.Show("Please select status!", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // If editing existing
            if (selectedCustomer != null)
            {
                selectedCustomer.FullName = txtFullname.Text;
                selectedCustomer.Address = txtAddress.Text;
                selectedCustomer.Program = ((ComboBoxItem)comboBoxProgram.SelectedItem).Content.ToString();
                selectedCustomer.Status = status;

                dataGrid.Items.Refresh();
                MessageBox.Show("Updated successfully!");
            }
            else // Add new
            {
                customers.Add(new Customer
                {
                    FullName = txtFullname.Text,
                    Address = txtAddress.Text,
                    Program = ((ComboBoxItem)comboBoxProgram.SelectedItem).Content.ToString(),
                    Status = status
                });

                MessageBox.Show("Saved successfully!");
            }

            ClearForm();
        }

        // DELETE BUTTON
        private void btnDeleteData_Click(object sender, RoutedEventArgs e)
        {
            if (selectedCustomer != null)
            {
                customers.Remove(selectedCustomer);
                MessageBox.Show("Deleted successfully!");

                ClearForm();
            }
        }

        // DATAGRID SELECTION
        private void dataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is Customer customer)
            {
                selectedCustomer = customer;

                txtFullname.Text = customer.FullName;
                txtAddress.Text = customer.Address;

                // Set ComboBox
                foreach (ComboBoxItem item in comboBoxProgram.Items)
                {
                    if (item.Content.ToString() == customer.Program)
                    {
                        comboBoxProgram.SelectedItem = item;
                        break;
                    }
                }

                // Set RadioButton
                SetStatus(customer.Status);

                btnDeleteData.IsEnabled = true;
            }
        }

        // GET SELECTED STATUS
        private string GetSelectedStatus()
        {
            if (rbSingle.IsChecked == true) return "Single";
            if (rbMarried.IsChecked == true) return "Married";
            if (rbDivorced.IsChecked == true) return "Divorced";

            return null;
        }

        // SET STATUS (for editing)
        private void SetStatus(string status)
        {
            rbSingle.IsChecked = status == "Single";
            rbMarried.IsChecked = status == "Married";
            rbDivorced.IsChecked = status == "Divorced";
        }

        // CLEAR FORM
        private void ClearForm()
        {
            txtFullname.Clear();
            txtAddress.Clear();
            comboBoxProgram.SelectedIndex = -1;

            rbSingle.IsChecked = false;
            rbMarried.IsChecked = false;
            rbDivorced.IsChecked = false;

            dataGrid.SelectedItem = null;
            selectedCustomer = null;

            btnDeleteData.IsEnabled = false;
        }
    }

    // MODEL CLASS
    public class Customer
    {
        public string FullName { get; set; }
        public string Address { get; set; }
        public string Program { get; set; }
        public string Status { get; set; }
    }
}