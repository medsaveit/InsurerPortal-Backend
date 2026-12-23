using System.Text;
using InsurerPortal.Application.Interfaces;
using InsurerPortal.Application.Interfaces.Auth;

namespace InsurerPortal.Infrastructure.Security.Auth;

public sealed class LegacyPasswordEncoder : ILegacyPasswordEncoder
{
    public string Encode(string password)
    {
        var builder = new StringBuilder();

        for (var position = 1; position <= password.Length; position++)
        {
            var code = (int)password[position - 1];
            var digits = code.ToString().Length;

            var offset = digits switch
            {
                1 => 300,
                2 => 200,
                3 => 100,
                _ => 0,
            };

            if (offset == 0)
            {
                continue;
            }

            builder.Append(code + offset + position).Append(digits);
        }

        return builder.ToString();
    }
}
