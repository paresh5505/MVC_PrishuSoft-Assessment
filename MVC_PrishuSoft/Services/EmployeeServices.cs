using Microsoft.Data.SqlClient;
using MVC_Prishusoft.Models;
using MVC_PrishuSoft.Services;
using System.Data;

namespace MVC_Prishusoft.Services
{
    public class EmployeeServices : IEmployeeServices
    {
        private readonly string _connectionString;

        public EmployeeServices(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public DataTable GetAllEmployees()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_GetAllEmployees", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching all employees", ex);
            }
        }

        public Employee GetEmployeeById(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_GetEmployeeById", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Id", id);

                        con.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            Employee emp = null;
                            if (reader.Read())
                            {
                                emp = new Employee
                                {
                                    Id = (int)reader["Id"],
                                    Firstname = reader["Firstname"].ToString(),
                                    Lastname = reader["Lastname"].ToString(),
                                    EmailAddress = reader["EmailAddress"].ToString(),
                                    PhoneNumber = reader["PhoneNumber"].ToString(),
                                    DesignationIdRef = reader["DesignationIdRef"] == DBNull.Value ? 0 : (int)reader["DesignationIdRef"],
                                    GradeIdRef = reader["GradeIdRef"] == DBNull.Value ? 0 : (int)reader["GradeIdRef"]
                                };
                            }
                            return emp;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching employee with Id={id}", ex);
            }
        }

        public void AddEmployee(Employee emp)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_AddEmployee", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Firstname", emp.Firstname);
                        cmd.Parameters.AddWithValue("@Lastname", (object?)emp.Lastname ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@EmailAddress", emp.EmailAddress);
                        cmd.Parameters.AddWithValue("@PhoneNumber", emp.PhoneNumber);
                        cmd.Parameters.AddWithValue("@DesignationIdRef", emp.DesignationIdRef);
                        cmd.Parameters.AddWithValue("@GradeIdRef", emp.GradeIdRef);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding employee", ex);
            }
        }

        public void UpdateEmployee(Employee emp)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_UpdateEmployee", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Id", emp.Id);
                        cmd.Parameters.AddWithValue("@Firstname", emp.Firstname);
                        cmd.Parameters.AddWithValue("@Lastname", (object?)emp.Lastname ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@EmailAddress", emp.EmailAddress);
                        cmd.Parameters.AddWithValue("@PhoneNumber", emp.PhoneNumber);
                        cmd.Parameters.AddWithValue("@DesignationIdRef", emp.DesignationIdRef);
                        cmd.Parameters.AddWithValue("@GradeIdRef", emp.GradeIdRef);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating employee with Id={emp.Id}", ex);
            }
        }

        public void DeleteEmployee(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_DeleteEmployee", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Id", id);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting employee with Id={id}", ex);
            }
        }

        public DataTable GetDesignations()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_GetDesignations", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching designations", ex);
            }
        }

        public DataTable GetGrades(int designationId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_GetGrades", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DesignationId", designationId);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching grades for designationId={designationId}", ex);
            }
        }
    }
}