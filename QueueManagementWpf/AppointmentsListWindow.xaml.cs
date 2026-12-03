using System.Windows;

namespace QueueManagementWpf;

public partial class AppointmentsListWindow : Window
{
    public AppointmentsListWindow()
    {
        InitializeComponent();
        AppointmentsGrid.ItemsSource = AppointmentStore.Items;
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        new AddAppointmentWindow().Show();
    }
}