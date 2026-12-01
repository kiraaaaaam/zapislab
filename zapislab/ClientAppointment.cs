namespace zapislab;

public enum AppointmentStatus
{
    Запланирована,
    Подтверждена,
    Завершена,
    Отменена
}

public class ClientAppointment
{
    private string _clientName = string.Empty;
    private string _phone = string.Empty;
    private string _procedure = string.Empty;
    private decimal _price;
    private string _notes = string.Empty;

    public Guid Id { get; set; } = Guid.NewGuid();

    public string ClientName
    {
        get => _clientName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Укажите имя клиента.");
            _clientName = value.Trim();
        }
    }

    public string Phone
    {
        get => _phone;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Укажите телефон клиента.");

            string phone = value.Trim();
            if (phone.Count(char.IsDigit) < 5 ||
                phone.Any(character => !char.IsDigit(character) && character is not '+' and not '-' and not '(' and not ')' and not ' '))
                throw new ArgumentException("Проверьте номер телефона.");

            _phone = phone;
        }
    }

    public string Procedure
    {
        get => _procedure;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Укажите процедуру.");
            _procedure = value.Trim();
        }
    }

    public DateTime AppointmentAt { get; set; } = DateTime.Today.AddHours(10);

    public decimal Price
    {
        get => _price;
        set
        {
            if (value < 0)
                throw new ArgumentException("Стоимость не может быть отрицательной.");
            _price = value;
        }
    }

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Запланирована;

    public string Notes
    {
        get => _notes;
        set => _notes = value ?? string.Empty;
    }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ClientAppointment() { }

    public ClientAppointment(string clientName, string phone, string procedure, DateTime appointmentAt, decimal price)
    {
        ClientName = clientName;
        Phone = phone;
        Procedure = procedure;
        AppointmentAt = appointmentAt;
        Price = price;
    }
}
