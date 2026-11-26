namespace DogCenterAdvanced.Common;

public static class ValidationConstants
{
    public const int ShortTextMaxLength = 50;
    public const int StandardTextMaxLength = 100;
    public const int LongTextMaxLength = 1000;
    public const string PhoneNumberPattern = @"^\+?[0-9]+$";
    public const int PhoneNumberMaxLength = 20;
    public const string MicrochipIdPattern = @"^[0-9]{15}$";
    public const string MinimumServicePrice = "0.01";
    public const string MaximumServicePrice = "99999.99";
    public const int MinimumServiceDuration = 15;
    public const int MaximumServiceDuration = 480;
    public const int MinimumSessionCapacity = 1;
    public const int MaximumSessionCapacity = 30;
}