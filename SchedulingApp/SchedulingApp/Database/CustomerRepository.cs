using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SchedulingApp.Models;

namespace SchedulingApp.Database
{
    public class CustomerRepository
    {
        public List<Customer> GetAllCustomers()
        {
            var customers = new List<Customer>();

            const string query = @"
                SELECT c.customerId, c.customerName, c.addressId, c.active,
                       a.address, a.address2, a.cityId, a.postalCode, a.phone,
                       ci.city, ci.countryId,
                       co.country
                FROM customer c
                INNER JOIN address a ON c.addressId = a.addressId
                INNER JOIN city ci ON a.cityId = ci.cityId
                INNER JOIN country co ON ci.countryId = co.countryId
                ORDER BY c.customerId ASC;";

            using (var conn = DbConnection.GetConnection())
            using (var cmd = new MySqlCommand(query, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    customers.Add(new Customer
                    {
                        CustomerId = reader.GetInt32("customerId"),
                        CustomerName = reader.GetString("customerName"),
                        AddressId = reader.GetInt32("addressId"),
                        Active = reader.GetBoolean("active"),
                        Address = reader.GetString("address"),
                        Address2 = reader.GetString("address2"),
                        CityId = reader.GetInt32("cityId"),
                        PostalCode = reader.GetString("postalCode"),
                        Phone = reader.GetString("phone"),
                        City = reader.GetString("city"),
                        CountryId = reader.GetInt32("countryId"),
                        Country = reader.GetString("country")
                    });
                }
            }

            return customers;
        }

        public void AddCustomer(Customer customer, string currentUserName)
        {
            using (var conn = DbConnection.GetConnection())
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    int countryId = GetOrCreateCountryId(conn, tx, customer.Country, currentUserName);
                    int cityId = GetOrCreateCityId(conn, tx, customer.City, countryId, currentUserName);

                    const string insertAddress = @"
                        INSERT INTO address (address, address2, cityId, postalCode, phone, createDate, createdBy, lastUpdateBy)
                        VALUES (@address, @address2, @cityId, @postalCode, @phone, UTC_TIMESTAMP(), @user, @user);
                        SELECT LAST_INSERT_ID();";

                    int addressId;
                    using (var cmd = new MySqlCommand(insertAddress, conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@address", customer.Address);
                        cmd.Parameters.AddWithValue("@address2", customer.Address2);
                        cmd.Parameters.AddWithValue("@cityId", cityId);
                        cmd.Parameters.AddWithValue("@postalCode", customer.PostalCode);
                        cmd.Parameters.AddWithValue("@phone", customer.Phone);
                        cmd.Parameters.AddWithValue("@user", currentUserName);
                        addressId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    const string insertCustomer = @"
                        INSERT INTO customer (customerName, addressId, active, createDate, createdBy, lastUpdateBy)
                        VALUES (@name, @addressId, @active, UTC_TIMESTAMP(), @user, @user);
                        SELECT LAST_INSERT_ID();";

                    using (var cmd = new MySqlCommand(insertCustomer, conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@name", customer.CustomerName);
                        cmd.Parameters.AddWithValue("@addressId", addressId);
                        cmd.Parameters.AddWithValue("@active", customer.Active ? 1 : 0);
                        cmd.Parameters.AddWithValue("@user", currentUserName);
                        customer.CustomerId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    customer.CountryId = countryId;
                    customer.CityId = cityId;
                    customer.AddressId = addressId;

                    tx.Commit();
                }
                catch (MySqlException ex)
                {
                    tx.Rollback();
                    throw new Exception("Database error while adding customer: " + ex.Message, ex);
                }
            }
        }

        public void UpdateCustomer(Customer customer, string currentUserName)
        {
            using (var conn = DbConnection.GetConnection())
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    int countryId = GetOrCreateCountryId(conn, tx, customer.Country, currentUserName);
                    int cityId = GetOrCreateCityId(conn, tx, customer.City, countryId, currentUserName);

                    const string updateAddress = @"
                        UPDATE address
                        SET address = @address,
                            address2 = @address2,
                            cityId = @cityId,
                            postalCode = @postalCode,
                            phone = @phone,
                            lastUpdateBy = @user
                        WHERE addressId = @addressId;";

                    using (var cmd = new MySqlCommand(updateAddress, conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@address", customer.Address);
                        cmd.Parameters.AddWithValue("@address2", customer.Address2);
                        cmd.Parameters.AddWithValue("@cityId", cityId);
                        cmd.Parameters.AddWithValue("@postalCode", customer.PostalCode);
                        cmd.Parameters.AddWithValue("@phone", customer.Phone);
                        cmd.Parameters.AddWithValue("@user", currentUserName);
                        cmd.Parameters.AddWithValue("@addressId", customer.AddressId);
                        cmd.ExecuteNonQuery();
                    }

                    const string updateCustomer = @"
                        UPDATE customer
                        SET customerName = @name,
                            active = @active,
                            lastUpdateBy = @user
                        WHERE customerId = @customerId;";

                    using (var cmd = new MySqlCommand(updateCustomer, conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@name", customer.CustomerName);
                        cmd.Parameters.AddWithValue("@active", customer.Active ? 1 : 0);
                        cmd.Parameters.AddWithValue("@user", currentUserName);
                        cmd.Parameters.AddWithValue("@customerId", customer.CustomerId);
                        cmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
                catch (MySqlException ex)
                {
                    tx.Rollback();
                    throw new Exception("Database error while updating customer: " + ex.Message, ex);
                }
            }
        }

        public void DeleteCustomer(int customerId, int addressId)
        {
            using (var conn = DbConnection.GetConnection())
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    // Delete any appointments linked to this customer first (FK constraint)
                    const string deleteAppointments = "DELETE FROM appointment WHERE customerId = @customerId;";
                    using (var cmd = new MySqlCommand(deleteAppointments, conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@customerId", customerId);
                        cmd.ExecuteNonQuery();
                    }

                    // Delete the customer record
                    const string deleteCustomer = "DELETE FROM customer WHERE customerId = @customerId;";
                    using (var cmd = new MySqlCommand(deleteCustomer, conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@customerId", customerId);
                        cmd.ExecuteNonQuery();
                    }

                    // Clean up the address if no other customer uses it
                    const string countAddressRefs = "SELECT COUNT(*) FROM customer WHERE addressId = @addressId;";
                    int refCount;
                    using (var cmd = new MySqlCommand(countAddressRefs, conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@addressId", addressId);
                        refCount = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    if (refCount == 0)
                    {
                        const string deleteAddress = "DELETE FROM address WHERE addressId = @addressId;";
                        using (var cmd = new MySqlCommand(deleteAddress, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@addressId", addressId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    tx.Commit();
                }
                catch (MySqlException ex)
                {
                    tx.Rollback();
                    throw new Exception("Database error while deleting customer: " + ex.Message, ex);
                }
            }
        }

        private int GetOrCreateCountryId(MySqlConnection conn, MySqlTransaction tx, string countryName, string currentUserName)
        {
            const string selectSql = "SELECT countryId FROM country WHERE LOWER(country) = LOWER(@country) LIMIT 1;";
            using (var cmd = new MySqlCommand(selectSql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@country", countryName);
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    return Convert.ToInt32(result);
                }
            }

            const string insertSql = @"
                INSERT INTO country (country, createDate, createdBy, lastUpdateBy)
                VALUES (@country, UTC_TIMESTAMP(), @user, @user);
                SELECT LAST_INSERT_ID();";

            using (var cmd = new MySqlCommand(insertSql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@country", countryName);
                cmd.Parameters.AddWithValue("@user", currentUserName);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private int GetOrCreateCityId(MySqlConnection conn, MySqlTransaction tx, string cityName, int countryId, string currentUserName)
        {
            const string selectSql = "SELECT cityId FROM city WHERE LOWER(city) = LOWER(@city) AND countryId = @countryId LIMIT 1;";
            using (var cmd = new MySqlCommand(selectSql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@city", cityName);
                cmd.Parameters.AddWithValue("@countryId", countryId);
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    return Convert.ToInt32(result);
                }
            }

            const string insertSql = @"
                INSERT INTO city (city, countryId, createDate, createdBy, lastUpdateBy)
                VALUES (@city, @countryId, UTC_TIMESTAMP(), @user, @user);
                SELECT LAST_INSERT_ID();";

            using (var cmd = new MySqlCommand(insertSql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@city", cityName);
                cmd.Parameters.AddWithValue("@countryId", countryId);
                cmd.Parameters.AddWithValue("@user", currentUserName);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}
