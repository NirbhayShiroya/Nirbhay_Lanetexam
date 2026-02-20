using Microsoft.AspNetCore.Mvc;
using Npgsql;
using TaskManagementApi.Model;
using TaskManagementApi.Services;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly DbService _db;
    private readonly JwtService _jwt;

    public AuthController(DbService db, JwtService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    [HttpPost("register")]
    public IActionResult Register(RegisterModel model)
    {
        using var con = _db.GetConnection();
        con.Open();

        string sql =
        "INSERT INTO users(username,email,password) VALUES(@u,@e,@p)";

        using var cmd = new NpgsqlCommand(sql, con);

        cmd.Parameters.AddWithValue("@u", model.Username);
        cmd.Parameters.AddWithValue("@e", model.Email);
        cmd.Parameters.AddWithValue("@p",
            BCrypt.Net.BCrypt.HashPassword(model.Password));

        cmd.ExecuteNonQuery();

        return Ok("Registered");
    }

    [HttpPost("login")]
    public IActionResult Login(LoginModel model)
    {
        using var con = _db.GetConnection();
        con.Open();

        string sql = "SELECT * FROM users WHERE email=@e";

        using var cmd = new NpgsqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@e", model.Email);

        using var reader = cmd.ExecuteReader();

        if (!reader.Read())
            return Unauthorized();

        var user = new User
        {
            Id = reader.GetInt32(0),
            Username = reader.GetString(1),
            Email = reader.GetString(2),
            PasswordHash = reader.GetString(3)
        };

        if (!BCrypt.Net.BCrypt.Verify(
            model.Password,
            user.PasswordHash))
            return Unauthorized();

        var token = _jwt.GenerateToken(user);

        return Ok(new { token });
    }
}