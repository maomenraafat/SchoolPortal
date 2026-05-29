namespace SchoolPortal.GradesMvc.Services;

public class GradeOperationResult
{
    public bool Succeeded { get; private set; }
    public string? ErrorMessage { get; private set; }

    public static GradeOperationResult Success()
    {
        return new GradeOperationResult
        {
            Succeeded = true
        };
    }

    public static GradeOperationResult Failure(string errorMessage)
    {
        return new GradeOperationResult
        {
            Succeeded = false,
            ErrorMessage = errorMessage
        };
    }
}