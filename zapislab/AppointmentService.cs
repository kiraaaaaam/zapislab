namespace zapislab;

public class AppointmentService
{
    private readonly IAppointmentRepository _repository;
    private List<ClientAppointment> _appointments = new();

    public AppointmentService(IAppointmentRepository repository)
    {
        _repository = repository;
    }

    public List<ClientAppointment> GetAllAppointments()
    {
        return new List<ClientAppointment>(_appointments);
    }

    public void LoadAppointments()
    {
        _appointments = _repository.Load();
    }

    public void SaveAppointments()
    {
        _repository.Save(_appointments);
    }

    public void AddAppointment(ClientAppointment appointment)
    {
        ArgumentNullException.ThrowIfNull(appointment);
        _appointments.Add(appointment);
    }

    public void UpdateAppointment(ClientAppointment updatedAppointment)
    {
        ArgumentNullException.ThrowIfNull(updatedAppointment);

        ClientAppointment? existingAppointment = _appointments
            .FirstOrDefault(appointment => appointment.Id == updatedAppointment.Id);
        if (existingAppointment == null)
            throw new InvalidOperationException("Запись не найдена.");

        int index = _appointments.IndexOf(existingAppointment);
        _appointments[index] = updatedAppointment;
    }

    public bool DeleteAppointment(Guid id)
    {
        ClientAppointment? appointment = _appointments.FirstOrDefault(item => item.Id == id);
        return appointment != null && _appointments.Remove(appointment);
    }
}
