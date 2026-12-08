using Exam.DTOs;
using Exam.Entities;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

const string connectionString = "Host=localhost;Port=5432;Database=football_league_exam_db;Username=postgres;Password=postgres";

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapSwagger();
    app.MapSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/api/teams", (string? city) =>
{
    List<Team> teams = [];
    using NpgsqlConnection connection = new(connectionString);
    connection.Open();
    NpgsqlCommand command = connection.CreateCommand();
    command.CommandText = "SELECT * FROM teams WHERE city ILIKE @city";
    command.Parameters.AddWithValue("@city", $"%{city}%");

    NpgsqlDataReader reader = command.ExecuteReader();
    while (reader.Read())
    {
        Team team = new()
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            City = reader.GetString(2),
            FoundedYear = reader.GetInt32(3),
            Coach = reader.GetString(4),
            CreatedAt = reader.GetDateTime(5),
        };

        teams.Add(team);
    }

    return Results.Ok(teams);
});

app.MapGet("/api/teams/{id}", (int id) =>
{
    using NpgsqlConnection connection = new(connectionString);
    connection.Open();
    NpgsqlCommand command = connection.CreateCommand();
    command.CommandText = "SELECT * FROM teams WHERE id = @id";
    command.Parameters.AddWithValue("@id", id);

    NpgsqlDataReader reader = command.ExecuteReader();

    if (reader.Read())
    {
        Team team = new()
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            City = reader.GetString(2),
            FoundedYear = reader.GetInt32(3),
            Coach = reader.GetString(4),
            CreatedAt = reader.GetDateTime(5),
        };

        return Results.Ok(team);
    }

    return Results.NotFound();
});

app.MapPost("/api/teams", (Team team) =>
{
    using NpgsqlConnection connection = new(connectionString);
    connection.Open();
    NpgsqlCommand command = connection.CreateCommand();
    command.CommandText = """
    INSERT INTO teams(name, city, founded_year, coach)
    VALUES(@name, @city, @founded_year, @coach);
    """;
    command.Parameters.AddWithValue("@name", team.Name);
    command.Parameters.AddWithValue("@city", team.City);
    command.Parameters.AddWithValue("@founded_year", team.FoundedYear);
    command.Parameters.AddWithValue("@coach", team.Coach);

    int n = command.ExecuteNonQuery();

    if (n == 0) return Results.BadRequest();

    return Results.Created();
});

app.MapPut("/api/teams/{id}", (int id, Team team) =>
{
    using NpgsqlConnection connection = new(connectionString);
    connection.Open();
    NpgsqlCommand command = connection.CreateCommand();
    command.CommandText = """
    UPDATE teams
    SET name = @name, city = @city, founded_year = @founded_year, coach = @coach
    WHERE id = @id;
    """;
    command.Parameters.AddWithValue("@name", team.Name);
    command.Parameters.AddWithValue("@city", team.City);
    command.Parameters.AddWithValue("@founded_year", team.FoundedYear);
    command.Parameters.AddWithValue("@coach", team.Coach);
    command.Parameters.AddWithValue("@id", id);

    int n = command.ExecuteNonQuery();

    if (n == 0) return Results.NotFound();

    return Results.Ok(team);
});

app.MapDelete("/api/teams/{id}", (int id) =>
{
    using NpgsqlConnection connection = new(connectionString);
    connection.Open();
    NpgsqlCommand command = connection.CreateCommand();
    command.CommandText = "DELETE FROM teams WHERE id = @id;";
    command.Parameters.AddWithValue("@id", id);

    int n = command.ExecuteNonQuery();

    if (n == 0) return Results.NotFound();

    return Results.Ok();
});

app.MapGet("/api/matches", (int? teamId) =>
{
    List<GetMatches> matches = [];
    using NpgsqlConnection connection = new(connectionString);
    connection.Open();
    NpgsqlCommand command = connection.CreateCommand();
    command.CommandText = """
    SELECT m.id,
       m.home_team_id,
       m.away_team_id,
       m.home_goals,
       m.away_goals,
       m.match_date,
       m.stadium,
       m.created_at,
       th.name,
       ta.name
    FROM matches m
         JOIN teams th On m.home_team_id = th.id
         JOIN teams ta on m.away_team_id = ta.id
    """;

    if (teamId is not null)
    {
        command.CommandText += " WHERE home_team_id = @team_id OR away_team_id = @team_id";
        command.Parameters.AddWithValue("@team_id", teamId);
    }

    NpgsqlDataReader reader = command.ExecuteReader();
    while (reader.Read())
    {
        GetMatches match = new()
        {
            Id = reader.GetInt32(0),
            HomeTeamId = reader.GetInt32(1),
            AwayTeamId = reader.GetInt32(2),
            HomeGoals = reader.GetInt32(3),
            AwayGoals = reader.GetInt32(4),
            MatchDate = DateOnly.FromDateTime(reader.GetDateTime(5)),
            Staduim = reader.GetString(6),
            CreatedAt = reader.GetDateTime(7),
            HomeTeamName = reader.GetString(8),
            AwayTeamName = reader.GetString(9),
        };

        matches.Add(match);
    }

    return Results.Ok(matches);
});

app.MapGet("/api/matches/{id}", (int id) =>
{
    using NpgsqlConnection connection = new(connectionString);
    connection.Open();
    NpgsqlCommand command = connection.CreateCommand();
    command.CommandText = "SELECT * FROM matches WHERE id = @id";
    command.Parameters.AddWithValue("@id", id);

    NpgsqlDataReader reader = command.ExecuteReader();
    if (reader.Read())
    {
        Match match = new()
        {
            Id = reader.GetInt32(0),
            HomeTeamId = reader.GetInt32(1),
            AwayTeamId = reader.GetInt32(2),
            HomeGoals = reader.GetInt32(3),
            AwayGoals = reader.GetInt32(4),
            MatchDate = DateOnly.FromDateTime(reader.GetDateTime(5)),
            Staduim = reader.GetString(6),
            CreatedAt = reader.GetDateTime(7)
        };

        return Results.Ok(match);

    }

    return Results.NotFound();
});

app.MapPost("/api/matches", (Match match) =>
{
    using NpgsqlConnection connection = new(connectionString);
    connection.Open();
    NpgsqlCommand command = connection.CreateCommand();
    command.CommandText = """
    INSERT INTO matches(home_team_id, away_team_id, home_goals, away_goals, match_date, stadium)
    VALUES(@home_team_id, @away_team_id, @home_goals, @away_goals, @match_date, @stadium);
    """;
    command.Parameters.AddWithValue("@home_team_id", match.HomeTeamId);
    command.Parameters.AddWithValue("@away_team_id", match.AwayTeamId);
    command.Parameters.AddWithValue("@home_goals", match.HomeGoals);
    command.Parameters.AddWithValue("@away_goals", match.AwayGoals);
    command.Parameters.AddWithValue("@match_date", match.MatchDate);
    command.Parameters.AddWithValue("@stadium", match.Staduim);

    int n = command.ExecuteNonQuery();

    if (n == 0) return Results.BadRequest();

    return Results.Created();
});

app.MapPut("/api/matches/{id}", (int id, Match match) =>
{
    using NpgsqlConnection connection = new(connectionString);
    connection.Open();
    NpgsqlCommand command = connection.CreateCommand();
    command.CommandText = """
    UPDATE matches
    SET home_team_id = @home_team_id, away_team_id = @away_team_id, home_goals = @home_goals, away_goals = @away_goals, match_date = @match_date, stadium = @stadium
    WHERE id = @id;
    """;
    command.Parameters.AddWithValue("@home_team_id", match.HomeTeamId);
    command.Parameters.AddWithValue("@away_team_id", match.AwayTeamId);
    command.Parameters.AddWithValue("@home_goals", match.HomeGoals);
    command.Parameters.AddWithValue("@away_goals", match.AwayGoals);
    command.Parameters.AddWithValue("@match_date", match.MatchDate);
    command.Parameters.AddWithValue("@stadium", match.Staduim);
    command.Parameters.AddWithValue("@id", id);

    int n = command.ExecuteNonQuery();

    if (n == 0) return Results.BadRequest();

    return Results.Ok(match);
});

app.MapDelete("/api/matches/{id}", (int id) =>
{
    using NpgsqlConnection connection = new(connectionString);
    connection.Open();
    NpgsqlCommand command = connection.CreateCommand();
    command.CommandText = "DELETE FROM matches WHERE id = @id;";
    command.Parameters.AddWithValue("@id", id);

    int n = command.ExecuteNonQuery();

    if (n == 0) return Results.NotFound();

    return Results.Ok();
});

app.Run();