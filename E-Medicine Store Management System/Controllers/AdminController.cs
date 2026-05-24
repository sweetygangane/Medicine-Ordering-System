using Emedicine.Model;
using Emedicine.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Emedicine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AdminController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================
        // ADD / UPDATE MEDICINE
        // =========================
        [HttpPost]
        [Route("addUpdateMedicine")]
        public Response AddUpdateMedicine(Medicines medicines)
        {
            DAL dal = new DAL();

            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("EmDCS"));

            return dal.AddUpdateMedicine(medicines, connection);
        }

        // =========================
        // USER LIST
        // =========================
        [HttpGet]
        [Route("userList")]
        public Response UserList()
        {
            DAL dal = new DAL();

            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("EmDCS"));

            return dal.UserList(connection);
        }
    }
}