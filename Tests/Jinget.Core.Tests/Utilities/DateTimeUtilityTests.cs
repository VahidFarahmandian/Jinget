namespace Jinget.Core.Tests.Utilities;

[TestClass]
public class DateTimeUtilityTests
{
    [TestMethod]
    public void should_return_solar_date()
    {
        string expectedResult = "1399/07/21";

        DateTime input = new(2020, 10, 12);

        var result = DateTimeUtility.ToSolarDate(input, includeTime: false);

        Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    public void should_return_solar_datetime()
    {
        string expectedResult = "1399/07/21 18:19:20";

        DateTime input = new(2020, 10, 12, 18, 19, 20);

        var result = DateTimeUtility.ToSolarDate(input, true);

        Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    public void should_return_solar_date_for_edge_gregorian_date()
    {
        string expectedResult = "1404/10/10";

        DateTime input = DateTime.Parse("2025-12-31 14:59:57.0466667");

        var result = DateTimeUtility.ToSolarDate(input, includeTime: false);

        Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    public void should_throw_exception_for_out_of_supported_range_date()
    {
        DateTime input = DateTime.MinValue;

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            DateTimeUtility.ToSolarDate(input, true));
    }

    [TestMethod]
    public void should_return_gregorian_date()
    {
        DateTime expectedResult = new(2020, 10, 12);

        string input = "1399/07/21";

        var result = DateTimeUtility.ToGregorianDate(input);

        Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    public void should_return_timespan()
    {
        TimeSpan expectedResult = new(2, 30, 0);

        int input = 150;

        var result = DateTimeUtility.ParseToTime(input);

        Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    public void should_return_true_for_valid_persian_date()
    {
        string input = "14010101";
        Assert.IsTrue(DateTimeUtility.IsValidPersianDate(input));

        input = "14100101";
        Assert.IsTrue(DateTimeUtility.IsValidPersianDate(input));

        input = "00010101";
        Assert.IsTrue(DateTimeUtility.IsValidPersianDate(input));
    }

    [TestMethod]
    public void should_return_true_for_valid_persian_date_in_given_range()
    {
        string input = "14010101";
        string minDate = "13500101";
        string maxDate = "14030101";
        Assert.IsTrue(DateTimeUtility.IsValidPersianDate(input, minDate, maxDate));

        input = "14010101";
        Assert.IsTrue(DateTimeUtility.IsValidPersianDate(input, minDate));

        input = "14010101";
        Assert.IsTrue(DateTimeUtility.IsValidPersianDate(input, maxAcceptableDate: maxDate));
    }

    [TestMethod]
    public void should_return_false_for_invalid_persian_date()
    {
        string input = "1401011";
        Assert.IsFalse(DateTimeUtility.IsValidPersianDate(input));

        input = "-14020101";
        Assert.IsFalse(DateTimeUtility.IsValidPersianDate(input));
    }

    [TestMethod]
    public void should_return_false_for_persian_date_outside_given_range()
    {
        string input = "13820101";
        string minDate = "13900101";
        string maxDate = "14030101";
        Assert.IsFalse(DateTimeUtility.IsValidPersianDate(input, minDate, maxDate));

        input = "13891201";
        Assert.IsFalse(DateTimeUtility.IsValidPersianDate(input, minDate));

        input = "14040101";
        Assert.IsFalse(DateTimeUtility.IsValidPersianDate(input, maxAcceptableDate: maxDate));
    }

    [TestMethod]
    public void Should_format_string_based_on_newFormat_slash()
    {
        string input = "14020901";
        string currentFormat = "yyyyMMdd";
        string newFormat = "yyyy/MM/dd";
        string expectedResult = "1402/09/01";

        string result = DateTimeUtility.Format(input, currentFormat, newFormat);

        Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    public void Should_format_string_based_on_newFormat_hyphen()
    {
        string input = "1402/09/01";
        string currentFormat = "yyyy/MM/dd";
        string newFormat = "yyyy-MM-dd";
        string expectedResult = "1402-09-01";

        string result = DateTimeUtility.Format(input, currentFormat, newFormat);

        Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    public void Should_return_null_for_null_gregorian_date()
    {
        var result = DateTimeUtility.ToSolarDate((DateOnly?)null);
        Assert.IsNull(result);
    }

    [TestMethod]
    public void Should_return_null_for_null_solar_date()
    {
        var result = DateTimeUtility.ToGregorianDate(null);
        Assert.IsNull(result);
    }

    [TestMethod]
    [DataRow("23.5", 23, 30)]
    [DataRow("1.25", 1, 15)]
    [DataRow("2.75", 2, 45)]
    [DataRow("0.5", 0, 30)]
    [DataRow("10", 10, 0)]
    [DataRow("0", 0, 0)]
    public void should_return_timespan_for_valid_decimal_hours(
        string input,
        int expectedHours,
        int expectedMinutes)
    {
        TimeSpan expectedResult = new(expectedHours, expectedMinutes, 0);

        var result = DateTimeUtility.ToTimeSpan(input);

        Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    [DataRow("invalid")]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("23.abc")]
    public void should_return_null_for_invalid_decimal_hours(string input)
    {
        var result = DateTimeUtility.ToTimeSpan(input);

        Assert.IsNull(result);
    }

    [TestMethod]
    public void should_return_null_for_null_decimal_hours()
    {
        string? input = null;

        var result = DateTimeUtility.ToTimeSpan(input);

        Assert.IsNull(result);
    }

    [TestMethod]
    public void should_return_null_for_decimal_hours_with_comma_separator()
    {
        string input = "23,5";

        var result = DateTimeUtility.ToTimeSpan(input);

        Assert.IsNull(result);
    }
}