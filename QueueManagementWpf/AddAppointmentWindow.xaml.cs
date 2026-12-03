using System.Windows;
using System.Windows.Controls;

namespace QueueManagementWpf;

public partial class AddAppointmentWindow : Window
{
    public AddAppointmentWindow()
    {
        InitializeComponent();
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        string name = CustomerNameBox.Text.Trim();
        string? service = (ServiceBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
        DateTime? date = DateBox.SelectedDate;

        if (name == "" || service is null || date is null)
        {
            MessageBox.Show("יש למלא שם, שירות ותאריך");
            return;
        }

        AppointmentStore.Items.Add(new AppointmentItem
        {
            CustomerName = name,
            ServiceName = service,
            Date = date.Value,
            Notes = string.IsNullOrWhiteSpace(NotesBox.Text) ? null : NotesBox.Text
        });

        MessageBox.Show("התור נשמר");
        CustomerNameBox.Clear();
        NotesBox.Clear();
    }

    private void ShowListButton_Click(object sender, RoutedEventArgs e)
    {
        new AppointmentsListWindow().Show();
    }
}