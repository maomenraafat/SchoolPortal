# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["SchoolPortal.GradesMvc.csproj", "./"]
RUN dotnet restore "SchoolPortal.GradesMvc.csproj"

COPY . .
RUN dotnet publish "SchoolPortal.GradesMvc.csproj" -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "SchoolPortal.GradesMvc.dll"]