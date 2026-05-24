using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Emedicine.Model;

namespace Emedicine.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicinesController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public MedicinesController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================
        // ADD TO CART
        // =========================
        [HttpPost("addToCart")]
        public Response AddToCart(Cart cart)
        {
            DAL dal = new DAL();

            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("EmDCS"));

            Response response =
                dal.AddToCart(cart, connection);

            return response;
        }
    }
}