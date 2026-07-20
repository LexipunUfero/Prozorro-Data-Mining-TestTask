namespace ProzzoroDataMining.Data.models.response;

public class Result<T>
{
    public bool IsSuccess { get; set; }
    public T? Data { get; set; }
    public string? ErrorMessage { get; set; }
    
    private  Result(bool isSuccess, T? data, string? errorMessage)
    {
        IsSuccess = isSuccess;
        Data = data;
        ErrorMessage = errorMessage;
    }

    public static Result<T> Success(T data)
    {
        return new Result<T>(true,data,null);
    }

    public static Result<T> Fail(string errorMessage)
    {
        return new Result<T>(false,default,errorMessage);
    }
}