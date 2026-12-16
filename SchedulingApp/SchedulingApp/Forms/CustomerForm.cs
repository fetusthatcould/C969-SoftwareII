using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SchedulingApp.Database;
using SchedulingApp.Exceptions;
using SchedulingApp.Models;
using SchedulingApp.Services;

namespace SchedulingApp.Forms
{
    public partial class CustomerForm : Form
    {
        private readonly User _currentUser;
        private readonly CustomerRepository _customerRepo = new CustomerRepository();
        private Customer _selectedCustomer;

        public CustomerForm(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            try
            {
                List<Customer> customers = _customerRepo.GetAllCustomers();
                dgvCustomers.DataSource = null;
                dgvCustomers.DataSource = customers;

                // Hide internal FK ID columns to keep the grid clean
                string[] hiddenColumns = { "AddressId", "CityId", "CountryId" };
                foreach (string col in hiddenColumns)
                {
                    if (dgvCustomers.Columns[col] != null)
                    {
                        dgvCustomers.Columns[col].Visible = false;
                    }
                }

                dgvCustomers.ClearSelection();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load customers: {ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null || !dgvCustomers.CurrentRow.Selected)
            {
                return;
            }

            var customer = dgvCustomers.CurrentRow.DataBoundItem as Customer;
            if (customer == null)
            {
                return;
            }

            _selectedCustomer = customer;
            txtName.Text = customer.CustomerName;
            txtAddress.Text = customer.Address;
            txtAddress2.Text = customer.Address2;
            txtCity.Text = customer.City;
            txtPostalCode.Text = customer.PostalCode;
            txtCountry.Text = customer.Country;
            txtPhone.Text = customer.Phone;
            chkActive.Checked = customer.Active;
        }

        private Customer BuildCustomerFromInputs()
        {
            return new Customer
            {
                CustomerId = _selectedCustomer != null ? _selectedCustomer.CustomerId : 0,
                AddressId = _selectedCustomer != null ? _selectedCustomer.AddressId : 0,
                CustomerName = txtName.Text,
                Address = txtAddress.Text,
                Address2 = txtAddress2.Text,
                City = txtCity.Text,
                PostalCode = txtPostalCode.Text,
                Country = txtCountry.Text,
                Phone = txtPhone.Text,
                Active = chkActive.Checked
            };
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Customer newCustomer = BuildCustomerFromInputs();
                ValidationService.ValidateAndTrimCustomer(newCustomer);

                _customerRepo.AddCustomer(newCustomer, _currentUser.UserName);

                MessageBox.Show("Customer added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCustomers();
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to add customer: {ex.Message}", "Add Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedCustomer == null)
            {
                MessageBox.Show("Please select a customer from the table to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Customer updatedCustomer = BuildCustomerFromInputs();
                ValidationService.ValidateAndTrimCustomer(updatedCustomer);

                _customerRepo.UpdateCustomer(updatedCustomer, _currentUser.UserName);

                MessageBox.Show("Customer updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCustomers();
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to update customer: {ex.Message}", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedCustomer == null)
            {
                MessageBox.Show("Please select a customer from the table to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Delete '{_selectedCustomer.CustomerName}' and any appointments linked to them?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _customerRepo.DeleteCustomer(_selectedCustomer.CustomerId, _selectedCustomer.AddressId);

                MessageBox.Show("Customer deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to delete customer: {ex.Message}", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvCustomers.ClearSelection();
            ClearFields();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ClearFields()
        {
            _selectedCustomer = null;
            txtName.Clear();
            txtAddress.Clear();
            txtAddress2.Clear();
            txtCity.Clear();
            txtPostalCode.Clear();
            txtCountry.Clear();
            txtPhone.Clear();
            chkActive.Checked = true;
        }
    }
}
