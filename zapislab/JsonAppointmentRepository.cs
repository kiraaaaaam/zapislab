using System.IO;
using System.Text.Json;

namespace zapislab;

public class JsonAppointmentRepository : IAppointmentRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    public JsonAppointmentRepository(string filePath = "appointments.json")
    {
        _filePath = filePath;
    }

    public void Save(List<ClientAppointment> appointments)
    {
        string json = JsonSerializer.Serialize(appointments, _jsonOptions);
        File.WriteAllText(_filePath, json);
    }

    public List<ClientAppointment> Load()
    {
        if (!File.Exists(_filePath))
            return new List<ClientAppointment>();

        string json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json))
            return new List<ClientAppointment>();

        return JsonSerializer.Deserialize<List<ClientAppointment>>(json, _jsonOptions)
               ?? new List<ClientAppointment>();
    }
}
