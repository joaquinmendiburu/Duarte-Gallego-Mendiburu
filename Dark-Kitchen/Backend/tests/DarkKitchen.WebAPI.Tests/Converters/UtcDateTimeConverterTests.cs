using System.Text;
using System.Text.Json;
using DarkKitchen.WebAPI.Converters;

namespace DarkKitchen.WebAPI.Tests.Converters;

[TestClass]
public sealed class UtcDateTimeConverterTests
{
    private UtcDateTimeConverter _converter = null!;
    private JsonSerializerOptions _options = null!;

    [TestInitialize]
    public void Initialize()
    {
        _converter = new UtcDateTimeConverter();
        _options = new JsonSerializerOptions();
    }

    [TestMethod]
    public void Read_WhenUtcString_ShouldReturnUtcDateTime()
    {
        var json = "\"2024-01-15T10:30:00Z\""u8.ToArray();
        var reader = new Utf8JsonReader(json);
        reader.Read();

        var result = _converter.Read(ref reader, typeof(DateTime), _options);

        Assert.AreEqual(DateTimeKind.Utc, result.Kind);
        Assert.AreEqual(new DateTime(2024, 1, 15, 10, 30, 0, DateTimeKind.Utc), result);
    }

    [TestMethod]
    public void Read_WhenStringWithOffset_ShouldConvertToUtc()
    {
        var json = "\"2024-01-15T10:30:00+02:00\""u8.ToArray();
        var reader = new Utf8JsonReader(json);
        reader.Read();

        var result = _converter.Read(ref reader, typeof(DateTime), _options);

        Assert.AreEqual(DateTimeKind.Utc, result.Kind);
        Assert.AreEqual(new DateTime(2024, 1, 15, 8, 30, 0, DateTimeKind.Utc), result);
    }

    [TestMethod]
    public void Write_WhenUtcDateTime_ShouldWriteRoundtripUtcString()
    {
        var value = new DateTime(2024, 1, 15, 10, 30, 0, DateTimeKind.Utc);

        var json = SerializeWithConverter(value);

        Assert.AreEqual("\"2024-01-15T10:30:00.0000000Z\"", json);
    }

    [TestMethod]
    public void Write_WhenUnspecifiedDateTime_ShouldWriteAsUtc()
    {
        var value = new DateTime(2024, 1, 15, 10, 30, 0, DateTimeKind.Unspecified);

        var json = SerializeWithConverter(value);

        Assert.AreEqual("\"2024-01-15T10:30:00.0000000Z\"", json);
    }

    private string SerializeWithConverter(DateTime value)
    {
        using var stream = new MemoryStream();
        using(var writer = new Utf8JsonWriter(stream))
        {
            _converter.Write(writer, value, _options);
        }

        return Encoding.UTF8.GetString(stream.ToArray());
    }
}
