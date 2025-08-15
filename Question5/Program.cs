using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace InventoryQ5
{
  public interface IInventoryEntity
  {
    int Id { get; }
  }

  public record InventoryItem(int Id, string Name, int Quantity, DateTime DateAdded) : IInventoryEntity;

  public class InventoryLogger<T> where T : IInventoryEntity
  {
    private readonly List<T> _log = new();
    private readonly string _filePath;
    public InventoryLogger(string filePath)
    {
      _filePath = filePath;
    }
    public void Add(T item) => _log.Add(item);
    public List<T> GetAll() => new(_log);
    public void SaveToFile()
    {
      try
      {
        var json = JsonSerializer.Serialize(_log);
        File.WriteAllText(_filePath, json);
      }
      catch (Exception ex)
      {
        Console.WriteLine($"Error saving file: {ex.Message}");
      }
    }
    public void LoadFromFile()
    {
      try
      {
        if (!File.Exists(_filePath)) return;
        var json = File.ReadAllText(_filePath);
        var items = JsonSerializer.Deserialize<List<T>>(json);
        if (items != null)
        {
          _log.Clear();
          _log.AddRange(items);
        }
      }
      catch (Exception ex)
      {
        Console.WriteLine($"Error loading file: {ex.Message}");
      }
    }
  }

  public class InventoryApp
  {
    private readonly InventoryLogger<InventoryItem> _logger;
    public InventoryApp(string filePath)
    {
      _logger = new InventoryLogger<InventoryItem>(filePath);
    }
    public void SeedSampleData()
    {
      _logger.Add(new InventoryItem(1, "Laptop", 5, DateTime.Today));
      _logger.Add(new InventoryItem(2, "Mouse", 15, DateTime.Today));
      _logger.Add(new InventoryItem(3, "Keyboard", 10, DateTime.Today));
      _logger.Add(new InventoryItem(4, "Monitor", 7, DateTime.Today));
      _logger.Add(new InventoryItem(5, "USB Cable", 20, DateTime.Today));
    }
    public void SaveData() => _logger.SaveToFile();
    public void LoadData() => _logger.LoadFromFile();
    public void PrintAllItems()
    {
      foreach (var item in _logger.GetAll())
        Console.WriteLine($"{item.Id}: {item.Name} - Qty: {item.Quantity} - Added: {item.DateAdded:d}");
    }
  }

  public static class Program
  {
    public static void Main()
    {
      var app = new InventoryApp("inventory.json");
      app.SeedSampleData();
      app.SaveData();
      var newApp = new InventoryApp("inventory.json");
      newApp.LoadData();
      newApp.PrintAllItems();
    }
  }
}
