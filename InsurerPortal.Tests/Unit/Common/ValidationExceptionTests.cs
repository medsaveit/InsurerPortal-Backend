using InsurerPortal.Application.Exceptions;

namespace InsurerPortal.Tests.Unit.Common;

public class ValidationExceptionTests
{
    [Fact]
    public void Single_field_error_is_exposed_in_errors()
    {
        var exception = new ValidationException("username", "Incorrect user id");

        Assert.Equal(["Incorrect user id"], exception.Errors["username"]);
    }
}
