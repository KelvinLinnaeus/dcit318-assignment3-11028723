using System;
using System.Collections.Generic;
using System.Linq;

namespace HealthSystemQ2
{
  public class Repository<T>
  {
    private readonly List<T> items = new();
    public void Add(T item) => items.Add(item);
    public List<T> GetAll() => new(items);
    public T? GetById(Func<T, bool> predicate) => items.FirstOrDefault(predicate);
    public bool Remove(Func<T, bool> predicate)
    {
      var item = items.FirstOrDefault(predicate);
      if (item != null)
      {
        items.Remove(item);
        return true;
      }
      return false;
    }
  }

  public class Patient
  {
    public int Id { get; }
    public string Name { get; }
    public int Age { get; }
    public string Gender { get; }
    public Patient(int id, string name, int age, string gender)
    {
      Id = id;
      Name = name;
      Age = age;
      Gender = gender;
    }
    public override string ToString() => $"Patient {Id}: {Name}, Age: {Age}, Gender: {Gender}";
  }

  public class Prescription
  {
    public int Id { get; }
    public int PatientId { get; }
    public string MedicationName { get; }
    public DateTime DateIssued { get; }
    public Prescription(int id, int patientId, string medicationName, DateTime dateIssued)
    {
      Id = id;
      PatientId = patientId;
      MedicationName = medicationName;
      DateIssued = dateIssued;
    }
    public override string ToString() => $"Prescription {Id}: {MedicationName}, Issued: {DateIssued:d}";
  }

  public class HealthSystemApp
  {
    private readonly Repository<Patient> _patientRepo = new();
    private readonly Repository<Prescription> _prescriptionRepo = new();
    private readonly Dictionary<int, List<Prescription>> _prescriptionMap = new();

    public void SeedData()
    {
      _patientRepo.Add(new Patient(1, "Alice Smith", 30, "Female"));
      _patientRepo.Add(new Patient(2, "John Doe", 45, "Male"));
      _patientRepo.Add(new Patient(3, "Mary Johnson", 28, "Female"));
      _prescriptionRepo.Add(new Prescription(1, 1, "Amoxicillin", DateTime.Today.AddDays(-10)));
      _prescriptionRepo.Add(new Prescription(2, 1, "Ibuprofen", DateTime.Today.AddDays(-5)));
      _prescriptionRepo.Add(new Prescription(3, 2, "Paracetamol", DateTime.Today.AddDays(-2)));
      _prescriptionRepo.Add(new Prescription(4, 3, "Vitamin C", DateTime.Today.AddDays(-1)));
      _prescriptionRepo.Add(new Prescription(5, 2, "Lisinopril", DateTime.Today));
    }

    public void BuildPrescriptionMap()
    {
      _prescriptionMap.Clear();
      foreach (var prescription in _prescriptionRepo.GetAll())
      {
        if (!_prescriptionMap.ContainsKey(prescription.PatientId))
        {
          _prescriptionMap[prescription.PatientId] = new List<Prescription>();
        }
        _prescriptionMap[prescription.PatientId].Add(prescription);
      }
    }

    public void PrintAllPatients()
    {
      Console.WriteLine("=== All Patients ===");
      foreach (var patient in _patientRepo.GetAll())
        Console.WriteLine(patient);
      Console.WriteLine();
    }

    public List<Prescription> GetPrescriptionsByPatientId(int patientId)
    {
      return _prescriptionMap.ContainsKey(patientId)
          ? _prescriptionMap[patientId]
          : new List<Prescription>();
    }

    public void PrintPrescriptionsForPatient(int id)
    {
      Console.WriteLine($"=== Prescriptions for Patient ID {id} ===");
      var prescriptions = GetPrescriptionsByPatientId(id);
      if (prescriptions.Count == 0)
      {
        Console.WriteLine("No prescriptions found.");
        return;
      }
      foreach (var p in prescriptions)
        Console.WriteLine(p);
      Console.WriteLine();
    }
  }

  public static class Program
  {
    public static void Main()
    {
      var app = new HealthSystemApp();
      app.SeedData();
      app.BuildPrescriptionMap();
      app.PrintAllPatients();
      Console.Write("Enter Patient ID to view prescriptions: ");
      if (int.TryParse(Console.ReadLine(), out int patientId))
      {
        app.PrintPrescriptionsForPatient(patientId);
      }
      else
      {
        Console.WriteLine("Invalid Patient ID entered.");
      }
    }
  }
}
