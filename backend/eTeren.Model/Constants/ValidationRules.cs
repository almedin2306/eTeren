namespace eTeren.Model.Constants;

// Formats, limits and messages shared by the requests and by the database column lengths.
public static class ValidationRules
{
    public const int NameMaxLength = 50;
    public const int EmailMaxLength = 100;

    public const int ReferenceNameMaxLength = 100;
    public const string ReferenceNameMessage = "Enter a name of 1 to 100 characters.";

    public const int ImageMaxMegabytes = 10;
    public const int ImageMaxBytes = ImageMaxMegabytes * 1024 * 1024;
    public const string ImageMessage = "Choose a JPG or PNG image of at most 10 MB.";

    public const int SpeciesMaxImages = 10;
    public const int SpeciesNameMaxLength = 150;
    public const string ScientificNameMessage = "Enter a scientific name of 1 to 150 characters, for example Saga pedo.";
    public const int DescriptionMaxLength = 2000;

    public const int SearchMaxLength = 100;

    public const double LatitudeMin = -90;
    public const double LatitudeMax = 90;
    public const double LongitudeMin = -180;
    public const double LongitudeMax = 180;

    public const int UsernameMaxLength = 50;
    public const string UsernamePattern = @"^[A-Za-z0-9._\-]{3,50}$";
    public const string UsernameMessage = "Enter 3 to 50 characters: letters, digits, dot, dash or underscore.";

    public const string EmailPattern = @"^[A-Za-z0-9_%+\-]+(\.[A-Za-z0-9_%+\-]+)*@[A-Za-z0-9\-]+(\.[A-Za-z0-9\-]+)+$";
    public const string EmailMessage = "Enter an e-mail address in the format name@example.com.";

    public const string PhonePattern = @"^\+?[0-9]{8,15}$";
    public const string PhoneMessage = "Enter a phone number of 8 to 15 digits without spaces, for example +38761123456.";

    public const string PasswordPattern = @"^(?=.*\p{L})(?=.*[0-9]).{8,50}$";
    public const string PasswordMessage = "Enter 8 to 50 characters with at least one letter and one digit.";
    public const int PasswordMaxBytes = 72;
    public const string PasswordMaxBytesMessage = "Enter a shorter password; letters such as š, č and ž count as two characters, up to 72 in total.";
    public const string PasswordConfirmationMessage = "The password and the confirmation do not match.";
}
