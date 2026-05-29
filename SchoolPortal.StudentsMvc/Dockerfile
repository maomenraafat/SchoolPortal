# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["SchoolPortal.StudentsMvc.csproj", "./"]
RUN dotnet restore "SchoolPortal.StudentsMvc.csproj"

COPY . .
RUN dotnet publish "SchoolPortal.StudentsMvc.csproj" -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "SchoolPortal.StudentsMvc.dll"]