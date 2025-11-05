using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FoodSupplyApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class InformationController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        public InformationController(IConfiguration configuration)
        {
            _configuration = configuration;     
        }
        public class RequestModel
        {
            [Required]
            public string password { get; set; }

            // Add properties for insert operation
            public int Card_id { get; set; }
            public int Item_id { get; set; }
            public string Item_qty { get; set; }
             public string Item_name { get; set; }
        }
        public class SelectByIdModel
        {
            [Required]
            public string password { get; set; }
            public int Card_id { get; set; }
        }
        public class AppReasonModel
        {
            public string password { get; set; }
            public int Card_id { get; set; }
            public int Item_id { get; set; }
            public string Item_qty { get; set; }
             public string Item_name { get; set; }


        }
        public class UpdateModel
        {
            [Required]
            public string password { get; set; }

            // Properties for update operation
            public int Card_id { get; set; }
            public int Item_id { get; set; }
            public string New_Item_qty { get; set; }
            public string Item_name { get; set; }

        }
        public class DeleteModel
        {
            [Required]
            public string password { get; set; }

            // Properties for delete operation
            public int Card_id { get; set; }
            public int Item_id { get; set; }
        }
        public class UserRequestModel
        {
            [Required]
            public string Email { get; set; }
            [Required]
            public string UserName { get; set; }
            [Required]
            public string Password { get; set; }
        }
        public class LoginRequestModel
        {
            [Required]
            public string UserName { get; set; }
            [Required]
            public string Password { get; set; }
        }

        [HttpPost("InsertUser")] // Use for inserting a new user
        public IActionResult InsertUser([FromBody] UserRequestModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                string con = _configuration.GetConnectionString("MyDbConApi");

                using (SqlConnection conn = new SqlConnection(con))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("InsertUsers", conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    // Set parameters for the stored procedure
                    cmd.Parameters.AddWithValue("@Email", model.Email);
                    cmd.Parameters.AddWithValue("@UserName", model.UserName);
                    cmd.Parameters.AddWithValue("@Password", model.Password);

                    // Add output parameter for row count
                    SqlParameter rowCountParameter = new SqlParameter("@RowCount", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(rowCountParameter);

                    cmd.ExecuteNonQuery(); // Execute the stored procedure

                    // Retrieve the value of the output parameter after executing the stored procedure
                    int rowCount = Convert.ToInt32(cmd.Parameters["@RowCount"].Value);

                    // Check the row count and return the appropriate message
                    if (rowCount > 0)
                    {
                        var response = new
                        {
                            status = new { error = "1", msg = "Success" }
                        };
                        return Ok(response);
                    }
                    else
                    {
                        var response = new
                        {
                            status = new { error = "0", msg = "Failed" }
                        };
                        return Ok(response);
                    }
                }
            }
            catch (Exception ew)
            {
                var response = new
                {
                    status = new { error = "0", msg = ew.Message }
                };
                return Ok(response);
            }
        }

        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginRequestModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                string con = _configuration.GetConnectionString("MyDbConApi");

                using (SqlConnection conn = new SqlConnection(con))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE UserName = @UserName AND Password = @Password", conn);
                    cmd.Parameters.AddWithValue("@UserName", model.UserName);
                    cmd.Parameters.AddWithValue("@Password", model.Password);

                    int count = (int)cmd.ExecuteScalar();

                    if (count > 0)
                    {
                        var response = new
                        {
                            status = new { error = "1", msg = "Login successful" }
                        };
                        return Ok(response);
                    }
                    else
                    {
                        var response = new
                        {
                            status = new { error = "0", msg = "Invalid credentials" }
                        };
                        return Ok(response);
                    }
                }
            }
            catch (Exception ex)
            {
                var response = new
                {
                    status = new { error = "0", msg = ex.Message }
                };
                return Ok(response);
            }
        }

        [HttpPost("SelectAll")] // use for select all
        public IActionResult Post([FromBody] object jsonData)
        {

            try
            {

                AppReasonModel model = JsonConvert.DeserializeObject<AppReasonModel>(jsonData.ToString());
                string password = model?.password;




                if (string.IsNullOrEmpty(password))

                {

                    var response = new
                    {
                        status = new { error = "0", msg = "Password cannot be empty" },
                        infoResult = new { infoList = new List<AppReasonModel>() }
                    };
                    return Ok(response);
                }
                else if (!password.Equals("Food"))
                {
                    var response = new
                    {
                        status = new { error = "0", msg = "Password Mismatch" },
                        infoResult = new { infoList = new List<AppReasonModel>() }
                    };
                    return Ok(response);
                }
                else
                {

                    string con = _configuration.GetConnectionString("MyDbConApi");

                    using (SqlConnection conn = new SqlConnection(con))
                    {
                        conn.Open();
                        SqlCommand cmd1 = new SqlCommand("SelectDetails", conn);

                        cmd1.CommandType = CommandType.StoredProcedure;
                        cmd1.CommandTimeout = 500;

                        SqlDataAdapter sda = new SqlDataAdapter(cmd1);
                        DataTable dt = new DataTable();
                        sda.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {

                            var JsonResult = JsonConvert.SerializeObject(dt);
                            List<AppReasonModel> infoList = ConvertToList<AppReasonModel>(dt);
                            var response = new
                            {
                                status = new { error = "1", msg = "Success" },
                                infoResult = new { infoList }
                            };
                            return Ok(response);
                        }
                        else
                        {
                            var response = new
                            {
                                status = new { error = "0", msg = "NoReason" },
                                infoResult = new { infoList = new List<AppReasonModel>() }
                            };
                            return Ok(dt);
                        }
                    }
                }
            }
            catch (Exception ew)
            {
                var response = new
                {
                    status = new { error = "0", msg = ew.Message },
                    infoResult = new { infoList = new List<AppReasonModel>() }
                };
                return Ok(response);
            }
        }
        
        [HttpPost("SelectById")]  // use for select by id
        public IActionResult SelectById([FromBody] SelectByIdModel model)
        {
            try
            {
                string password = model?.password;
                int Card_id = model.Card_id;

                if (string.IsNullOrEmpty(password) || !password.Equals("Food"))
                {
                    var response = new
                    {
                        status = new { error = "0", msg = string.IsNullOrEmpty(password) ? "Password cannot be empty" : "Password Mismatch" }
                    };
                    return Ok(response);
                }

                string con = _configuration.GetConnectionString("MyDbConApi");

                using (SqlConnection conn = new SqlConnection(con))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SelectDetailsByCardId", conn); 
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CardID", Card_id);

                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        var JsonResult = JsonConvert.SerializeObject(dt);
                        List<AppReasonModel> infoList = ConvertToList<AppReasonModel>(dt);
                        var response = new
                        {
                            status = new { error = "1", msg = "Success" },
                            infoResult = new { infoList }
                        };
                        return Ok(response);
                    }
                    else
                    {
                        var response = new
                        {
                            status = new { error = "0", msg = "No data found for the given Card ID" },
                            infoResult = new { infoList = new List<AppReasonModel>() }
                        };
                        return Ok(response);
                    }
                }
            }
            catch (Exception ex)
            {
                var response = new
                {
                    status = new { error = "0", msg = ex.Message },
                    infoResult = new { infoList = new List<AppReasonModel>() }
                };
                return Ok(response);
            }
        }
        [HttpPost("Insert")] // use for insert
        public IActionResult InsertById([FromBody] RequestModel model)
        {
            try
            {

                string password = model?.password;
                int Card_id = model.Card_id;
                int Item_id = model.Item_id;
                string Item_qty = model?.Item_qty;
                 string Item_name = model.Item_name;


                if (string.IsNullOrEmpty(password) || !password.Equals("Food"))
                {

                    var response = new
                    {
                        status = new { error = "0", msg = string.IsNullOrEmpty(password) ? "Password cannot be empty" : "Password Mismatch" }
                    };
                    return Ok(response);
                }


                string con = _configuration.GetConnectionString("MyDbConApi");

                using (SqlConnection conn = new SqlConnection(con))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("InsertDetails", conn);



                    cmd.CommandType = CommandType.StoredProcedure;

                    // Set parameters for the stored procedure
                    cmd.Parameters.AddWithValue("@CardID", Card_id);
                    cmd.Parameters.AddWithValue("@ItemID", Item_id);
                    cmd.Parameters.AddWithValue("@ItemQty", Item_qty);
                    cmd.Parameters.AddWithValue("@ItemName", Item_name);


                    // Add output parameter for row count
                    SqlParameter rowCountParameter = new SqlParameter("@RowCount", SqlDbType.Int);
                    rowCountParameter.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(rowCountParameter);

                    cmd.ExecuteNonQuery(); // Execute the stored procedure


                    // Retrieve the value of the output parameter after executing the stored procedure
                    int rowCount = Convert.ToInt32(cmd.Parameters["@RowCount"].Value);

                    // Check the row count and return the appropriate message
                    if (rowCount > 0)
                    {
                        var response = new
                        {
                            status = new { error = rowCount > 0 ? "1" : "0", msg = rowCount > 0 ? "Success" : "Failed" }
                        };
                        return Ok(response);
                    }
                    else
                    {
                        var response = new
                        {
                            status = new { error = "0", msg = "Failed" }
                        };
                        return Ok(response);
                    }

                }
            }
            catch (Exception ew)
            {
                var response = new
                {
                    status = new { error = "0", msg = ew.Message }
                };
                return Ok(response);
            }
        }
        [HttpPost("Update")]
        public IActionResult Update([FromBody] UpdateModel model)
        {
            try
            {
                string password = model?.password;
                int Card_id = model.Card_id;
                int Item_id = model.Item_id;
                string New_Item_qty = model.New_Item_qty;
                string Item_name = model.Item_name;

                if (string.IsNullOrEmpty(password) || !password.Equals("Food"))
                {
                    var response = new
                    {
                        status = new { error = "0", msg = string.IsNullOrEmpty(password) ? "Password cannot be empty" : "Password Mismatch" }
                    };
                    return Ok(response);
                }

                string con = _configuration.GetConnectionString("MyDbConApi");

                using (SqlConnection conn = new SqlConnection(con))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("UpdateDetails", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CardID", Card_id);
                    cmd.Parameters.AddWithValue("@ItemID", Item_id);
                    cmd.Parameters.AddWithValue("@NewItemQty", New_Item_qty);
                    cmd.Parameters.AddWithValue("@ItemName", Item_name);

                    SqlParameter rowCountParameter = new SqlParameter("@RowCount", SqlDbType.Int);
                    rowCountParameter.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(rowCountParameter);

                    cmd.ExecuteNonQuery();
                    int rowCount = Convert.ToInt32(cmd.Parameters["@RowCount"].Value);

                    if (rowCount > 0)
                    {
                        var response = new
                        {
                            status = new { error = "1", msg = "Success" }
                        };
                        return Ok(response);
                    }
                    else
                    {
                        var response = new
                        {
                            status = new { error = "0", msg = "Failed" }
                        };
                        return Ok(response);
                    }
                }
            }
            catch (Exception ew)
            {
                var response = new
                {
                    status = new { error = "0", msg = ew.Message }
                };
                return Ok(response);
            }
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] DeleteModel model)
        {
            try
            {
                string password = model?.password;
                int Card_id = model.Card_id;
                int Item_id = model.Item_id;

                if (string.IsNullOrEmpty(password) || !password.Equals("Food"))
                {
                    var response = new
                    {
                        status = new { error = "0", msg = string.IsNullOrEmpty(password) ? "Password cannot be empty" : "Password Mismatch" }
                    };
                    return Ok(response);
                }

                string con = _configuration.GetConnectionString("MyDbConApi");

                using (SqlConnection conn = new SqlConnection(con))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("DeleteDetails", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CardID", Card_id);
                    cmd.Parameters.AddWithValue("@ItemID", Item_id);

                    SqlParameter rowCountParameter = new SqlParameter("@RowCount", SqlDbType.Int);
                    rowCountParameter.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(rowCountParameter);

                    cmd.ExecuteNonQuery();

                    int rowCount = Convert.ToInt32(cmd.Parameters["@RowCount"].Value);

                    if (rowCount > 0)
                    {
                        var response = new
                        {
                            status = new { error = "1", msg = "Success" }
                        };
                        return Ok(response);
                    }
                    else
                    {
                        var response = new
                        {
                            status = new { error = "0", msg = "Failed" }
                        };
                        return Ok(response);
                    }
                }
            }
            catch (Exception ew)
            {
                var response = new
                {
                    status = new { error = "0", msg = ew.Message }
                };
                return Ok(response);
            }
        }
        public static List<T> ConvertToList<T>(DataTable dt)
        {
            var columnNames = dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName.ToLower()).ToList();
            var properties = typeof(T).GetProperties();
            return dt.AsEnumerable().Select(row => {
                var objT = Activator.CreateInstance<T>();
                foreach (var pro in properties)
                {
                    if (columnNames.Contains(pro.Name.ToLower()))
                    {
                        try
                        {
                            pro.SetValue(objT, row[pro.Name]);
                        }
                        catch (Exception ex) { }
                    }
                }
                return objT;
            }).ToList();
        }

    }

}