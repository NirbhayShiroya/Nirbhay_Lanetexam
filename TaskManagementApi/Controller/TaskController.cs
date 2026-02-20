using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Security.Claims;
using TaskManagementApi.Model;

[Authorize]
[ApiController]
[Route("api/task")]
public class TaskController : ControllerBase
{
    private readonly DbService _db;

    public TaskController(DbService db)
    {
        _db = db;
    }

    [HttpPost]
    public IActionResult Create(TaskItem task)
    {
        var userId =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (userId == null)
            return Unauthorized();

        using var con = _db.GetConnection();
        con.Open();

        string sql = @"
        INSERT INTO tasks
        (title,description,status,created_by,assigned_to)
        VALUES(@t,@d,@s,@c,@a)";

        using var cmd = new NpgsqlCommand(sql, con);

        cmd.Parameters.AddWithValue("@t", task.Title);
        cmd.Parameters.AddWithValue("@d", task.Description);
        cmd.Parameters.AddWithValue("@s", task.Status);
        cmd.Parameters.AddWithValue("@c", int.Parse(userId));
        cmd.Parameters.AddWithValue("@a", task.AssignedTo);

        cmd.ExecuteNonQuery();

        return Ok("Task Created");
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var list = new List<TaskItem>();

        using var con = _db.GetConnection();
        con.Open();

        string sql = @"
        SELECT 
            t.id,
            t.title,
            t.description,
            t.status,
            t.created_by,
            t.assigned_to,
            u.id,
            u.username,
            u.email
        FROM tasks t
        LEFT JOIN users u
            ON t.assigned_to = u.id";

        using var cmd = new NpgsqlCommand(sql, con);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new TaskItem
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Description = reader.GetString(2),
                Status = reader.GetString(3),
                CreatedBy = reader.GetInt32(4),
                AssignedTo = reader.GetInt32(5),

                AssignedUser = reader.IsDBNull(6)
                    ? null
                    : new User
                    {
                        Id = reader.GetInt32(6),
                        Username = reader.GetString(7),
                        Email = reader.GetString(8)
                    }
            });
        }

        return Ok(list);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        using var con = _db.GetConnection();
        con.Open();

        string sql = "DELETE FROM tasks WHERE id=@id";

        using var cmd = new NpgsqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@id", id);

        cmd.ExecuteNonQuery();

        return Ok("Task Deleted");
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, TaskItem task)
    {
        using var con = _db.GetConnection();
        con.Open();

        string sql = @"
        UPDATE tasks
        SET title=@t,
            description=@d,
            status=@s,
            assigned_to=@a
        WHERE id=@id";

        using var cmd = new NpgsqlCommand(sql, con);

        cmd.Parameters.AddWithValue("@t", task.Title);
        cmd.Parameters.AddWithValue("@d", task.Description);
        cmd.Parameters.AddWithValue("@s", task.Status);
        cmd.Parameters.AddWithValue("@a", task.AssignedTo);
        cmd.Parameters.AddWithValue("@id", id);

        cmd.ExecuteNonQuery();

        return Ok("Task Updated");
    }
}