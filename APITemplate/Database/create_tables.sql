CREATE TABLE UserData (
    Id int PRIMARY KEY,
    FirstName nvarchar(100),
    LastName nvarchar(100),
    Email nvarchar(200),
    Password nvarchar(100),
    City nvarchar(100),
    State nvarchar(100),
    Latitude decimal(9,6),
    Longitude decimal(9,6)
);

CREATE TABLE UserWeather (
    Id int PRIMARY KEY IDENTITY(1,1),
    FirstName nvarchar(100),
    LastName nvarchar(100),
    City nvarchar(100),
    State nvarchar(100),
    Latitude decimal(9,6),
    Longitude decimal(9,6),
    Temperature decimal(5,2),
    WeatherDescription nvarchar(200),
    WeatherMain nvarchar(100),
    RequestDate datetime,
    UserDataId int NOT NULL FOREIGN KEY REFERENCES UserData(Id) ON DELETE CASCADE
);
