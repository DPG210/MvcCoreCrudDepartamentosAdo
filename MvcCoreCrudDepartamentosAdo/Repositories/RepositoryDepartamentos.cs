using Microsoft.Data.Sql;
using Microsoft.Data.SqlClient;
using MvcCoreCrudDepartamentosAdo.Models;
using System.Data;

namespace MvcCoreCrudDepartamentosAdo.Repositories
{
    public class RepositoryDepartamentos
    {
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;

        public RepositoryDepartamentos()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }

        public async Task<List<Departamento>> GetDepartamentosAsync()
        {
            string sql = "select * from dept";
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            List<Departamento> departamentos = new List<Departamento>();
            this.reader = await this.com.ExecuteReaderAsync();
            while(await this.reader.ReadAsync())
            {
                Departamento dept = new Departamento();
                int idDept = int.Parse(this.reader["dept_no"].ToString());
                string nom = this.reader["dnombre"].ToString();
                string lo = this.reader["loc"].ToString();
                dept.IdDepartamento = idDept;
                dept.Nombre = nom;
                dept.Localidad = lo;
                departamentos.Add(dept);
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return departamentos;
        }

        public async Task<Departamento> GetDepartamentoAsync(int numDept)
        {
            string sql = "select * from dept where dept_no=@numDept";
            this.com.Parameters.AddWithValue("@numDept", numDept);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            Departamento departamento = new Departamento();
            this.reader = await this.com.ExecuteReaderAsync();
            while(await this.reader.ReadAsync())
            {
                int idDept = int.Parse(this.reader["dept_no"].ToString());
                string nom = this.reader["dnombre"].ToString();
                string lo = this.reader["loc"].ToString();
                departamento.IdDepartamento = idDept;
                departamento.Nombre = nom;
                departamento.Localidad = lo;
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return departamento;
        }
        public async Task CreateDepartamento(int numDept, string nomDept, string locDept)
        {
            string sql = "insert into dept values(@numdept,@nomdept,@locdept)";
            this.com.Parameters.AddWithValue("@numdept", numDept);
            this.com.Parameters.AddWithValue("@nomdept", nomDept);
            this.com.Parameters.AddWithValue("@locdept", locDept);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }
        public async Task UpdateDepartamento(int numDept, string nomDept, string locDept)
        {
            string sql = "update dept set dnombre=@nomdept, loc=@locdept where dept_no=@numdept";
            this.com.Parameters.AddWithValue("@numdept", numDept);
            this.com.Parameters.AddWithValue("@nomdept", nomDept);
            this.com.Parameters.AddWithValue("@locdept", locDept);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }
        public async Task DeleteDepartamento(int numDept)
        {
            string sql = "delete from dept where dept_no=@numDept";
            this.com.Parameters.AddWithValue("@numDept", numDept);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }
    }
}
