using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;

using Microsoft.Data.SqlClient;

namespace TODOProject.Controllers
{
   
    [ApiController]
    public class TodoController : ControllerBase
    {
        private IConfiguration _configuration;
        public TodoController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        [HttpGet("get_tasks")]
        public JsonResult get_tasks()
        {
            string query = "select*from todo";
            DataTable table = new DataTable();
            string SqlDatasource = _configuration.GetConnectionString("mydb");
            SqlDataReader myreader;
            using (SqlConnection conn = new SqlConnection(SqlDatasource))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    myreader = cmd.ExecuteReader();
                    table.Load(myreader);
                }
            }
            return new JsonResult(table);

         }
        [HttpPost("add_task")]
        public JsonResult add_task([FromForm]string task)
        {
            string query = "insert into todo values (@task)";
            DataTable table = new DataTable();
            string SqlDatasource = _configuration.GetConnectionString("mydb");
            SqlDataReader myreader;
            using (SqlConnection conn = new SqlConnection(SqlDatasource))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@task", task);
                    myreader = cmd.ExecuteReader();
                    table.Load(myreader);
                }
            }
            return new JsonResult("Added Successfully");

        }
        [HttpPost("delete_task")]
        public JsonResult delete_task([FromForm] string task)
        {
            string query = "delete from todo where id= @id";
            DataTable table = new DataTable();
            string SqlDatasource = _configuration.GetConnectionString("mydb");
            SqlDataReader myreader;
            using (SqlConnection conn = new SqlConnection(SqlDatasource))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", task);
                    myreader = cmd.ExecuteReader();
                    table.Load(myreader);
                }
            }
            return new JsonResult("deleted Successfully");

        }

    }
}
