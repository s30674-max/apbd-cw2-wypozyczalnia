namespace EquipmentRental.Common;

/// <summary>
/// Jawny wynik operacji biznesowej. Przewidywalne porażki (brak sprzętu, przekroczony limit)
/// nie są wyjątkami – to normalna część działania systemu, więc serwis zwraca Result.
/// Wyjątki zostają dla błędów programisty i złamanych niezmienników w modelu.
/// </summary>
public class Result
{
    protected Result(bool isSuccess, string? error)
    {
        IsSuccess = isSuccess;
        Error = error ?? string.Empty;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public string Error { get; }

    public static Result Success() => new(true, null);
    public static Result Failure(string error) => new(false, error);

    public static Result<T> Success<T>(T value) => Result<T>.Ok(value);
    public static Result<T> Failure<T>(string error) => Result<T>.Fail(error);
}

public sealed class Result<T> : Result
{
    private readonly T? _value;

    private Result(bool isSuccess, T? value, string? error) : base(isSuccess, error)
    {
        _value = value;
    }

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException($"Brak wartości – operacja zakończyła się błędem: {Error}");

    internal static Result<T> Ok(T value) => new(true, value, null);
    internal static Result<T> Fail(string error) => new(false, default, error);
}
