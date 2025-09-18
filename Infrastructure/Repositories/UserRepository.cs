using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.Data.SqlClient;

namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        public void Add(User user)
        {
            try
            {
                using var conn = DbConnectionFactory.CreateConnection();
                conn.Open();

                using var cmd = conn.CreateCommand();
                cmd.CommandText = "sp_CreateUser";
                cmd.CommandType = CommandType.StoredProcedure;

                var paramName = cmd.CreateParameter();
                paramName.ParameterName = "@Name";
                paramName.Value = user.Name;
                cmd.Parameters.Add(paramName);

                var paramEmail = cmd.CreateParameter();
                paramEmail.ParameterName = "@Email";
                paramEmail.Value = user.Email;
                cmd.Parameters.Add(paramEmail);

                cmd.ExecuteNonQuery();

            }
            catch (SqlException ex)
            {
                throw new Exception("Database error occurred.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error inesperado en Add()", ex);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var conn = DbConnectionFactory.CreateConnection();
                conn.Open();

                using var cmd = conn.CreateCommand();
                cmd.CommandText = "sp_DeleteUser";
                cmd.CommandType = CommandType.StoredProcedure;

                var param = cmd.CreateParameter();
                param.ParameterName = "@Id";
                param.Value = id;
                cmd.Parameters.Add(param);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new Exception("Database error occurred.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error inesperado en Delete()", ex);
            }
        }

        public IEnumerable<User> GetAll()
        {
            var users = new List<User>();

            try
            { 
                using var conn = DbConnectionFactory.CreateConnection();
                conn.Open();

                using var cmd = conn.CreateCommand();
                cmd.CommandText = "sp_GetAllUsers";
                cmd.CommandType = CommandType.StoredProcedure;

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    users.Add(new User
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        Email = reader["Email"].ToString(),
                    });
                }

            }
            catch (SqlException ex)
            {
                throw new Exception("Database error occurred.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error inesperado en GetAll()", ex);
            }

            return users;

        }

        public User? GetById(int id)
        {
            User? user = null;

            try
            {
                using var conn = DbConnectionFactory.CreateConnection();
                conn.Open();

                using var cmd = conn.CreateCommand();
                cmd.CommandText = "sp_GetUserById";
                cmd.CommandType = CommandType.StoredProcedure;

                var param = cmd.CreateParameter();
                param.ParameterName = "@Id";
                param.Value = id;
                cmd.Parameters.Add(param);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    user = new User
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        Email = reader["Email"].ToString(),
                    };
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Database error occurred.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error inesperado en GetById()", ex);
            }
            
            return user;
        }

        public void Update(User user)
        {
            try
            {
                using var conn = DbConnectionFactory.CreateConnection();
                conn.Open();

                using var cmd = conn.CreateCommand();
                cmd.CommandText = "sp_UpdateUser";
                cmd.CommandType = CommandType.StoredProcedure;

                var paramId = cmd.CreateParameter();
                paramId.ParameterName = "@Id";
                paramId.Value = user.Id;
                cmd.Parameters.Add(paramId);

                var paramName = cmd.CreateParameter();
                paramName.ParameterName = "@Name";
                paramName.Value = user.Name;
                cmd.Parameters.Add(paramName);

                var paramEmail = cmd.CreateParameter();
                paramEmail.ParameterName = "@Email";
                paramEmail.Value = user.Email;
                cmd.Parameters.Add(paramEmail);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new Exception("Database error occurred.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error inesperado en Update()", ex);
            }
        }
    }
}
