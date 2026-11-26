using System;
public class Address
{
    private string _street, _city, _state, _country;
    public Address(string street, string city, string state, string country)
    {
        _street = street; _city = city; _state = state; _country = country;
    }
    public bool IsInUSA() { return _country.Equals("USA", StringComparison.OrdinalIgnoreCase); }
    public string GetFullAddress() { return $"{_street}\n{_city}, {_state}\n{_country}"; }
}
