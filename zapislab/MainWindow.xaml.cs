using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace zapislab;

public partial class MainWindow : Window
{
    private readonly AppointmentService _appointmentService;
    private ClientAppointment? _selectedAppointment;

    public MainWindow()
    {
        InitializeComponent();

        _appointmentService = new AppointmentService(new JsonAppointmentRepository());
        cbStatus.ItemsSource = Enum.GetValues<AppointmentStatus>();
        cbStatus.SelectedItem = AppointmentStatus.Запланирована;
        dpAppointmentDate.SelectedDate = DateTime.Today;
        txtAppointmentTime.Text = "10:00";

        try
        {
            _appointmentService.LoadAppointments();
            RefreshTable();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось загрузить записи: {ex.Message}", "Ошибка загрузки",
                MessageBoxButton.OK, MessageBoxImage.Error);
            RefreshTable();
        }
    }

    private void RefreshTable()
    {
        List<ClientAppointment> appointments = _appointmentService.GetAllAppointments()
            .OrderBy(appointment => appointment.AppointmentAt)
            .ToList();

        string searchText = txtSearch.Text.Trim();
        if (searchText.Length > 0)
        {
            appointments = appointments.Where(appointment =>
                    appointment.ClientName.Contains(searchText, StringComparison.CurrentCultureIgnoreCase) ||
                    appointment.Phone.Contains(searchText, StringComparison.CurrentCultureIgnoreCase) ||
                    appointment.Procedure.Contains(searchText, StringComparison.CurrentCultureIgnoreCase))
                .ToList();
        }

        dgAppointments.ItemsSource = appointments;
        txtRecordCount.Text = $"Записей: {_appointmentService.GetAllAppointments().Count}";
    }

    private void ClearInputFields()
    {
        txtClientName.Clear();
        txtPhone.Clear();
        cbProcedure.Text = string.Empty;
        dpAppointmentDate.SelectedDate = DateTime.Today;
        txtAppointmentTime.Text = "10:00";
        txtPrice.Clear();
        cbStatus.SelectedItem = AppointmentStatus.Запланирована;
        txtNotes.Clear();
        _selectedAppointment = null;
        dgAppointments.SelectedItem = null;
    }

    private ClientAppointment ReadForm(Guid? id = null, DateTime? createdAt = null)
    {
        if (dpAppointmentDate.SelectedDate is not DateTime appointmentDate)
            throw new ArgumentException("Выберите дату записи.");

        if (!TimeSpan.TryParseExact(txtAppointmentTime.Text.Trim(), @"hh\:mm",
                CultureInfo.InvariantCulture, out TimeSpan appointmentTime))
            throw new ArgumentException("Введите время в формате чч:мм, например 14:30.");

        if (appointmentTime >= TimeSpan.FromDays(1))
            throw new ArgumentException("Укажите корректное время записи.");

        if (!decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number,
                CultureInfo.CurrentCulture, out decimal price))
            throw new ArgumentException("Введите стоимость числом.");

        ClientAppointment appointment = new(
            txtClientName.Text,
            txtPhone.Text,
            cbProcedure.Text,
            appointmentDate.Date.Add(appointmentTime),
            price)
        {
            Id = id ?? Guid.NewGuid(),
            CreatedAt = createdAt ?? DateTime.Now,
            Status = cbStatus.SelectedItem is AppointmentStatus status
                ? status
                : AppointmentStatus.Запланирована,
            Notes = txtNotes.Text
        };

        return appointment;
    }

    private void DgAppointments_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dgAppointments.SelectedItem is not ClientAppointment appointment)
            return;

        _selectedAppointment = appointment;
        txtClientName.Text = appointment.ClientName;
        txtPhone.Text = appointment.Phone;
        cbProcedure.Text = appointment.Procedure;
        dpAppointmentDate.SelectedDate = appointment.AppointmentAt.Date;
        txtAppointmentTime.Text = appointment.AppointmentAt.ToString("HH:mm", CultureInfo.InvariantCulture);
        txtPrice.Text = appointment.Price.ToString(CultureInfo.CurrentCulture);
        cbStatus.SelectedItem = appointment.Status;
        txtNotes.Text = appointment.Notes;
    }

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            _appointmentService.AddAppointment(ReadForm());
            _appointmentService.SaveAppointments();
            RefreshTable();
            ClearInputFields();
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Проверьте данные", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось сохранить запись: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnUpdate_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedAppointment == null)
        {
            MessageBox.Show("Выберите запись в таблице для изменения.", "Внимание",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            ClientAppointment updatedAppointment = ReadForm(
                _selectedAppointment.Id, _selectedAppointment.CreatedAt);
            _appointmentService.UpdateAppointment(updatedAppointment);
            _appointmentService.SaveAppointments();
            RefreshTable();
            ClearInputFields();
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Проверьте данные", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось обновить запись: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (dgAppointments.SelectedItem is not ClientAppointment appointment)
        {
            MessageBox.Show("Выберите запись для удаления.", "Внимание",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        MessageBoxResult result = MessageBox.Show(
            $"Удалить запись клиента «{appointment.ClientName}»?",
            "Подтверждение удаления",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            _appointmentService.DeleteAppointment(appointment.Id);
            _appointmentService.SaveAppointments();
            RefreshTable();
            ClearInputFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось удалить запись: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnClear_Click(object sender, RoutedEventArgs e)
    {
        ClearInputFields();
    }

    private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_appointmentService != null)
            RefreshTable();
    }
}
