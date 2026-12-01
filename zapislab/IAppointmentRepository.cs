namespace zapislab;

public interface IAppointmentRepository
{
    void Save(List<ClientAppointment> appointments);
    List<ClientAppointment> Load();
}
