using Emedicine.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Emedicine.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public UsersController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // ======================
        // REGISTER
        // ======================
        [HttpPost("registration")]
        public Response Register(Users users)
        {
            DAL dal = new DAL();

            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("EmDCS"));

            return dal.Register(users, connection);
        }

        // ======================
        // LOGIN
        // ======================
        [HttpPost("login")]
        public Response Login(Users users)
        {
            DAL dal = new DAL();

            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("EmDCS"));

            return dal.Login(users, connection);
        }

        // ======================
        // VIEW USER
        // ======================
        [HttpPost("viewUser")]
        public Response ViewUser(Users users)
        {
            DAL dal = new DAL();

            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("EmDCS"));

            return dal.ViewUser(users, connection);
        }

        // ======================
        // UPDATE PROFILE
        // ======================
        [HttpPut("updateProfile")]
        public Response UpdateProfile(Users users)
        {
            DAL dal = new DAL();

            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("EmDCS"));

            return dal.UpdateProfile(users, connection);
        }

        // ======================
        // ADD TO CART
        // ======================
        [HttpPost("addToCart")]
        public Response AddToCart(Cart cart)
        {
            DAL dal = new DAL();

            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("EmDCS"));

            return dal.AddToCart(cart, connection);
        }

        // ======================
        // PLACE ORDER
        // ======================
        [HttpPost("placeOrder")]
        public Response PlaceOrder(Users user)
        {
            DAL dal = new DAL();

            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("EmDCS"));

            return dal.PlaceOrder(user, connection);
        }

        // ======================
        // ORDER LIST
        // ======================
        [HttpPost("orderList")]
        public Response OrderList(Users user)
        {
            DAL dal = new DAL();

            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("EmDCS"));

            return dal.OrderList(user, connection);
        }
    }
}