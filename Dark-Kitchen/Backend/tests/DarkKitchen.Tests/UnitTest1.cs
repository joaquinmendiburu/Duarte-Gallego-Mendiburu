using DarkKitchen.WebAPI;

namespace DarkKitchen.Tests;

[TestClass]
public class UnitTest1
{
    [TestMethod]
    public void TestMethod1()
    {
        var date = new DateOnly(2024, 1, 1);

        var weather = new WeatherForecast
        {
            Date = date,
            TemperatureC = 0,
            Summary = "Test"
        };

        Assert.AreEqual(date, weather.Date);
        Assert.AreEqual(0, weather.TemperatureC);
        Assert.AreEqual(32, weather.TemperatureF);
        Assert.AreEqual("Test", weather.Summary);
    }
}
