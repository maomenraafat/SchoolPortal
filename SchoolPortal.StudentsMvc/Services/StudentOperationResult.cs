namespace SchoolPortal.StudentsMvc.Services;

public class StudentOperationResult
{
    public bool Succeeded { get; private set; }
    public string? ErrorMessage { get; private set; }

    public static StudentOperationResult Success()
    {
        return new StudentOperationResult
        {
            Succeeded = true
        };
    }

    public static StudentOperationResult Failure(string errorMessage)
    {
        return new StudentOperationResult
        {
            Succeeded = false,
            ErrorMessage = errorMessage
        };
    }
}