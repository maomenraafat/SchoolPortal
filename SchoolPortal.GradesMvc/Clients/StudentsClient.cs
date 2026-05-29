using System.Net;
using SchoolPortal.GradesMvc.Dtos;

namespace SchoolPortal.GradesMvc.Clients;

public class StudentsClient : IStudentsClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<StudentsClient> _logger;

    public StudentsClient(HttpClient httpClient, ILogger<StudentsClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<IReadOnlyList<StudentDto>> GetAllStudentsAsync()
    {
        try
        {
            var students = await _httpClient.GetFromJsonAsync<List<StudentDto>>("/Students/GetAll");

            return students ?? new List<StudentDto>();
        }
        catch (HttpRequestException exception)
        {
            _logger.LogWarning(exception, "Could not fetch students from StudentsMvc.");
            return new List<StudentDto>();
        }
        catch (TaskCanceledException exception)
        {
            _logger.LogWarning(exception, "StudentsMvc request timed out.");
            return new List<StudentDto>();
        }
    }

    public async Task<StudentDto?> GetStudentByIdAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/Students/GetById/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<StudentDto>();
        }
        catch (HttpRequestException exception)
        {
            _logger.LogWarning(exception, "Could not fetch student with ID {StudentId} from StudentsMvc.", id);
            return null;
        }
        catch (TaskCanceledException exception)
        {
            _logger.LogWarning(exception, "StudentsMvc request timed out for student ID {StudentId}.", id);
            return null;
        }
    }
}