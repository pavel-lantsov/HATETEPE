using System.Globalization;
using System.Numerics;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
string port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls("http://0.0.0.0:" + port);
WebApplication app = builder.Build();

app.MapGet("/lantsovp_icloud_com", checker);
app.Run(); 

static string checker(string? x, string? y)
{
    if ((!BigInteger.TryParse(x, NumberStyles.None, CultureInfo.InvariantCulture, out BigInteger fstNum))
    || (!BigInteger.TryParse(y, NumberStyles.None, CultureInfo.InvariantCulture, out BigInteger sndNum))
    || (fstNum == 0 || sndNum == 0)) return "NaN";
    BigInteger divisor = BigInteger.GreatestCommonDivisor(fstNum, sndNum);
    return (fstNum / divisor* sndNum).ToString();
}