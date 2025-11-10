using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;
using System.Text.Json;
using WebApiShop.Properties;

namespace WebApiShop.Controllers
{


    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        string _filePath = "..\\WebApiShop\\FileUsers.txt";
        // GET: api/<Users>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<Users>/5
        [HttpGet("{Id}")]
        public ActionResult<User> Get(int id)
        {

            using (StreamReader reader = System.IO.File.OpenText(_filePath))
            {
                string? currentUserInFile;
                while ((currentUserInFile = reader.ReadLine()) != null)
                {
                    User user = JsonSerializer.Deserialize<User>(currentUserInFile);
                    if (user.UserId == id)
                        return Ok(user);
                }
            }
            return NoContent();

        }

        // POST api/<Users>
        [HttpPost]
        public ActionResult<User> Post([FromBody] User user)
        {
            int numberOfUsers = System.IO.File.ReadLines(_filePath).Count();
            if (numberOfUsers > 0)
            {
                using (StreamReader reader = System.IO.File.OpenText(_filePath))
                {
                    string? currentUserInFile;
                    while ((currentUserInFile = reader.ReadLine()) != null)
                    {
                        User userFromFile = JsonSerializer.Deserialize<User>(currentUserInFile);
                        if (userFromFile.UserName == user.UserName && userFromFile.Password == user.Password)
                        {
                            return NoContent();
                        }

                    }
                }
            }
            user.UserId = numberOfUsers + 1;
            string userJson = JsonSerializer.Serialize(user);
            System.IO.File.AppendAllText(_filePath, userJson + Environment.NewLine);
            return CreatedAtAction(nameof(Get), new { Id = user.UserId }, user);
        }



        // POST api/<Users>
        [HttpPost("Login")]
        public ActionResult<User> Login([FromBody] User oldUser)
        {
            using (StreamReader reader = System.IO.File.OpenText(_filePath))
            {
                string? currentUserInFile;
                while ((currentUserInFile = reader.ReadLine()) != null)
                {
                    User userFromFile = JsonSerializer.Deserialize<User>(currentUserInFile);
                    if (oldUser.UserName == userFromFile.UserName && oldUser.Password == userFromFile.Password)
                        return CreatedAtAction(nameof(Get), new { Id = oldUser.UserId }, userFromFile);
                }
            }
            return NotFound();

        }

            [HttpPut("{Id}")]
        public void Put(int id, [FromBody] User userToUpdate)
        {
            string textToReplace = string.Empty;
            using (StreamReader reader = System.IO.File.OpenText(_filePath))
            {
                string currentUserInFile;
                while ((currentUserInFile = reader.ReadLine()) != null)
                {

                    User userFromFile = JsonSerializer.Deserialize<User>(currentUserInFile);
                    if (userFromFile.UserId == id)
                        textToReplace = currentUserInFile;
                }
            }

            if (textToReplace != string.Empty)
            {
                string text = System.IO.File.ReadAllText(_filePath);
                text = text.Replace(textToReplace, JsonSerializer.Serialize(userToUpdate));
                System.IO.File.WriteAllText(_filePath, text);
            }

        }

        // DELETE api/<Users>/5
        [HttpDelete("{Id}")]
        public void Delete(int id)
        {
        }
    }
}
