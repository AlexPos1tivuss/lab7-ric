
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ClientServerApp.Models;

namespace ClientServerApp.Client
{
    public class Client
    {
        private string _serverAddress;
        private int _serverPort;

        public Client(string serverAddress = "127.0.0.1", int serverPort = 5000)
        {
            _serverAddress = serverAddress;
            _serverPort = serverPort;
        }

        private async Task<string> SendRequest(string request)
        {
            try
            {
                using var client = new TcpClient();
                await client.ConnectAsync(_serverAddress, _serverPort);
                
                NetworkStream stream = client.GetStream();
                byte[] requestBytes = Encoding.UTF8.GetBytes(request);
                await stream.WriteAsync(requestBytes, 0, requestBytes.Length);

                byte[] buffer = new byte[4096];
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                return Encoding.UTF8.GetString(buffer, 0, bytesRead);
            }
            catch (Exception ex)
            {
                return $"ERROR: {ex.Message}";
            }
        }

        public async Task<List<Person>> GetAllPersons()
        {
            string response = await SendRequest("GET_ALL");
            if (!response.StartsWith("ERROR"))
            {
                return JsonSerializer.Deserialize<List<Person>>(response) ?? new List<Person>();
            }
            return new List<Person>();
        }

        public async Task<bool> AddPerson(Person person)
        {
            string request = $"ADD|{person.Name}|{person.Email}|{person.Age}|{person.Phone}";
            string response = await SendRequest(request);
            return response == "SUCCESS";
        }

        public async Task<bool> UpdatePerson(Person person)
        {
            string request = $"UPDATE|{person.Id}|{person.Name}|{person.Email}|{person.Age}|{person.Phone}";
            string response = await SendRequest(request);
            return response == "SUCCESS";
        }

        public async Task<bool> DeletePerson(int id)
        {
            string request = $"DELETE|{id}";
            string response = await SendRequest(request);
            return response == "SUCCESS";
        }

        public async Task<List<Person>> SearchPersons(string searchTerm)
        {
            string request = $"SEARCH|{searchTerm}";
            string response = await SendRequest(request);
            if (!response.StartsWith("ERROR"))
            {
                return JsonSerializer.Deserialize<List<Person>>(response) ?? new List<Person>();
            }
            return new List<Person>();
        }
    }
}
