using Emedicine.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Emedicine.Model
{
    public class DAL
    {
        // =========================
        // REGISTER
        // =========================
        public Response Register(Users users, SqlConnection connection)
        {
            Response response = new Response();

            SqlCommand cmd =
                new SqlCommand("sp_register", connection);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@FirstName", users.FirstName);
            cmd.Parameters.AddWithValue("@LastName", users.LastName);
            cmd.Parameters.AddWithValue("@Password", users.Password);
            cmd.Parameters.AddWithValue("@Email", users.Email);
            cmd.Parameters.AddWithValue("@Fund", 0);
            cmd.Parameters.AddWithValue("@Type", "Users");
            cmd.Parameters.AddWithValue("@Status", "Pending");

            connection.Open();

            int i = cmd.ExecuteNonQuery();

            connection.Close();

            response.StatusCode = i > 0 ? 200 : 100;

            response.StatusMessage =
                i > 0
                ? "User registered successfully"
                : "Registration failed";

            return response;
        }

        // =========================
        // LOGIN
        // =========================
        public Response Login(Users users, SqlConnection connection)
        {
            Response response = new Response();

            SqlDataAdapter da =
                new SqlDataAdapter("sp_login", connection);

            da.SelectCommand.CommandType =
                CommandType.StoredProcedure;

            da.SelectCommand.Parameters.AddWithValue(
                "@Email", users.Email);

            da.SelectCommand.Parameters.AddWithValue(
                "@Password", users.Password);

            DataTable dt = new DataTable();

            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                Users user = new Users();

                user.Id =
                    Convert.ToInt32(dt.Rows[0]["ID"]);

                user.FirstName =
                    dt.Rows[0]["FirstName"]?.ToString();

                user.LastName =
                    dt.Rows[0]["LastName"]?.ToString();

                user.Email =
                    dt.Rows[0]["Email"]?.ToString();

                user.Password =
                    dt.Rows[0]["Password"]?.ToString();

                user.Type =
                    dt.Rows[0]["Type"]?.ToString();

                user.Fund =
                    Convert.ToDecimal(dt.Rows[0]["Fund"]);

                user.CreatedOn =
                    Convert.ToDateTime(dt.Rows[0]["CreatedOn"]);

                response.StatusCode = 200;

                response.StatusMessage = "Login Success";

                response.User = user;
            }
            else
            {
                response.StatusCode = 100;

                response.StatusMessage =
                    "Invalid Email or Password";
            }

            return response;
        }

        // =========================
        // VIEW USER
        // =========================
        public Response ViewUser(Users users, SqlConnection connection)
        {
            Response response = new Response();

            SqlDataAdapter da =
                new SqlDataAdapter("sp_viewUser", connection);

            da.SelectCommand.CommandType =
                CommandType.StoredProcedure;

            da.SelectCommand.Parameters.AddWithValue(
                "@ID", users.Id);

            DataTable dt = new DataTable();

            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                Users user = new Users();

                user.Id =
                    Convert.ToInt32(dt.Rows[0]["ID"]);

                user.FirstName =
                    dt.Rows[0]["FirstName"]?.ToString();

                user.LastName =
                    dt.Rows[0]["LastName"]?.ToString();

                user.Email =
                    dt.Rows[0]["Email"]?.ToString();

                user.Type =
                    dt.Rows[0]["Type"]?.ToString();

                user.Fund =
                    Convert.ToDecimal(dt.Rows[0]["Fund"]);

                response.User = user;

                response.StatusCode = 200;

                response.StatusMessage = "User Found";
            }
            else
            {
                response.StatusCode = 100;

                response.StatusMessage = "User Not Found";
            }

            return response;
        }

        // =========================
        // UPDATE PROFILE
        // =========================
        public Response UpdateProfile(
            Users users,
            SqlConnection connection)
        {
            Response response = new Response();

            SqlCommand cmd =
                new SqlCommand("sp_updateProfile", connection);

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@FirstName", users.FirstName);

            cmd.Parameters.AddWithValue(
                "@LastName", users.LastName);

            cmd.Parameters.AddWithValue(
                "@Password", users.Password);

            cmd.Parameters.AddWithValue(
                "@Email", users.Email);

            connection.Open();

            int i = cmd.ExecuteNonQuery();

            connection.Close();

            response.StatusCode = i > 0 ? 200 : 100;

            response.StatusMessage =
                i > 0
                ? "Profile Updated"
                : "Update Failed";

            return response;
        }

        // =========================
        // ADD TO CART
        // =========================
        public Response AddToCart(
            Cart cart,
            SqlConnection connection)
        {
            Response response = new Response();

            SqlCommand cmd =
                new SqlCommand("sp_AddToCart", connection);

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@UserId", cart.UserId);

            cmd.Parameters.AddWithValue(
                "@UnitPrice", cart.UnitPrice);

            cmd.Parameters.AddWithValue(
                "@Discount", cart.Discount);

            cmd.Parameters.AddWithValue(
                "@Quantity", cart.Quantity);

            cmd.Parameters.AddWithValue(
                "@TotalPrice", cart.TotalPrice);

            cmd.Parameters.AddWithValue(
                "@MedicineId", cart.MedicineID);

            connection.Open();

            int i = cmd.ExecuteNonQuery();

            connection.Close();

            response.StatusCode = i > 0 ? 200 : 100;

            response.StatusMessage =
                i > 0
                ? "Added To Cart"
                : "Failed";

            return response;
        }

        // =========================
        // PLACE ORDER
        // =========================
        public Response PlaceOrder(
            Users user,
            SqlConnection connection)
        {
            Response response = new Response();

            SqlCommand cmd =
                new SqlCommand("sp_placeOrder", connection);

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@ID", user.Id);

            connection.Open();

            int i = cmd.ExecuteNonQuery();

            connection.Close();

            response.StatusCode = i > 0 ? 200 : 100;

            response.StatusMessage =
                i > 0
                ? "Order Placed"
                : "Order Failed";

            return response;
        }

        // =========================
        // ORDER LIST
        // =========================
        public Response OrderList(
            Users users,
            SqlConnection connection)
        {
            Response response = new Response();

            List<Orders> list =
                new List<Orders>();

            SqlDataAdapter da =
                new SqlDataAdapter("sp_OrderList", connection);

            da.SelectCommand.CommandType =
                CommandType.StoredProcedure;

            da.SelectCommand.Parameters.AddWithValue(
                "@Type", users.Type);

            da.SelectCommand.Parameters.AddWithValue(
                "@ID", users.Id);

            DataTable dt = new DataTable();

            da.Fill(dt);

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                Orders order = new Orders();

                order.Id =
                    Convert.ToInt32(dt.Rows[i]["ID"]);

                order.OrderNo =
                    dt.Rows[i]["OrderNo"]?.ToString();

                order.OrderTotal =
                    Convert.ToDecimal(dt.Rows[i]["OrderTotal"]);

                order.OrderStatus =
                    dt.Rows[i]["OrderStatus"]?.ToString();

                list.Add(order);
            }

            response.StatusCode = 200;

            response.StatusMessage =
                list.Count > 0
                ? "Orders Found"
                : "No Orders Found";

            response.ListOrders = list;

            return response;
        }

        // =========================
        // ADD UPDATE MEDICINE
        // =========================
        public Response AddUpdateMedicine(
            Medicines medicines,
            SqlConnection connection)
        {
            Response response = new Response();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_addUpdateMedicine",
                    connection);

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@Name", medicines.Name);

            cmd.Parameters.AddWithValue(
                "@Manufacturer", medicines.Manufacturer);

            cmd.Parameters.AddWithValue(
                "@UnitPrice", medicines.UnitPrice);

            cmd.Parameters.AddWithValue(
                "@Discount", medicines.Discount);

            cmd.Parameters.AddWithValue(
                "@Quantity", medicines.Quantity);

            cmd.Parameters.AddWithValue(
                "@EXPDATE", medicines.ExpDate);

            cmd.Parameters.AddWithValue(
                "@IMAGEURL", medicines.ImageUrl);

            cmd.Parameters.AddWithValue(
                "@STATUS", medicines.Status);

            cmd.Parameters.AddWithValue(
                "@Type", medicines.Type);

            connection.Open();

            int i = cmd.ExecuteNonQuery();

            connection.Close();

            response.StatusCode = i > 0 ? 200 : 100;

            response.StatusMessage =
                i > 0
                ? "Medicine Saved"
                : "Failed";

            return response;
        }

        // =========================
        // USER LIST
        // =========================
        public Response UserList(SqlConnection connection)
        {
            Response response = new Response();

            List<Users> list =
                new List<Users>();

            SqlDataAdapter da =
                new SqlDataAdapter(
                    "sp_userList",
                    connection);

            da.SelectCommand.CommandType =
                CommandType.StoredProcedure;

            DataTable dt = new DataTable();

            da.Fill(dt);

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                Users user = new Users();

                user.Id =
                    Convert.ToInt32(dt.Rows[i]["ID"]);

                user.FirstName =
                    dt.Rows[i]["FirstName"]?.ToString();

                user.LastName =
                    dt.Rows[i]["LastName"]?.ToString();

                user.Email =
                    dt.Rows[i]["Email"]?.ToString();

                user.Type =
                    dt.Rows[i]["Type"]?.ToString();

                user.Fund =
                    Convert.ToDecimal(dt.Rows[i]["Fund"]);

                list.Add(user);
            }

            response.StatusCode = 200;

            response.StatusMessage =
                list.Count > 0
                ? "Users Found"
                : "No Users Found";

            response.ListUsers = list;

            return response;
        }
    }
}