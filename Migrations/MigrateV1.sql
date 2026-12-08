CREATE DATABASE football_league_exam_db;

CREATE TABLE teams
(
    id           SERIAL PRIMARY KEY,
    name         VARCHAR(100) NOT NULL UNIQUE,
    city         VARCHAR(50)  NOT NULL,
    founded_year INT          NOT NULL,
    coach        VARCHAR(100) NOT NULL,
    created_at   TIMESTAMP DEFAULT NOW()
);

CREATE TABLE matches
(
    id           SERIAL PRIMARY KEY,
    home_team_id INT  NOT NULL REFERENCES teams (id) ON DELETE RESTRICT,
    away_team_id INT  NOT NULL REFERENCES teams (id) ON DELETE RESTRICT,
    home_goals   INT  NOT NULL CHECK ( home_goals >= 0 ),
    away_goals   INT  NOT NULL CHECK ( home_goals >= 0 ),
    match_date   DATE NOT NULL,
    stadium      VARCHAR(100),
    created_at   TIMESTAMP DEFAULT NOW(),
    CHECK ( home_team_id != away_team_id ),
    UNIQUE (home_team_id, away_team_id, match_date)
);