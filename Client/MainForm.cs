
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClientServerApp.Models;

namespace ClientServerApp.Client
{
    public partial class MainForm : Form
    {
        private Client _client;
        private List<Person> _persons;
        
        private ListView _listView;
        private TextBox _nameTextBox;
        private TextBox _emailTextBox;
        private NumericUpDown _ageNumeric;
        private TextBox _phoneTextBox;
        private TextBox _searchTextBox;
        private Button _addButton;
        private Button _updateButton;
        private Button _deleteButton;
        private Button _searchButton;
        private Button _refreshButton;

        public MainForm()
        {
            _client = new Client();
            _persons = new List<Person>();
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Person Management System";
            this.Size = new System.Drawing.Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // ListView for displaying persons
            _listView = new ListView
            {
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(500, 300),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true
            };
            _listView.Columns.Add("ID", 50);
            _listView.Columns.Add("Name", 120);
            _listView.Columns.Add("Email", 150);
            _listView.Columns.Add("Age", 60);
            _listView.Columns.Add("Phone", 120);
            _listView.SelectedIndexChanged += ListView_SelectedIndexChanged;

            // Input controls
            var nameLabel = new Label { Text = "Name:", Location = new System.Drawing.Point(540, 20), Size = new System.Drawing.Size(50, 23) };
            _nameTextBox = new TextBox { Location = new System.Drawing.Point(600, 20), Size = new System.Drawing.Size(150, 23) };

            var emailLabel = new Label { Text = "Email:", Location = new System.Drawing.Point(540, 50), Size = new System.Drawing.Size(50, 23) };
            _emailTextBox = new TextBox { Location = new System.Drawing.Point(600, 50), Size = new System.Drawing.Size(150, 23) };

            var ageLabel = new Label { Text = "Age:", Location = new System.Drawing.Point(540, 80), Size = new System.Drawing.Size(50, 23) };
            _ageNumeric = new NumericUpDown { Location = new System.Drawing.Point(600, 80), Size = new System.Drawing.Size(150, 23), Minimum = 1, Maximum = 120 };

            var phoneLabel = new Label { Text = "Phone:", Location = new System.Drawing.Point(540, 110), Size = new System.Drawing.Size(50, 23) };
            _phoneTextBox = new TextBox { Location = new System.Drawing.Point(600, 110), Size = new System.Drawing.Size(150, 23) };

            // Buttons
            _addButton = new Button { Text = "Add", Location = new System.Drawing.Point(540, 150), Size = new System.Drawing.Size(70, 30) };
            _addButton.Click += AddButton_Click;

            _updateButton = new Button { Text = "Update", Location = new System.Drawing.Point(620, 150), Size = new System.Drawing.Size(70, 30) };
            _updateButton.Click += UpdateButton_Click;
            _updateButton.Enabled = false;

            _deleteButton = new Button { Text = "Delete", Location = new System.Drawing.Point(700, 150), Size = new System.Drawing.Size(70, 30) };
            _deleteButton.Click += DeleteButton_Click;
            _deleteButton.Enabled = false;

            // Search controls
            var searchLabel = new Label { Text = "Search:", Location = new System.Drawing.Point(20, 340), Size = new System.Drawing.Size(50, 23) };
            _searchTextBox = new TextBox { Location = new System.Drawing.Point(80, 340), Size = new System.Drawing.Size(200, 23) };

            _searchButton = new Button { Text = "Search", Location = new System.Drawing.Point(290, 340), Size = new System.Drawing.Size(70, 30) };
            _searchButton.Click += SearchButton_Click;

            _refreshButton = new Button { Text = "Refresh", Location = new System.Drawing.Point(370, 340), Size = new System.Drawing.Size(70, 30) };
            _refreshButton.Click += RefreshButton_Click;

            // Add controls to form
            this.Controls.AddRange(new Control[] {
                _listView, nameLabel, _nameTextBox, emailLabel, _emailTextBox,
                ageLabel, _ageNumeric, phoneLabel, _phoneTextBox,
                _addButton, _updateButton, _deleteButton,
                searchLabel, _searchTextBox, _searchButton, _refreshButton
            });
        }

        private async void LoadData()
        {
            try
            {
                _persons = await _client.GetAllPersons();
                UpdateListView(_persons);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateListView(List<Person> persons)
        {
            _listView.Items.Clear();
            foreach (var person in persons)
            {
                var item = new ListViewItem(person.Id.ToString());
                item.SubItems.Add(person.Name);
                item.SubItems.Add(person.Email);
                item.SubItems.Add(person.Age.ToString());
                item.SubItems.Add(person.Phone);
                item.Tag = person;
                _listView.Items.Add(item);
            }
        }

        private void ListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_listView.SelectedItems.Count > 0)
            {
                var person = (Person)_listView.SelectedItems[0].Tag;
                _nameTextBox.Text = person.Name;
                _emailTextBox.Text = person.Email;
                _ageNumeric.Value = person.Age;
                _phoneTextBox.Text = person.Phone;
                
                _updateButton.Enabled = true;
                _deleteButton.Enabled = true;
            }
            else
            {
                ClearInputs();
                _updateButton.Enabled = false;
                _deleteButton.Enabled = false;
            }
        }

        private void ClearInputs()
        {
            _nameTextBox.Clear();
            _emailTextBox.Clear();
            _ageNumeric.Value = 1;
            _phoneTextBox.Clear();
        }

        private async void AddButton_Click(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                var person = new Person(0, _nameTextBox.Text, _emailTextBox.Text, (int)_ageNumeric.Value, _phoneTextBox.Text);
                
                if (await _client.AddPerson(person))
                {
                    MessageBox.Show("Person added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Error adding person!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void UpdateButton_Click(object sender, EventArgs e)
        {
            if (_listView.SelectedItems.Count > 0 && ValidateInputs())
            {
                var selectedPerson = (Person)_listView.SelectedItems[0].Tag;
                selectedPerson.Name = _nameTextBox.Text;
                selectedPerson.Email = _emailTextBox.Text;
                selectedPerson.Age = (int)_ageNumeric.Value;
                selectedPerson.Phone = _phoneTextBox.Text;

                if (await _client.UpdatePerson(selectedPerson))
                {
                    MessageBox.Show("Person updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Error updating person!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void DeleteButton_Click(object sender, EventArgs e)
        {
            if (_listView.SelectedItems.Count > 0)
            {
                var person = (Person)_listView.SelectedItems[0].Tag;
                var result = MessageBox.Show($"Are you sure you want to delete {person.Name}?", 
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (await _client.DeletePerson(person.Id))
                    {
                        MessageBox.Show("Person deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Error deleting person!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private async void SearchButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(_searchTextBox.Text))
            {
                try
                {
                    var results = await _client.SearchPersons(_searchTextBox.Text);
                    UpdateListView(results);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error searching: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            _searchTextBox.Clear();
            LoadData();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(_nameTextBox.Text) ||
                string.IsNullOrWhiteSpace(_emailTextBox.Text) ||
                string.IsNullOrWhiteSpace(_phoneTextBox.Text))
            {
                MessageBox.Show("Please fill in all fields!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}
