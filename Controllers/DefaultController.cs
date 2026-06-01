using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Prishusoft_Api.Dal;
using Prishusoft_Api.Entity;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Prishusoft_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DefaultController : ControllerBase
    {
        JsonResponse _response = new JsonResponse();
        private readonly Dal_Default _dal_Default;
        private readonly IConfiguration _configuration;
        public DefaultController(Dal_Default dal_Default, IConfiguration configuration)
        {
            _dal_Default = dal_Default;
            _configuration = configuration;
        }

        [Authorize]
        [HttpGet]
        [Route("getall")]
        public IActionResult getall()
        {
            try
            {

                DataSet dataSet = new DataSet();
                dataSet = _dal_Default.GetAll();
                DataTable dt = new DataTable();
                dt = dataSet.Tables[0];
                var lst1 = JsonConvert.SerializeObject(dt, Newtonsoft.Json.Formatting.Indented);

                if (dataSet != null)
                {
                    _response.IsSucess = true;
                    _response.Message = "";
                    _response.ResponseData = lst1;

                }
            }
            catch (Exception ex)
            {

            }
            return Ok(System.Text.Json.JsonSerializer.Serialize(_response));
        }

        [Authorize]
        [HttpPost]
        [Route("getbyid")]
        public IActionResult getbyid(En_getparameter id)
        {
            try
            {
                En_Default getent = new En_Default();

                getent = _dal_Default.GetById(Convert.ToInt32(id.Param1));
                if (getent != null)
                {
                    _response.Message = "sucess";
                    _response.ResponseData = getent;
                    _response.IsSucess = true;
                }
                else
                {
                    return StatusCode(500, new { IsSucess = false, Message = "Record Could not be found !" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSucess = false, Message = ex.Message });
            }
            return Ok(System.Text.Json.JsonSerializer.Serialize(_response));
        }

        [Authorize]
        [HttpPost]
        [Route("loaddropdown")]
        public IActionResult loaddropdown(En_getparameter dropdown)
        {
            try
            {

                DataSet dataSet = new DataSet();
                dataSet = _dal_Default.Loaddropdown(Convert.ToInt32(dropdown.Param1), Convert.ToInt32(dropdown.Param2));
                DataTable dt = new DataTable();
                dt = dataSet.Tables[0];
                var lst1 = JsonConvert.SerializeObject(dt, Newtonsoft.Json.Formatting.Indented);

                if (dataSet != null)
                {
                    _response.IsSucess = true;
                    _response.Message = "";
                    _response.ResponseData = lst1;

                }
            }
            catch (Exception ex)
            {

            }
            return Ok(System.Text.Json.JsonSerializer.Serialize(_response));
        }

        [Authorize]
        [HttpPost]
        [Route("Insertupdate")]
        public IActionResult Insertupdate([FromForm] En_Default objen)
        {
            try
            {
                int lst = _dal_Default.InsertUpdate(objen);

                if (lst > 0)
                {
                    _response.Message = "Record save successfully !";
                    _response.IsSucess = true;
                    _response.ResponseData = lst;
                }
                else
                {
                    _response.Message = "There was an error !";
                    _response.IsSucess = false;
                }
            }
            catch (Exception ex)
            {
                _response.Message = ex.Message;
                _response.IsSucess = false;
            }

            return Ok(_response);
        }

        [Authorize]
        [HttpPost]
        [Route("delete")]
        public ActionResult delete(En_getparameter id)
        {

            try
            {
                int lst = _dal_Default.Delete(Convert.ToInt32(id.Param1));
                if (lst > 0)
                {
                    _response.Message = "Record Deleted Successfully !";
                    _response.IsSucess = true;
                    _response.ResponseData = lst;
                }
                else
                {
                    _response.Message = "Record Could not be deleted !";
                    _response.IsSucess = true;
                    _response.ResponseData = lst;

                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSucess = false, Message = ex.Message });
            }
            return Ok(System.Text.Json.JsonSerializer.Serialize(_response));
        }

        [HttpPost]
        [Route("login")]
        public IActionResult Login(En_Login objen)
        {
            try
            {
                DataTable dt = _dal_Default.LoginCheck(objen);

                if (dt.Rows.Count > 0)
                {
                    var claims = new[]
                    {
                        new Claim(JwtRegisteredClaimNames.Sub,_configuration["Jwt:Subject"]),

                        new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),

                        new Claim("Username",objen.Username)
            };

                    var key =new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

                    var signIn = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

                    var token = new JwtSecurityToken(_configuration["Jwt:Issuer"],
                                    _configuration["Jwt:Audience"],
                                    claims,
                                    expires: DateTime.UtcNow.AddHours(2),
                                    signingCredentials: signIn);

                    return Ok(new
                    {
                        IsSucess = true,
                        Token = new JwtSecurityTokenHandler().WriteToken(token)
                    });
                }
                else
                {
                    return Ok(new
                    {
                        IsSucess = false,
                        Message = "Invalid Username or Password"
                    });
                }
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    IsSucess = false,
                    Message = ex.Message
                });
            }
        }
    }
}
