
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ClientServerApp.Models;

namespace ClientServerApp.Server
{
    public class Server
    {
        private TcpListener _listener;
        private bool _isRunning;
        private readonly string _dataFilePath = "persons.json";
        private readonly object _fileLock = new object();
        private List<Person> _persons;
        private int _nextId = 1;

        public Server()
        {
            LoadData();
        }

        public void Start(int port = 5000)
        {
            _listener = new TcpListener(IPAddress.Parse("0.0.0.0"), port);
            _listener.Start();
            _isRunning = true;
            
            Console.WriteLine($"Server started on port {port}");
            
            Task.Run(() => AcceptClients());
        }

        private async Task AcceptClients()
        {
            while (_isRunning)
            {
                try
                {
                    var client = await _listener.AcceptTcpClientAsync();
                    Console.WriteLine("Client connected");
                    _ = Task.Run(() => HandleClient(client));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error accepting client: {ex.Message}");
                }
            }
        }

        private async Task HandleClient(TcpClient client)
        {
            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[4096];

            try
            {
                while (client.Connected)
                {
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string request = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    string response = ProcessRequest(request);
                    
                    byte[] responseBytes = Encoding.UTF8.GetBytes(response);
                    await stream.WriteAsync(responseBytes, 0, responseBytes.Length);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error handling client: {ex.Message}");
            }
            finally
            {
                client.Close();
                Console.WriteLine("Client disconnected");
            }
        }

        private string ProcessRequest(string request)
        {
            try
            {
                var parts = request.Split('|');
                string command = parts[0];

                switch (command)
                {
                    case "GET_ALL":
                        return JsonSerializer.Serialize(_persons);
                    
                    case "ADD":
                        if (parts.Length >= 5)
                        {
                            var person = new Person(_nextId++, parts[1], parts[2], int.Parse(parts[3]), parts[4]);
                            _persons.Add(person);
                            SaveData();
                            return "SUCCESS";
                        }
                        return "ERROR: Invalid data";
                    
                    case "UPDATE":
                        if (parts.Length >= 6)
                        {
                            int id = int.Parse(parts[1]);
                            var person = _persons.Find(p => p.Id == id);
                            if (person != null)
                            {
                                person.Name = parts[2];
                                person.Email = parts[3];
                                person.Age = int.Parse(parts[4]);
                                person.Phone = parts[5];
                                SaveData();
                                return "SUCCESS";
                            }
                        }
                        return "ERROR: Person not found";
                    
                    case "DELETE":
                        if (parts.Length >= 2)
                        {
                            int id = int.Parse(parts[1]);
                            var person = _persons.Find(p => p.Id == id);
                            if (person != null)
                            {
                                _persons.Remove(person);
                                SaveData();
                                return "SUCCESS";
                            }
                        }
                        return "ERROR: Person not found";
                    
                    case "SEARCH":
                        if (parts.Length >= 2)
                        {
                            string searchTerm = parts[1].ToLower();
                            var results = _persons.FindAll(p => 
                                p.Name.ToLower().Contains(searchTerm) ||
                                p.Email.ToLower().Contains(searchTerm) ||
                                p.Phone.Contains(searchTerm));
                            return JsonSerializer.Serialize(results);
                        }
                        return "ERROR: Invalid search term";
                    
                    default:
                        return "ERROR: Unknown command";
                }
            }
            catch (Exception ex)
            {
                return $"ERROR: {ex.Message}";
            }
        }

        private void LoadData()
        {
            lock (_fileLock)
            {
                if (File.Exists(_dataFilePath))
                {
                    try
                    {
                        string json = File.ReadAllText(_dataFilePath);
                        _persons = JsonSerializer.Deserialize<List<Person>>(json) ?? new List<Person>();
                        _nextId = _persons.Count > 0 ? _persons.Max(p => p.Id) + 1 : 1;
                    }
                    catch
                    {
                        _persons = new List<Person>();
                    }
                }
                else
                {
                    _persons = new List<Person>();
                }
            }
        }

        private void SaveData()
        {
            lock (_fileLock)
            {
                try
                {
                    string json = JsonSerializer.Serialize(_persons, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(_dataFilePath, json);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error saving data: {ex.Message}");
                }
            }
        }

        public void Stop()
        {
            _isRunning = false;
            _listener?.Stop();
        }
    }
}
