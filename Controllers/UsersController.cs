using System.Net.Mail;
using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private static readonly List<User> Users = new()
    {
        new() { Id = 1, FirstName = "Alice", LastName = "Jones", Email = "alice.jones@techhive.com", Department = "HR" },
        new() { Id = 2, FirstName = "Raj", LastName = "Patel", Email = "raj.patel@techhive.com", Department = "IT" }
    };

    private static int _nextId = 3;

    [HttpGet]
    public ActionResult<IEnumerable<User>> GetUsers()
    {
        try
        {
            return Ok(Users.ToList());
        }
        catch (Exception)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while retrieving users.");
        }
    }

    [HttpGet("throw")]
    public IActionResult ThrowException()
    {
        throw new InvalidOperationException("Intentional test exception.");
    }

    [HttpGet("{id:int}")]
    public ActionResult<User> GetUser(int id)
    {
        try
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            if (user is null)
            {
                return NotFound();
            }

            return Ok(user);
        }
        catch (Exception)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while retrieving the user.");
        }
    }

    [HttpPost]
    public ActionResult<User> CreateUser(User user)
    {
        try
        {
            if (user is null)
            {
                return BadRequest("User data is required.");
            }

            var validationResult = ValidateUser(user);
            if (validationResult is not null)
            {
                return validationResult;
            }

            if (Users.Any(existingUser => existingUser.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
            {
                return BadRequest("A user with that email already exists.");
            }

            user.Id = _nextId++;
            Users.Add(user);

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }
        catch (Exception)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while creating the user.");
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateUser(int id, User user)
    {
        try
        {
            if (user is null)
            {
                return BadRequest("User data is required.");
            }

            if (id != user.Id)
            {
                return BadRequest("The route ID does not match the user ID.");
            }

            var existingUser = Users.FirstOrDefault(u => u.Id == id);
            if (existingUser is null)
            {
                return NotFound();
            }

            var validationResult = ValidateUser(user);
            if (validationResult is not null)
            {
                return validationResult;
            }

            if (Users.Any(existing => existing.Id != id && existing.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
            {
                return BadRequest("A different user with that email already exists.");
            }

            existingUser.FirstName = user.FirstName.Trim();
            existingUser.LastName = user.LastName.Trim();
            existingUser.Email = user.Email.Trim();
            existingUser.Department = user.Department.Trim();

            return NoContent();
        }
        catch (Exception)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while updating the user.");
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteUser(int id)
    {
        try
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            if (user is null)
            {
                return NotFound();
            }

            Users.Remove(user);
            return NoContent();
        }
        catch (Exception)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while deleting the user.");
        }
    }

    private static ActionResult? ValidateUser(User user)
    {
        if (string.IsNullOrWhiteSpace(user.FirstName) ||
            string.IsNullOrWhiteSpace(user.LastName) ||
            string.IsNullOrWhiteSpace(user.Email) ||
            string.IsNullOrWhiteSpace(user.Department))
        {
            return new BadRequestObjectResult("All user fields are required.");
        }

        if (!IsValidEmail(user.Email))
        {
            return new BadRequestObjectResult("Email must be a valid email address.");
        }

        user.FirstName = user.FirstName.Trim();
        user.LastName = user.LastName.Trim();
        user.Email = user.Email.Trim();
        user.Department = user.Department.Trim();

        return null;
    }

    private static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        try
        {
            var mailAddress = new MailAddress(email);
            return mailAddress.Address == email.Trim();
        }
        catch
        {
            return false;
        }
    }
}
