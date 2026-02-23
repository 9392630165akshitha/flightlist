cd MovieList

dotnet tool install --global dotnet-ef --version 10.0.0
dotnet tool update --global dotnet-ef

# install sqlite3

###### Add SQLite provider (match your 10.0.3 version)
dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version 10.0.3



# Update EF Core SQLite
dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version 10.0.0

# Update EF Core Design (for migrations)
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.0



# Update Database Migrations
dotnet ef migrations remove
rm FlightList.sqlite
dotnet ef migrations add InitialCreate
dotnet ef database update

# Clean project
dotnet clean

# Fix Certificate
dotnet dev-certs https --trust

# Build project
dotnet build

# Run Project 
dotnet run



